using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<List<Product>> GetAllProductsAsync(string searchTerm = "", int? categoryId = null);
        Task<Product?> GetProductByIdAsync(int productId);
        Task<bool> CreateProductAsync(Product product, int userId);
        Task<bool> UpdateProductAsync(Product product, int userId);
        Task<bool> DeleteProductAsync(int productId, int userId);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<bool> StockInAsync(int productId, int quantity, int userId);
        Task<List<Supplier>> GetAllSuppliersAsync();
        Task<int> CreateSupplierAsync(string supplierName);
        Task<bool> UpdateSupplierAsync(int supplierId, string supplierName);
        Task<bool> DeleteSupplierAsync(int supplierId);
        Task<int> CreateCategoryAsync(string categoryName, string description, bool isActive);
        Task<bool> UpdateCategoryAsync(int categoryId, string categoryName, string description, bool isActive);
        Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
