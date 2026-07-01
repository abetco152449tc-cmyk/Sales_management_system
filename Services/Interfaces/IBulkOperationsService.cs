using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IBulkOperationsService
    {
        Task<BulkImportResult> ImportProductsFromFileAsync(string filePath, string importedBy);
        Task<List<BulkImportResult>> GetImportHistoryAsync();
        Task<BulkImportResult> GetImportResultByIdAsync(int importId);
        Task<bool> ReimportAsync(int importId, string importedBy);
        Task<byte[]> ExportProductsAsync(string format, bool includeInactive, bool includePricing, bool includeBatches);
        Task<bool> BulkUpdateProductsAsync(BulkUpdateRequest request);
        Task<bool> BulkDeleteProductsAsync(BulkDeleteRequest request);
        Task<List<Product>> GetProductsForBulkUpdateAsync(List<int> productIds);
        Task<List<Product>> GetProductsForBulkDeleteAsync(List<int> productIds);
    }
}
