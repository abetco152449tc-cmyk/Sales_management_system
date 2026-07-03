using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters
{
    public class AdminDashboardPresenter : IAdminDashboardPresenter
    {
        private IAdminDashboardView? _view;
        private readonly IFinanceRealtimeService _financeService;
        private readonly ICurrentUserSession _session;
        private readonly IDataAccessService _dataAccess;
        private System.Windows.Forms.Timer? _refreshTimer;

        public AdminDashboardPresenter(
            IFinanceRealtimeService financeService,
            ICurrentUserSession session,
            IDataAccessService dataAccess)
        {
            _financeService = financeService;
            _session = session;
            _dataAccess = dataAccess;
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
            // Phase 6: the KPI cards show live figures; a drill-down detail view is planned for a later phase.
            // Be honest rather than implying navigation that doesn't happen.
            MessageBox.Show($"A detailed view for \"{cardName}\" isn't available yet — it's planned for a later phase.",
                "Not Yet Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public async Task LoadDashboardDataAsync()
        {
            if (_view == null) return;

            try
            {
                // Show the real logged-in identity up front (no DB round-trip needed).
                _view.UpdateUserIdentity(GetIdentityText());

                // Load KPI data
                var kpiData = await _financeService.GetKpiDataAsync();
                _view.UpdateKpiData(kpiData);

                // Load alerts
                var alerts = await _financeService.GetAlertsAsync();
                _view.UpdateAlerts(alerts);

                // Load recent activity
                var activities = await _financeService.GetRecentActivityAsync();
                _view.UpdateRecentActivity(activities);

                // Update status bar with a real database connectivity check
                var dbConnected = await _dataAccess.TestConnectionAsync();
                _view.UpdateStatusBar(DateTime.Now, dbConnected);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading dashboard data: {ex.Message}");
            }
        }

        private string GetIdentityText()
        {
            if (!_session.IsAuthenticated)
                return "Not signed in";

            // Real logged-in user's role and name, e.g. "Administrator: Kwame Mensah".
            return $"{_session.Role}: {_session.FullName}";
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