using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters.Interfaces
{
    public interface IPOSPresenter
    {
        void SetView(IPOSView view);
        Task LoadDataAsync();
        Task SearchProductsAsync(string searchTerm, string searchMode);
        Task AddProductToCartAsync(int productId, int quantity);
        Task UpdateCartItemQuantityAsync(int productId, int quantity);
        Task RemoveProductFromCartAsync(int productId);
        Task ProcessSaleAsync();
        Task SuspendSaleAsync();
        Task ShowQuickAddDialogAsync();
        Task ShowSuspendedSalesDialogAsync();
        Task ShowRefundDialogAsync();
    }
}
