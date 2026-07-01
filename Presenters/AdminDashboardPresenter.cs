using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters
{
    public class AdminDashboardPresenter : IAdminDashboardPresenter
    {
        private IAdminDashboardView? _view;
        private readonly IFinanceRealtimeService _financeService;
        private System.Windows.Forms.Timer? _refreshTimer;

        public AdminDashboardPresenter(IFinanceRealtimeService financeService)
        {
            _financeService = financeService;
        }

        public void SetView(IAdminDashboardView view)
        {
            _view = view;
            _view.DashboardLoaded += OnDashboardLoaded;
            _view.RefreshRequested += OnRefreshRequested;
            _view.KpiCardClicked += OnKpiCardClicked;
        }

        private async void OnDashboardLoaded(object? sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
            StartAutoRefresh();
        }

        private async void OnRefreshRequested(object? sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private void OnKpiCardClicked(object? sender, string cardName)
        {
            // Handle KPI card clicks - navigate to detailed views
            MessageBox.Show($"Navigating to {cardName} details...", "Navigation", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public async Task LoadDashboardDataAsync()
        {
            if (_view == null) return;

            try
            {
                // Load KPI data
                var kpiData = await _financeService.GetKpiDataAsync();
                _view.UpdateKpiData(kpiData);

                // Load alerts
                var alerts = await _financeService.GetAlertsAsync();
                _view.UpdateAlerts(alerts);

                // Load recent activity
                var activities = await _financeService.GetRecentActivityAsync();
                _view.UpdateRecentActivity(activities);

                // Update status bar
                _view.UpdateStatusBar(DateTime.Now);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading dashboard data: {ex.Message}");
            }
        }

        private void StartAutoRefresh()
        {
            _refreshTimer = new System.Windows.Forms.Timer
            {
                Interval = 30000 // 30 seconds
            };
            _refreshTimer.Tick += async (s, e) => await LoadDashboardDataAsync();
            _refreshTimer.Start();
        }
    }
}