using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Dapper;
using Microsoft.Extensions.Configuration;
using Serilog;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <summary>
    /// CSV product import. Columns are matched by header name; a row whose ProductCode already exists
    /// updates that product, any other row creates one. Unknown categories and suppliers are created.
    /// Rows with problems are reported and skipped; the rest are saved together.
    /// </summary>
    public class BulkOperationsService : IBulkOperationsService
    {
        private static readonly string[] Columns =
        {
            "ProductCode", "ProductName", "Category", "Supplier", "CostPrice", "SellingPrice",
            "CurrentStock", "ReorderLevel", "UnitOfMeasure", "Barcode"
        };

        private readonly string _connectionString;
        private readonly IAuditService _audit;

        public BulkOperationsService(IConfiguration configuration, IAuditService audit)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
            _audit = audit;
        }

        public string BuildTemplate() => CsvExporter.BuildCsv(Columns, new[]
        {
            new[] { "BEV-100", "Calamansi Juice 500ml", "Beverages", "", "18.00", "25.00", "48", "12", "Bottle", "4800000000017" }
        });

        public async Task<BulkImportResult> ImportProductsFromFileAsync(string filePath, int userId)
        {
            var result = new BulkImportResult
            {
                ImportDate = DateTime.Now,
                Filename = Path.GetFileName(filePath),
                Status = "Failed"
            };

            try
            {
                // FileShare.ReadWrite: the file is usually still open in Excel.
                string text;
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                    text = await reader.ReadToEndAsync();

                var rows = CsvExporter.Parse(text);
                if (rows.Count < 2)
                {
                    result.ErrorMessages.Add("The file has no product rows.");
                    return result;
                }

                var header = rows[0].Select(h => h.Trim()).ToList();
                var index = Columns.ToDictionary(c => c, c => header.FindIndex(h => h.Equals(c, StringComparison.OrdinalIgnoreCase)));
                var missing = new[] { "ProductName", "Category", "SellingPrice" }.Where(c => index[c] < 0).ToList();
                if (missing.Count > 0)
                {
                    result.ErrorMessages.Add($"Missing column(s): {string.Join(", ", missing)}. Use Download Template for the layout.");
                    return result;
                }

                result.TotalRows = rows.Count - 1;

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                using var tx = connection.BeginTransaction();

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    string Field(string column) => index[column] >= 0 && index[column] < row.Count ? row[index[column]].Trim() : string.Empty;

                    var error = await ImportRowAsync(connection, tx, Field, i, userId);
                    if (error == null) result.SuccessCount++;
                    else
                    {
                        result.FailedCount++;
                        result.ErrorMessages.Add($"Line {i + 1}: {error}");
                    }
                }

                tx.Commit();
                result.Status = result.FailedCount == 0 ? "Completed" : "Partial";

                await _audit.LogAsync(userId, "Products Imported", "Products", null,
                    $"{result.Filename}: {result.SuccessCount} saved, {result.FailedCount} skipped");
            }
            catch (Exception ex)
            {
                // Nothing was committed, so don't report rows as saved.
                Log.Error(ex, "Product import failed for {File}", filePath);
                result.SuccessCount = 0;
                result.ErrorMessages.Add($"Import failed, nothing was saved: {ex.Message}");
            }

            result.ImportLog = string.Join("\n", result.ErrorMessages);
            return result;
        }

        /// <summary>Validates and saves one row. Returns why it was skipped, or null on success.</summary>
        private static async Task<string?> ImportRowAsync(SqlConnection c, SqlTransaction tx, Func<string, string> field, int rowNumber, int userId)
        {
            var errors = new List<string>();

            decimal Money(string column)
            {
                var text = field(column);
                if (text.Length == 0) return 0m;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0 && value <= 1_000_000m)
                    return value;
                errors.Add($"{column} \"{text}\" is not a valid amount");
                return 0m;
            }

            int? Count(string column)
            {
                var text = field(column);
                if (text.Length == 0) return null;
                if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0 && value <= 1_000_000)
                    return value;
                errors.Add($"{column} \"{text}\" is not a whole number");
                return null;
            }

            var name = field("ProductName");
            var categoryName = field("Category");
            var supplierName = field("Supplier");
            var unit = field("UnitOfMeasure");
            var barcode = field("Barcode");
            var cost = Money("CostPrice");
            var selling = Money("SellingPrice");
            var stock = Count("CurrentStock");
            var reorder = Count("ReorderLevel");

            if (errors.Count > 0) return string.Join("; ", errors);
            if (categoryName.Length == 0) return "Category is required.";

            // Category id 1 is a stand-in: the real one is looked up (or created) once the row is known to be valid.
            var invalid = ProductValidator.Validate(name, 1, selling, cost, reorder ?? 0);
            if (invalid != null) return invalid;
            if (name.Length > 200 || categoryName.Length > 100 || supplierName.Length > 200 || unit.Length > 20 || barcode.Length > 100 || field("ProductCode").Length > 50)
                return "A value is longer than the field allows.";

            var code = field("ProductCode");
            if (code.Length == 0) code = $"IMP-{DateTime.Now:yyyyMMddHHmmssfff}-{rowNumber}";

            var existing = await c.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE ProductCode = @code", new { code }, tx);

            if (barcode.Length > 0)
            {
                var clash = await c.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Products WHERE Barcode = @barcode AND ProductCode <> @code", new { barcode, code }, tx);
                if (clash > 0) return $"Barcode {barcode} already belongs to another product.";
            }

            var categoryId = await FindOrCreateAsync(c, tx, "Categories", "CategoryID", "CategoryName", categoryName);
            int? supplierId = supplierName.Length == 0
                ? existing?.SupplierID
                : await FindOrCreateAsync(c, tx, "Suppliers", "SupplierID", "SupplierName", supplierName);

            // A blank optional cell keeps the product's current value.
            var values = new
            {
                code,
                name,
                categoryId,
                supplierId,
                selling,
                cost = field("CostPrice").Length == 0 ? existing?.CostPrice ?? 0m : cost,
                stock = stock ?? existing?.CurrentStock ?? 0,
                reorder = reorder ?? existing?.ReorderLevel ?? 0,
                unit = unit.Length == 0 ? existing?.UnitOfMeasure ?? "Pieces" : unit,
                barcode = barcode.Length == 0 ? existing?.Barcode ?? string.Empty : barcode,
                userId
            };

            if (existing == null)
            {
                await c.ExecuteAsync(@"
                    INSERT INTO Products (ProductCode, ProductName, CategoryID, SupplierID, CostPrice, SellingPrice,
                        CurrentStock, ReorderLevel, UnitOfMeasure, Barcode, IsActive, CreatedBy)
                    VALUES (@code, @name, @categoryId, @supplierId, @cost, @selling, @stock, @reorder, @unit, @barcode, 1, @userId)", values, tx);
            }
            else
            {
                await c.ExecuteAsync(@"
                    UPDATE Products SET ProductName = @name, CategoryID = @categoryId, SupplierID = @supplierId,
                        CostPrice = @cost, SellingPrice = @selling, CurrentStock = @stock, ReorderLevel = @reorder,
                        UnitOfMeasure = @unit, Barcode = @barcode, ModifiedDate = GETDATE(), ModifiedBy = @userId
                    WHERE ProductCode = @code", values, tx);
            }

            // Stock changes made by an import show up in the Audit Report like any other.
            int delta = values.stock - (existing?.CurrentStock ?? 0);
            if (delta != 0)
            {
                var productId = await c.ExecuteScalarAsync<int>("SELECT ProductID FROM Products WHERE ProductCode = @code", new { code }, tx);
                await POSService.LogStockMovementAsync(c, tx, productId, existing == null ? "Stock In" : "Adjustment",
                    delta, "CSV import", code, userId);
            }
            return null;
        }

        // Table and column names are fixed constants supplied above, never user input.
        private static async Task<int> FindOrCreateAsync(SqlConnection c, SqlTransaction tx, string table, string idColumn, string nameColumn, string name)
        {
            var id = await c.ExecuteScalarAsync<int?>($"SELECT TOP 1 {idColumn} FROM {table} WHERE {nameColumn} = @name", new { name }, tx);
            return id ?? await c.ExecuteScalarAsync<int>(
                $"INSERT INTO {table} ({nameColumn}) VALUES (@name); SELECT CAST(SCOPE_IDENTITY() AS INT);", new { name }, tx);
        }
    }
}
