using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters.Interfaces
{
    public interface IAdminDashboardPresenter
    {
        void SetView(IAdminDashboardView view);
        Task LoadDashboardDataAsync();
    }
}