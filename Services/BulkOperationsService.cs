using System.Data.SqlClient;
using System.Text;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;
// using OfficeOpenXml;
// using CsvHelper;
// using System.Globalization;

namespace InventoryAndSalesManagementSystem.Services
{
    public class BulkOperationsService : IBulkOperationsService
    {
        private readonly string _connectionString;

        public BulkOperationsService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<BulkImportResult> ImportProductsFromFileAsync(string filePath, string importedBy)
        {
            var result = new BulkImportResult
            {
                ImportDate = DateTime.Now,
                Filename = Path.GetFileName(filePath),
                ImportedBy = importedBy,
                Status = "Processing"
            };

            try
            {
                var products = await ReadProductsFromFileAsync(filePath);
                result.TotalRows = products.Count;

                using var connection = new SqlConnection(_connectionString);
                using var transaction = connection.BeginTransaction();

                try
                {
                    foreach (var product in products)
                    {
                        try
                        {
                            // Check if product exists
                            var existingProduct = await connection.QueryFirstOrDefaultAsync<Product>(
                                "SELECT * FROM Products WHERE ProductCode = @ProductCode", 
                                new { product.ProductCode }, transaction);

                            if (existingProduct != null)
                            {
                                // Update existing product
                                await connection.ExecuteAsync(@"
                                    UPDATE Products SET 
                                        ProductName = @ProductName,
                                        CategoryID = @CategoryID,
                                        SupplierID = @SupplierID,
                                        CostPrice = @CostPrice,
                                        SellingPrice = @SellingPrice,
                                        CurrentStock = @CurrentStock,
                                        ReorderLevel = @ReorderLevel,
                                        MaxStockLevel = @MaxStockLevel,
                                        UnitOfMeasure = @UnitOfMeasure,
                                        Barcode = @Barcode,
                                        IsActive = @IsActive,
                                        ModifiedDate = @ModifiedDate,
                                        ModifiedBy = @ModifiedBy
                                    WHERE ProductID = @ProductID",
                                    new {
                                        product.ProductName,
                                        product.CategoryID,
                                        product.SupplierID,
                                        product.CostPrice,
                                        product.SellingPrice,
                                        product.CurrentStock,
                                        product.ReorderLevel,
                                        product.MaxStockLevel,
                                        product.UnitOfMeasure,
                                        product.Barcode,
                                        product.IsActive,
                                        ModifiedDate = DateTime.Now,
                                        ModifiedBy = importedBy,
                                        product.ProductID
                                    }, transaction);
                            }
                            else
                            {
                                // Insert new product
                                await connection.ExecuteAsync(@"
                                    INSERT INTO Products (ProductName, ProductCode, CategoryID, SupplierID, 
                                        CostPrice, SellingPrice, CurrentStock, ReorderLevel, MaxStockLevel, 
                                        UnitOfMeasure, Barcode, IsActive, CreatedDate, CreatedBy)
                                    VALUES (@ProductName, @ProductCode, @CategoryID, @SupplierID, 
                                        @CostPrice, @SellingPrice, @CurrentStock, @ReorderLevel, @MaxStockLevel, 
                                        @UnitOfMeasure, @Barcode, @IsActive, @CreatedDate, @CreatedBy)",
                                    new {
                                        product.ProductName,
                                        product.ProductCode,
                                        product.CategoryID,
                                        product.SupplierID,
                                        product.CostPrice,
                                        product.SellingPrice,
                                        product.CurrentStock,
                                        product.ReorderLevel,
                                        product.MaxStockLevel,
                                        product.UnitOfMeasure,
                                        product.Barcode,
                                        product.IsActive,
                                        CreatedDate = DateTime.Now,
                                        CreatedBy = importedBy
                                    }, transaction);
                            }

                            result.SuccessCount++;
                        }
                        catch (Exception ex)
                        {
                            result.FailedCount++;
                            result.ErrorMessages.Add($"Row {result.SuccessCount + result.FailedCount}: {ex.Message}");
                        }
                    }

                    // Save import result
                    var importId = await connection.QuerySingleAsync<int>(@"
                        INSERT INTO BulkImportResults (ImportDate, Filename, TotalRows, SuccessCount, 
                            FailedCount, ImportedBy, Status, ImportLog)
                        VALUES (@ImportDate, @Filename, @TotalRows, @SuccessCount, 
                            @FailedCount, @ImportedBy, @Status, @ImportLog);
                        SELECT CAST(SCOPE_IDENTITY() as int);",
                        new {
                            result.ImportDate,
                            result.Filename,
                            result.TotalRows,
                            result.SuccessCount,
                            result.FailedCount,
                            result.ImportedBy,
                            result.Status,
                            result.ImportLog
                        }, transaction);

                    result.ImportID = importId;
                    result.Status = result.FailedCount == 0 ? "Completed" : "Partial";
                    result.ImportLog = string.Join("\n", result.ErrorMessages);

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                result.Status = "Failed";
                result.ErrorMessages.Add($"Import failed: {ex.Message}");
            }

            return result;
        }

        public async Task<List<BulkImportResult>> GetImportHistoryAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT * FROM BulkImportResults 
                ORDER BY ImportDate DESC";
            
            var results = await connection.QueryAsync<BulkImportResult>(query);
            return results.ToList();
        }

        public async Task<BulkImportResult> GetImportResultByIdAsync(int importId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM BulkImportResults WHERE ImportID = @ImportId";
            
            var result = await connection.QueryFirstOrDefaultAsync<BulkImportResult>(query, new { ImportId = importId });
            return result ?? new BulkImportResult();
        }

        public async Task<bool> ReimportAsync(int importId, string importedBy)
        {
            // TODO: Implement reimport logic
            return await Task.FromResult(true);
        }

