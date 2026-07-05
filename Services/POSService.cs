using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using Serilog;

namespace InventoryAndSalesManagementSystem.Services
{
    public class POSService : IPOSService
    {
        private readonly string _connectionString;
        private readonly IAuditService _auditService;

        public POSService(IConfiguration configuration, IAuditService auditService)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
            _auditService = auditService;
        }

        public async Task<List<Product>> SearchProductsAsync(string searchTerm, string searchMode = "Name")
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.IsActive = 1";

            if (searchMode == "Name")
                query += " AND p.ProductName LIKE '%' + @SearchTerm + '%'";
            else if (searchMode == "Barcode")
                query += " AND p.Barcode LIKE '%' + @SearchTerm + '%'";
            else if (searchMode == "Code")
                query += " AND p.ProductCode LIKE '%' + @SearchTerm + '%'";

            query += " ORDER BY p.ProductName";

            var products = await connection.QueryAsync<Product>(query, new { SearchTerm = searchTerm });
            return products.ToList();
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(int? categoryId)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.IsActive = 1";

            if (categoryId.HasValue)
                query += " AND p.CategoryID = @CategoryId";

            query += " ORDER BY p.ProductName";

            var products = await connection.QueryAsync<Product>(query, new { CategoryId = categoryId });
            return products.ToList();
        }

        public async Task<List<Product>> SearchProductsAdvancedAsync(string searchTerm, string searchMode, int? categoryId, int? supplierId, bool? inStockOnly)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT p.*, c.CategoryName, s.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.IsActive = 1";

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                if (searchMode == "Barcode") query += " AND p.Barcode LIKE '%' + @SearchTerm + '%'";
                else if (searchMode == "Code") query += " AND p.ProductCode LIKE '%' + @SearchTerm + '%'";
                else query += " AND p.ProductName LIKE '%' + @SearchTerm + '%'";
            }
            if (categoryId.HasValue) query += " AND p.CategoryID = @CategoryId";
            if (supplierId.HasValue) query += " AND p.SupplierID = @SupplierId";
            if (inStockOnly == true) query += " AND p.CurrentStock > 0";

            query += " ORDER BY p.ProductName";

            var products = await connection.QueryAsync<Product>(query, new { SearchTerm = searchTerm, CategoryId = categoryId, SupplierId = supplierId });
            return products.ToList();
        }

        public async Task<List<Product>> GetRecentlySoldProductsAsync(int limit = 10)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT TOP (@Limit) p.*, c.CategoryName, sup.SupplierName
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers sup ON p.SupplierID = sup.SupplierID
                INNER JOIN SaleItems si ON p.ProductID = si.ProductID
                INNER JOIN Sales s ON si.SaleID = s.SaleID
                WHERE p.IsActive = 1 AND s.Status = 'Completed'
                ORDER BY s.SaleDate DESC";

            var products = await connection.QueryAsync<Product>(query, new { Limit = limit });
            return products.ToList();
        }

        public async Task<bool> CheckStockAsync(int productId, int quantity)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT CurrentStock FROM Products WHERE ProductID = @ProductId";
            var currentStock = await connection.QueryFirstOrDefaultAsync<int>(query, new { ProductId = productId });
            return currentStock >= quantity;
        }

        public async Task<bool> ProcessTransactionAsync(Transaction transaction)
        {
            using var connection = new SqlConnection(_connectionString);
            // The connection MUST be opened before BeginTransaction(); otherwise ADO.NET throws
            // "The connection is closed." Previously it was never opened, so every checkout failed.
            await connection.OpenAsync();
            using var transaction_sql = connection.BeginTransaction();

            try
            {
                // Insert sale
                var saleQuery = @"
                    INSERT INTO Sales (TransactionCode, SaleDate, CashierID, 
                        SubTotal, DiscountAmount, TaxAmount, TotalAmount, PaymentMethod, MoMoReference, 
                        AmountReceived, ChangeAmount, Status)
                    VALUES (@TransactionNumber, @TransactionDate, @CashierID, 
                        @Subtotal, @DiscountAmount, @TaxAmount, @TotalAmount, @PaymentMethod, @PaymentReference, 
                        @AmountReceived, @ChangeGiven, @Status);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var saleId = await connection.QuerySingleAsync<int>(saleQuery, transaction, transaction_sql);

                // Insert sale items
                foreach (var item in transaction.Items)
                {
                    var itemQuery = @"
                        INSERT INTO SaleItems (SaleID, ProductID, Quantity, UnitPrice, LineTotal)
                        VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice, @Subtotal)";
                    
                    await connection.ExecuteAsync(itemQuery, new {
                        SaleID = saleId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Subtotal = item.Subtotal
                    }, transaction_sql);

                    // Update stock
                    var stockQuery = "UPDATE Products SET CurrentStock = CurrentStock - @Quantity WHERE ProductID = @ProductID";
                    await connection.ExecuteAsync(stockQuery, new { ProductID = item.ProductID, Quantity = item.Quantity }, transaction_sql);
                }

                transaction_sql.Commit();
                Log.Information("Sale completed: {TransactionCode} - {ItemCount} item(s), total {Total} GHS, payment {PaymentMethod}",
                    transaction.TransactionNumber, transaction.Items.Count, transaction.TotalAmount, transaction.PaymentMethod);

                await _auditService.LogAsync(
                    transaction.CashierID,
                    "Sale Completed",
                    "Sales",
                    saleId,
                    $"{transaction.TransactionNumber}: {transaction.Items.Count} item(s), total {transaction.TotalAmount:0.00} GHS, {transaction.PaymentMethod}");
                return true;
            }
            catch (Exception ex)
            {
                transaction_sql.Rollback();
                Log.Error(ex, "Sale failed and was rolled back: {TransactionCode}", transaction.TransactionNumber);
                return false;
            }
        }

        public async Task<bool> SuspendTransactionAsync(Transaction transaction)
        {
            // For now, we'll store suspended transactions in the Sales table with Status = 'Suspended'
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction_sql = connection.BeginTransaction();

            try
            {
                // Insert suspended sale
                var saleQuery = @"
                    INSERT INTO Sales (TransactionCode, SaleDate, CashierID, 
                        SubTotal, DiscountAmount, TaxAmount, TotalAmount, PaymentMethod, MoMoReference, 
                        AmountReceived, ChangeAmount, Status)
                    VALUES (@TransactionNumber, @TransactionDate, @CashierID, 
                        @Subtotal, @DiscountAmount, @TaxAmount, @TotalAmount, @PaymentMethod, @PaymentReference, 
                        @AmountReceived, @ChangeGiven, 'Suspended');
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var saleId = await connection.QuerySingleAsync<int>(saleQuery, transaction, transaction_sql);
                
                // Insert suspended sale items
                foreach (var item in transaction.Items)
                {
                    var itemQuery = @"
                        INSERT INTO SaleItems (SaleID, ProductID, Quantity, UnitPrice, LineTotal)
                        VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice, @Subtotal)";
                    
                    await connection.ExecuteAsync(itemQuery, new {
                        SaleID = saleId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Subtotal = item.Subtotal
                    }, transaction_sql);
                }

                transaction_sql.Commit();
                return true;
            }
            catch
            {
                transaction_sql.Rollback();
                return false;
            }
        }

        public async Task<List<Transaction>> GetSuspendedTransactionsAsync(int? cashierId = null)
        {
            using var connection = new SqlConnection(_connectionString);

            // Header rows only (one per held sale), with the cashier's real name joined from Users.
            // The previous single flat LEFT JOIN produced one Transaction per line item — so a 7-line
            // hold showed up as seven "0 items" rows with a blank cashier. Items are attached below.
            var headerQuery = @"
                SELECT s.SaleID as TransactionID, s.TransactionCode as TransactionNumber, s.SaleDate as TransactionDate,
                       s.CashierID, u.FullName as CashierName, s.SubTotal as Subtotal, s.DiscountAmount, s.TaxAmount, s.TotalAmount,
                       s.PaymentMethod, s.MoMoReference as PaymentReference, s.AmountReceived, s.ChangeAmount as ChangeGiven,
                       s.Status
                FROM Sales s
                LEFT JOIN Users u ON s.CashierID = u.UserID
                WHERE s.Status = 'Suspended'";

            if (cashierId.HasValue)
                headerQuery += " AND s.CashierID = @CashierId";

            headerQuery += " ORDER BY s.SaleDate DESC";

            var transactions = (await connection.QueryAsync<Transaction>(headerQuery, new { CashierId = cashierId })).ToList();
            if (transactions.Count == 0) return transactions;

            var saleIds = transactions.Select(t => t.TransactionID).ToArray();
            var itemRows = await connection.QueryAsync<SuspendedSaleItemRow>(@"
                SELECT si.SaleID, si.ProductID, p.ProductName, si.UnitPrice, si.Quantity
                FROM SaleItems si
                LEFT JOIN Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID IN @SaleIds", new { SaleIds = saleIds });

            SuspendedSaleMapper.AttachItems(transactions, itemRows);
            return transactions;
        }

        public async Task<Transaction?> ResumeTransactionAsync(int transactionId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction_sql = connection.BeginTransaction();

            try
            {
                // Load the held sale header (must still be Suspended).
                var sale = await connection.QueryFirstOrDefaultAsync<Transaction>(@"
                    SELECT s.SaleID as TransactionID, s.TransactionCode as TransactionNumber, s.SaleDate as TransactionDate,
                           s.CashierID, u.FullName as CashierName, s.SubTotal as Subtotal, s.DiscountAmount, s.TaxAmount, s.TotalAmount,
                           s.PaymentMethod, s.MoMoReference as PaymentReference, s.AmountReceived, s.ChangeAmount as ChangeGiven, s.Status
                    FROM Sales s
                    LEFT JOIN Users u ON s.CashierID = u.UserID
                    WHERE s.SaleID = @TransactionId AND s.Status = 'Suspended'",
                    new { TransactionId = transactionId }, transaction_sql);

                if (sale == null)
                {
                    transaction_sql.Rollback();
                    return null;
                }

                // Rehydrate the cart items (with enough fields for the POS to re-add and re-checkout).
                var items = await connection.QueryAsync<CartItem>(@"
                    SELECT si.ProductID, p.ProductName, p.ProductCode, si.UnitPrice, si.Quantity,
                           p.CurrentStock as AvailableStock, c.CategoryName, p.Barcode
                    FROM SaleItems si
                    LEFT JOIN Products p ON si.ProductID = p.ProductID
                    LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                    WHERE si.SaleID = @TransactionId", new { TransactionId = transactionId }, transaction_sql);
                sale.Items = items.ToList();

                // Resuming pulls the sale back into the live cart, so the held draft is consumed:
                // delete it (and its items) rather than flipping it to 'Completed'. The old code
                // marked it Completed with no payment recorded and no stock movement — a phantom sale.
                // Stock is decremented only when the resumed cart is finally checked out.
                await connection.ExecuteAsync("DELETE FROM SaleItems WHERE SaleID = @TransactionId",
                    new { TransactionId = transactionId }, transaction_sql);
                await connection.ExecuteAsync("DELETE FROM Sales WHERE SaleID = @TransactionId AND Status = 'Suspended'",
                    new { TransactionId = transactionId }, transaction_sql);

                transaction_sql.Commit();
                return sale;
            }
            catch
            {
                transaction_sql.Rollback();
                return null;
            }
        }

        public async Task<bool> DeleteSuspendedTransactionAsync(int transactionId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction_sql = connection.BeginTransaction();

            try
            {
                // Delete sale items first
                var deleteItemsQuery = "DELETE FROM SaleItems WHERE SaleID = @TransactionId";
                await connection.ExecuteAsync(deleteItemsQuery, new { TransactionId = transactionId }, transaction_sql);
                
                // Delete sale
                var deleteSaleQuery = "DELETE FROM Sales WHERE SaleID = @TransactionId AND Status = 'Suspended'";
                var rows = await connection.ExecuteAsync(deleteSaleQuery, new { TransactionId = transactionId }, transaction_sql);
                
                transaction_sql.Commit();
                return rows > 0;
            }
            catch
            {
                transaction_sql.Rollback();
                return false;
            }
        }

        public async Task<bool> SubmitRefundRequestAsync(Transaction refundRequest)
        {
            // For now, we'll create a refund as a negative sale
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction_sql = connection.BeginTransaction();

            try
            {
                // Insert refund sale
                var saleQuery = @"
                    INSERT INTO Sales (TransactionCode, SaleDate, CashierID, 
                        SubTotal, DiscountAmount, TaxAmount, TotalAmount, PaymentMethod, MoMoReference, 
                        AmountReceived, ChangeAmount, Status)
                    VALUES (@TransactionNumber, @TransactionDate, @CashierID, 
                        @Subtotal, @DiscountAmount, @TaxAmount, @TotalAmount, @PaymentMethod, @PaymentReference, 
                        @AmountReceived, @ChangeGiven, 'Refunded');
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var saleId = await connection.QuerySingleAsync<int>(saleQuery, refundRequest, transaction_sql);
                
                // Insert refund sale items
                foreach (var item in refundRequest.Items)
                {
                    var itemQuery = @"
                        INSERT INTO SaleItems (SaleID, ProductID, Quantity, UnitPrice, LineTotal)
                        VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice, @Subtotal)";
                    
                    await connection.ExecuteAsync(itemQuery, new {
                        SaleID = saleId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Subtotal = item.Subtotal
                    }, transaction_sql);

                    // Update stock (add back the refunded quantity)
                    var stockQuery = "UPDATE Products SET CurrentStock = CurrentStock + @Quantity WHERE ProductID = @ProductID";
                    await connection.ExecuteAsync(stockQuery, new { ProductID = item.ProductID, Quantity = item.Quantity }, transaction_sql);
                }

                transaction_sql.Commit();
                Log.Information("Refund recorded: {TransactionCode} - {ItemCount} item(s), amount {Total} GHS",
                    refundRequest.TransactionNumber, refundRequest.Items.Count, refundRequest.TotalAmount);

                await _auditService.LogAsync(
                    refundRequest.CashierID,
                    "Sale Refunded",
                    "Sales",
                    saleId,
                    $"{refundRequest.TransactionNumber}: {refundRequest.Items.Count} item(s) refunded, amount {refundRequest.TotalAmount:0.00} GHS");
                return true;
            }
            catch (Exception ex)
            {
                transaction_sql.Rollback();
                Log.Error(ex, "Refund failed and was rolled back: {TransactionCode}", refundRequest.TransactionNumber);
                return false;
            }
        }

        public async Task<Transaction?> GetSaleByIdAsync(int saleId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sale = await connection.QueryFirstOrDefaultAsync<Transaction>(@"
                SELECT s.SaleID as TransactionID, s.TransactionCode as TransactionNumber, s.SaleDate as TransactionDate,
                       s.CashierID, u.FullName as CashierName, s.SubTotal as Subtotal, s.DiscountAmount, s.TaxAmount, s.TotalAmount,
                       s.PaymentMethod, s.MoMoReference as PaymentReference, s.AmountReceived, s.ChangeAmount as ChangeGiven,
                       s.Status
                FROM Sales s
                LEFT JOIN Users u ON s.CashierID = u.UserID
                WHERE s.SaleID = @SaleID", new { SaleID = saleId });

            if (sale == null) return null;

            var items = await connection.QueryAsync<CartItem>(@"
                SELECT si.ProductID, p.ProductName, si.UnitPrice as UnitPrice, si.Quantity as Quantity,
                       (si.UnitPrice * si.Quantity) as Subtotal
                FROM SaleItems si
                LEFT JOIN Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID = @SaleID", new { SaleID = saleId });

            sale.Items = items.ToList();
            return sale;
        }

        public async Task<List<SaleSummary>> GetSalesAsync(DateTime startInclusive, DateTime endExclusive, string? status = "Completed")
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT s.SaleID, s.TransactionCode, s.SaleDate, u.FullName AS CashierName,
                       s.TotalAmount, s.PaymentMethod, s.Status
                FROM Sales s
                LEFT JOIN Users u ON s.CashierID = u.UserID
                WHERE s.SaleDate >= @Start AND s.SaleDate < @End";

            if (!string.IsNullOrWhiteSpace(status))
                query += " AND s.Status = @Status";

            query += " ORDER BY s.SaleDate DESC";

            var sales = await connection.QueryAsync<SaleSummary>(query,
                new { Start = startInclusive, End = endExclusive, Status = status });
            return sales.ToList();
        }

        public async Task<Transaction?> GetSaleByCodeAsync(string transactionCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var sale = await connection.QueryFirstOrDefaultAsync<Transaction>(@"
                SELECT s.SaleID as TransactionID, s.TransactionCode as TransactionNumber, s.SaleDate as TransactionDate,
                       s.CashierID, u.FullName as CashierName, s.SubTotal as Subtotal, s.DiscountAmount, s.TaxAmount, s.TotalAmount,
                       s.PaymentMethod, s.MoMoReference as PaymentReference, s.AmountReceived, s.ChangeAmount as ChangeGiven,
                       s.Status
                FROM Sales s
                LEFT JOIN Users u ON s.CashierID = u.UserID
                WHERE s.TransactionCode = @Code", new { Code = transactionCode });

            if (sale == null) return null;

            var items = await connection.QueryAsync<CartItem>(@"
                SELECT si.ProductID, p.ProductName, si.UnitPrice as UnitPrice, si.Quantity as Quantity,
                       (si.UnitPrice * si.Quantity) as Subtotal
                FROM SaleItems si
                LEFT JOIN Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID = @SaleID", new { SaleID = sale.TransactionID });

            sale.Items = items.ToList();
            return sale;
        }
    }
}
