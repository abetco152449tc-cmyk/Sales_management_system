using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly string _connectionString;

        public InventoryService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<List<Product>> GetAllProductsAsync(string searchTerm = "", int? categoryId = null)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE (@SearchTerm = '' OR p.ProductName LIKE '%' + @SearchTerm + '%' OR p.ProductCode LIKE '%' + @SearchTerm + '%' OR p.Barcode LIKE '%' + @SearchTerm + '%')
                AND (@CategoryId IS NULL OR p.CategoryID = @CategoryId)
                ORDER BY p.ProductName";
            
            var products = await connection.QueryAsync<Product>(query, new { SearchTerm = searchTerm, CategoryId = categoryId });
            return products.ToList();
        }

        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var suppliers = await connection.QueryAsync<Supplier>(@"SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName");
            return suppliers.ToList();
        }

        public async Task<int> CreateSupplierAsync(string supplierName)
        {
            using var connection = new SqlConnection(_connectionString);
            var id = await connection.ExecuteScalarAsync<int>(@"INSERT INTO Suppliers (SupplierName) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() as int);", new { Name = supplierName });
            return id;
        }

        public async Task<bool> UpdateSupplierAsync(int supplierId, string supplierName)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(@"UPDATE Suppliers SET SupplierName=@Name WHERE SupplierID=@Id", new { Name = supplierName, Id = supplierId });
            return rows > 0;
        }

        public async Task<bool> DeleteSupplierAsync(int supplierId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(@"DELETE FROM Suppliers WHERE SupplierID=@Id", new { Id = supplierId });
            return rows > 0;
        }

        public async Task<int> CreateCategoryAsync(string categoryName, string description, bool isActive)
        {
            using var connection = new SqlConnection(_connectionString);
            var id = await connection.ExecuteScalarAsync<int>(@"INSERT INTO Categories (CategoryName, Description, IsActive) VALUES (@Name, @Desc, @Active); SELECT CAST(SCOPE_IDENTITY() as int);", new { Name = categoryName, Desc = description, Active = isActive });
            return id;
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId, string categoryName, string description, bool isActive)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(@"UPDATE Categories SET CategoryName=@Name, Description=@Desc, IsActive=@Active WHERE CategoryID=@Id", new { Name = categoryName, Desc = description, Active = isActive, Id = categoryId });
            return rows > 0;
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(@"DELETE FROM Categories WHERE CategoryID=@Id", new { Id = categoryId });
            return rows > 0;
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.ProductID = @ProductId";
            
            return await connection.QueryFirstOrDefaultAsync<Product>(query, new { ProductId = productId });
        }

        public async Task<bool> CreateProductAsync(Product product, int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                INSERT INTO Products (ProductCode, ProductName, CategoryID, SupplierID, CostPrice, SellingPrice, 
                    CurrentStock, ReorderLevel, MaxStockLevel, UnitOfMeasure, Barcode, IsActive, IsFlaggedForReview, CreatedBy)
                VALUES (@ProductCode, @ProductName, @CategoryID, @SupplierID, @CostPrice, @SellingPrice, 
                    @CurrentStock, @ReorderLevel, @MaxStockLevel, @UnitOfMeasure, @Barcode, @IsActive, @IsFlaggedForReview, @CreatedBy)";
            
            product.CreatedBy = userId;
            var rows = await connection.ExecuteAsync(query, product);
            if (rows > 0 && product.CurrentStock > 0)
            {
                await connection.ExecuteAsync(@"
                    INSERT INTO StockMovements (ProductID, MovementType, Quantity, BalanceAfter, Reason, Reference, UserID)
                    SELECT ProductID, 'Stock In', CurrentStock, CurrentStock, 'Opening stock (new product)', ProductCode, @UserId
                    FROM Products WHERE ProductCode = @ProductCode", new { UserId = userId, product.ProductCode });
            }
            return rows > 0;
        }

        public async Task<bool> UpdateProductAsync(Product product, int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                UPDATE Products SET 
                    ProductName = @ProductName, CategoryID = @CategoryID, SupplierID = @SupplierID,
                    CostPrice = @CostPrice, SellingPrice = @SellingPrice, ReorderLevel = @ReorderLevel,
                    MaxStockLevel = @MaxStockLevel, UnitOfMeasure = @UnitOfMeasure, Barcode = @Barcode,
                    IsActive = @IsActive, IsFlaggedForReview = @IsFlaggedForReview, ModifiedDate = GETDATE(), ModifiedBy = @ModifiedBy
                WHERE ProductID = @ProductID";
            
            product.ModifiedBy = userId;
            var rows = await connection.ExecuteAsync(query, product);
            return rows > 0;
        }

        public async Task<bool> DeleteProductAsync(int productId, int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "UPDATE Products SET IsActive = 0, ModifiedBy = @UserId, ModifiedDate = GETDATE() WHERE ProductID = @ProductId";
            var rows = await connection.ExecuteAsync(query, new { ProductId = productId, UserId = userId });
            return rows > 0;
        }

        public async Task<List<Category>> GetAllCategoriesAsync(bool includeInactive = false)
        {
            using var connection = new SqlConnection(_connectionString);
            var categories = await connection.QueryAsync<Category>("SELECT * FROM Categories WHERE IsActive = 1 OR @includeInactive = 1 ORDER BY CategoryName",
                new { includeInactive });
            return categories.ToList();
        }

        public async Task<bool> StockInAsync(int productId, int quantity, int userId, string reason = "Stock received", string reference = "")
        {
            if (quantity <= 0) return false;
            return await ApplyStockChangeAsync(productId, quantity, "Stock In", reason, reference, userId);
        }

        public async Task<bool> AdjustStockAsync(int productId, int quantity, string movementType, string reason, int userId)
        {
            // Damaged / Expired / Adjustment remove stock; the caller passes a positive quantity.
            if (quantity <= 0) return false;
            return await ApplyStockChangeAsync(productId, -quantity, movementType, reason, string.Empty, userId);
        }

        private async Task<bool> ApplyStockChangeAsync(int productId, int signedQty, string type, string reason, string reference, int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var tx = connection.BeginTransaction();
            try
            {
                // Never let a removal take stock below zero.
                var rows = await connection.ExecuteAsync(
                    "UPDATE Products SET CurrentStock = CurrentStock + @Qty, ModifiedDate = GETDATE(), ModifiedBy = @UserId " +
                    "WHERE ProductID = @ProductId AND CurrentStock + @Qty >= 0",
                    new { ProductId = productId, Qty = signedQty, UserId = userId }, tx);
                if (rows == 0) { tx.Rollback(); return false; }

                await POSService.LogStockMovementAsync(connection, tx, productId, type, signedQty, reason, reference, userId);
                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
