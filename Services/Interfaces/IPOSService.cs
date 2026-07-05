using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IPOSService
    {
        Task<List<Product>> SearchProductsAsync(string searchTerm, string searchMode = "Name");
        Task<List<Product>> GetProductsByCategoryAsync(int? categoryId);
        Task<List<Product>> GetRecentlySoldProductsAsync(int limit = 10);
        Task<bool> CheckStockAsync(int productId, int quantity);
        Task<bool> ProcessTransactionAsync(Transaction transaction);
        Task<bool> SuspendTransactionAsync(Transaction transaction);
        Task<List<Transaction>> GetSuspendedTransactionsAsync(int? cashierId = null);
        // Returns the held sale (with its items) so the POS can repopulate the cart, and consumes
        // the draft rows. Null if the id isn't a suspended sale.
        Task<Transaction?> ResumeTransactionAsync(int transactionId);
        Task<bool> DeleteSuspendedTransactionAsync(int transactionId);
        Task<bool> SubmitRefundRequestAsync(Transaction refundRequest);
        Task<Transaction?> GetSaleByIdAsync(int saleId);
        Task<Transaction?> GetSaleByCodeAsync(string transactionCode);
        // Sales report / completed-sale history (Phase 9): header rows for sales in a half-open
        // [start, end) date window, optionally filtered by status (default: Completed).
        Task<List<SaleSummary>> GetSalesAsync(DateTime startInclusive, DateTime endExclusive, string? status = "Completed");
        Task<List<Product>> SearchProductsAdvancedAsync(string searchTerm, string searchMode, int? categoryId, int? supplierId, bool? inStockOnly);
    }
}
