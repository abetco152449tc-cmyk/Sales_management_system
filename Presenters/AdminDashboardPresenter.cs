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
        private bool _errorShown;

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
            _view.DashboardClosed += OnDashboardClosed;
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

        // Without this the timer kept querying (and could raise errors) after logout.
        private void OnDashboardClosed(object? sender, EventArgs e)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            _refreshTimer = null;
            _view = null;
        }

        public async Task LoadDashboardDataAsync()
        {
            if (_view == null) return;

            try
            {
                // Show the real logged-in identity up front (no DB round-trip needed).
                _view.UpdateUserIdentity(GetIdentityText());

                // Check first, so an unreachable database is reported on screen rather than as zeros.
                var dbConnected = await _dataAccess.TestConnectionAsync();

                // Load KPI data
                var kpiData = await _financeService.GetKpiDataAsync();
                _view?.UpdateKpiData(kpiData);

                // Load alerts
                var alerts = await _financeService.GetAlertsAsync();
                _view?.UpdateAlerts(alerts);

                // Load recent activity
                var activities = await _financeService.GetRecentActivityAsync();
                _view?.UpdateRecentActivity(activities);

                // The dashboard may have been closed while the queries ran.
                _view?.UpdateStatusBar(DateTime.Now, dbConnected);
            }
            catch (Exception ex)
            {
                // Report once; a popup every 30 seconds would lock the user out of the app.
                if (!_errorShown)
                {
                    _errorShown = true;
                    _view?.ShowError($"Error loading dashboard data: {ex.Message}");
                }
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