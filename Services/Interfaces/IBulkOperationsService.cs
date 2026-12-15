using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IBulkOperationsService
    {
        Task<BulkImportResult> ImportProductsFromFileAsync(string filePath, int userId);
        /// <summary>CSV text with the expected headers and one example row.</summary>
        string BuildTemplate();
    }
}
