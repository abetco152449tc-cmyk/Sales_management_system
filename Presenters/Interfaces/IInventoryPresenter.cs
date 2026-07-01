using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters.Interfaces
{
    public interface IInventoryPresenter
    {
        void SetView(IInventoryView view);
        Task LoadDataAsync();
    }
}