        public async Task<byte[]> ExportProductsAsync(string format, bool includeInactive, bool includePricing, bool includeBatches)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID";

            if (!includeInactive)
                query += " WHERE p.IsActive = 1";

            query += " ORDER BY p.ProductName";

            var products = await connection.QueryAsync<Product>(query);

            if (format.ToLower() == "csv")
            {
                return await ExportToCsvAsync(products.ToList(), includePricing, includeBatches);
            }
            else if (format.ToLower() == "excel")
            {
                return await ExportToExcelAsync(products.ToList(), includePricing, includeBatches);
            }

            throw new ArgumentException("Unsupported export format");
        }

        public async Task<bool> BulkUpdateProductsAsync(BulkUpdateRequest request)
        {
            using var connection = new SqlConnection(_connectionString);
            using var transaction = connection.BeginTransaction();

            try
            {
                string updateQuery = "";
                object parameters = new { };

                switch (request.UpdateField.ToLower())
                {
                    case "category":
                        updateQuery = "UPDATE Products SET CategoryID = @NewValue, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ProductID IN @ProductIDs";
                        parameters = new { NewValue = int.Parse(request.NewValue), ModifiedDate = DateTime.Now, ModifiedBy = request.UpdatedBy, ProductIDs = request.ProductIDs };
                        break;
                    case "supplier":
                        updateQuery = "UPDATE Products SET SupplierID = @NewValue, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ProductID IN @ProductIDs";
                        parameters = new { NewValue = int.Parse(request.NewValue), ModifiedDate = DateTime.Now, ModifiedBy = request.UpdatedBy, ProductIDs = request.ProductIDs };
                        break;
                    case "markup":
                        // TODO: Implement markup calculation
                        break;
                    case "taxrate":
                        // TODO: Implement tax rate update
                        break;
                }

                if (!string.IsNullOrEmpty(updateQuery))
                {
                    await connection.ExecuteAsync(updateQuery, parameters, transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<bool> BulkDeleteProductsAsync(BulkDeleteRequest request)
        {
            using var connection = new SqlConnection(_connectionString);
            using var transaction = connection.BeginTransaction();

            try
            {
                if (request.IsSoftDelete)
                {
                    // Soft delete - mark as inactive
                    await connection.ExecuteAsync(@"
                        UPDATE Products SET 
                            IsActive = 0, 
                            ModifiedDate = @ModifiedDate, 
                            ModifiedBy = @ModifiedBy,
                            DeleteReason = @DeleteReason
                        WHERE ProductID IN @ProductIDs",
                        new {
                            ModifiedDate = DateTime.Now,
                            ModifiedBy = request.DeletedBy,
                            DeleteReason = request.DeleteReason,
                            ProductIDs = request.ProductIDs
                        }, transaction);
                }
                else
                {
                    // Hard delete
                    await connection.ExecuteAsync("DELETE FROM Products WHERE ProductID IN @ProductIDs",
                        new { ProductIDs = request.ProductIDs }, transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<List<Product>> GetProductsForBulkUpdateAsync(List<int> productIds)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.ProductID IN @ProductIds";

            var products = await connection.QueryAsync<Product>(query, new { ProductIds = productIds });
            return products.ToList();
        }

        public async Task<List<Product>> GetProductsForBulkDeleteAsync(List<int> productIds)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.ProductID IN @ProductIds";

            var products = await connection.QueryAsync<Product>(query, new { ProductIds = productIds });
            return products.ToList();
        }

        private async Task<List<Product>> ReadProductsFromFileAsync(string filePath)
        {
            var products = new List<Product>();
            var extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv")
            {
                // Simple CSV reader implementation
                var lines = await File.ReadAllLinesAsync(filePath);
                for (int i = 1; i < lines.Length; i++) // Skip header
                {
                    var fields = lines[i].Split(',');
                    if (fields.Length >= 10)
                    {
                        var product = new Product
                        {
                            ProductName = fields[0],
                            ProductCode = fields[1],
                            CategoryID = int.TryParse(fields[2], out int catId) ? catId : null,
                            SupplierID = int.TryParse(fields[3], out int supId) ? supId : null,
                            CostPrice = decimal.TryParse(fields[4], out decimal cost) ? cost : 0,
                            SellingPrice = decimal.TryParse(fields[5], out decimal selling) ? selling : 0,
                            CurrentStock = int.TryParse(fields[6], out int stock) ? stock : 0,
                            UnitOfMeasure = fields[7],
                            Barcode = fields[8],
                            IsActive = fields[9].ToLower() == "true"
                        };
                        products.Add(product);
                    }
                }
            }
            else
            {
                // For Excel files, we'll need to implement a simple reader or use a different approach
                throw new NotSupportedException("Excel file import not yet implemented. Please use CSV format.");
            }

            return products;
        }

        private async Task<byte[]> ExportToCsvAsync(List<Product> products, bool includePricing, bool includeBatches)
        {
            var csv = new StringBuilder();
            
            // Add headers
            csv.AppendLine("ProductName,ProductCode,CategoryID,SupplierID,CostPrice,SellingPrice,CurrentStock,UnitOfMeasure,Barcode,IsActive");
            
            // Add data
            foreach (var product in products)
            {
                csv.AppendLine($"{product.ProductName},{product.ProductCode},{product.CategoryID},{product.SupplierID}," +
                    $"{product.CostPrice},{product.SellingPrice},{product.CurrentStock},{product.UnitOfMeasure}," +
                    $"{product.Barcode},{product.IsActive}");
            }
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(csv.ToString()));
        }

        private async Task<byte[]> ExportToExcelAsync(List<Product> products, bool includePricing, bool includeBatches)
        {
            // For now, return CSV format as Excel is not implemented
            return await ExportToCsvAsync(products, includePricing, includeBatches);
        }
    }
}
