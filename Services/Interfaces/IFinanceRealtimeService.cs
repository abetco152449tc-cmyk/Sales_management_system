using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IFinanceRealtimeService
    {
        Task<KpiData> GetKpiDataAsync();
        Task<List<AlertItem>> GetAlertsAsync();
        Task<List<ActivityItem>> GetRecentActivityAsync();
    }
}