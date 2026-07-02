using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Views.Interfaces
{
    public interface IAdminDashboardView
    {
        void UpdateKpiData(KpiData data);
        void UpdateAlerts(List<AlertItem> alerts);
        void UpdateRecentActivity(List<ActivityItem> activities);
        void UpdateStatusBar(DateTime lastUpdate, bool databaseConnected);
        void UpdateUserIdentity(string identity);
        void ShowError(string message);

        event EventHandler? DashboardLoaded;
        event EventHandler? RefreshRequested;
        event EventHandler<string>? KpiCardClicked;
    }
}