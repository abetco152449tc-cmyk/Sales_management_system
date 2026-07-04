using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Views.Interfaces
{
    public interface IInventoryView
    {
        void DisplayProducts(List<Product> products);
        void DisplayCategories(List<Category> categories);
        void ShowMessage(string message, MessageType type);
        void ClearForm();
        void SetLoading(bool isLoading);
        
        event EventHandler? FormLoaded;
        event EventHandler? SearchRequested;
        event EventHandler? AddProductClicked;
        event EventHandler<int>? EditProductClicked;
        event EventHandler<int>? DuplicateProductClicked;
        event EventHandler<int>? DeleteProductClicked;
        event EventHandler? RefreshRequested;
    }
}
