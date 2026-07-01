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
        Task<bool> ResumeTransactionAsync(int transactionId);
        Task<bool> DeleteSuspendedTransactionAsync(int transactionId);
        Task<bool> SubmitRefundRequestAsync(Transaction refundRequest);
        Task<Transaction?> GetSaleByIdAsync(int saleId);
        Task<Transaction?> GetSaleByCodeAsync(string transactionCode);
        Task<List<Product>> SearchProductsAdvancedAsync(string searchTerm, string searchMode, int? categoryId, int? supplierId, bool? inStockOnly);
    }
}
