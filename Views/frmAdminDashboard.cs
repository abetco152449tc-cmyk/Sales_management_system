using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmAdminDashboard : Form, IAdminDashboardView
    {
        private readonly IAdminDashboardPresenter _presenter;

        public frmAdminDashboard(IAdminDashboardPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetView(this);
            InitializeForm();
        }

        #region IAdminDashboardView Implementation

        public event EventHandler? DashboardLoaded;
        public event EventHandler? RefreshRequested;
        public event EventHandler<string>? KpiCardClicked;

        public void UpdateKpiData(KpiData data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateKpiData(data)));
                return;
            }

            // Update Today's Sales
            lblKPISalesValue.Text = CurrencyFormatter.Format(data.TodaysSales);
            StyleTrend(lblKPISalesTrend, data.SalesTrend);

            // Update Net Profit
            lblKPIProfitValue.Text = CurrencyFormatter.Format(data.NetProfit);
            StyleTrend(lblKPIProfitTrend, data.ProfitTrend);

            // Update Transactions
            lblKPITransactionsValue.Text = data.TransactionsToday.ToString();
            lblKPITransactionsSubtitle.Text = data.TransactionsSubtitle;

            // Update Best Seller
            lblKPIBestSellerValue.Text = data.BestSellerProduct;
            lblKPIBestSellerSubtitle.Text = data.BestSellerSubtitle;

            // Update Active Users
            lblKPIUsersValue.Text = data.ActiveUsers;
            lblKPIUsersSubtitle.Text = data.ActiveUsersSubtitle;

            // Update Low Stock
            lblKPILowStockValue.Text = data.LowStockCount.ToString();
            lblKPILowStockSubtitle.Text = data.LowStockSubtitle;
        }

        public void UpdateAlerts(List<AlertItem> alerts)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateAlerts(alerts)));
                return;
            }

            lstAlerts.Items.Clear();

            foreach (var alert in alerts)
            {
                ListViewItem item = new ListViewItem(alert.Type);
                item.SubItems.Add(alert.Message);
                item.SubItems.Add(alert.Time);

                // Color coding
                if (alert.Type == "CRITICAL")
                    item.ForeColor = Color.FromArgb(244, 67, 54);
                else if (alert.Type == "WARNING")
                    item.ForeColor = Color.FromArgb(255, 152, 0);
                else
                    item.ForeColor = Color.FromArgb(33, 150, 243);

                lstAlerts.Items.Add(item);
            }
        }

        public void UpdateRecentActivity(List<ActivityItem> activities)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateRecentActivity(activities)));
                return;
            }

            lstActivity.Items.Clear();

            foreach (var activity in activities)
            {
                ListViewItem item = new ListViewItem(activity.Activity);
                item.SubItems.Add(activity.Time);
                lstActivity.Items.Add(item);
            }
        }

        public void UpdateStatusBar(DateTime lastUpdate, bool databaseConnected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatusBar(lastUpdate, databaseConnected)));
                return;
            }

            statusLabelLive.Text = $"🟢 Live - Last Update: {lastUpdate:hh:mm:ss tt}";

            // Real, verifiable status only: a live date and an actual database
            // connectivity check. The former "DB: 2.3GB / 10GB | Health: Good"
            // capacity/health figures were hardcoded fakes and were removed.
            string dbStatus = databaseConnected ? "Database: Connected" : "Database: Disconnected";
            statusLabelDateTime.Text = $"{DateTime.Now:dddd, MMMM dd, yyyy} | {dbStatus}";
        }

        public void UpdateUserIdentity(string identity)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateUserIdentity(identity)));
                return;
            }

            lblUserInfo.Text = identity;
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region Initialization

        private void InitializeForm()
        {
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.WindowState = FormWindowState.Maximized;

            WireUpEventHandlers();
            InitializeListViews();
            SetupResponsiveLayout();

            // Trigger dashboard loaded event
            this.Load += (s, e) => DashboardLoaded?.Invoke(this, EventArgs.Empty);
        }

        // Phase 8 (Part 2): the KPI cards and the Alerts/Activity panels were positioned at fixed
        // x/widths, so at the real (maximized) window width they stopped well short of the right
        // edge and left a large blank strip. The container (pnlMainContent) already docks to fill,
        // so the fix is to reflow its children to the full available width. Right-hugging chips and
        // header buttons are anchored so they follow the widening cards; the cards themselves are
        // distributed by LayoutDashboardResponsive() on load and on every resize.
        private void SetupResponsiveLayout()
        {
            // KPI "LIVE" chips sit near the right edge of each card — anchor them so they stay there.
            foreach (var badge in new[] { lblKPISalesBadge, lblKPIProfitBadge, lblKPITransactionsBadge,
                                          lblKPIBestSellerBadge, lblKPIUsersBadge, lblKPILowStockBadge })
            {
                badge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // Card-header action buttons hug the right of their (docked) header panels.
            foreach (var btn in new[] { btnViewAllAlerts, btnDismissAllAlerts, btnAlertSettings,
                                        btnViewAllActivity, btnClearActivity, btnActivityFilter })
            {
                btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // Reflow whenever the content area changes width (maximize/restore/drag-resize).
            pnlMainContent.SizeChanged += (s, e) => LayoutDashboardResponsive();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // First layout at the real, maximized client width (design-time sizes are much smaller).
            LayoutDashboardResponsive();
        }

        // Distributes each row's cards across the full width of that row. Rows are Dock.Top, so each
        // row's ClientSize.Width already tracks the content area (and excludes any scrollbar).
        private void LayoutDashboardResponsive()
        {
            if (pnlMainContent == null || pnlKPIRow1 == null) return;

            pnlMainContent.SuspendLayout();
            try
            {
                LayoutRowOfThree(pnlKPIRow1, pnlKPISales, pnlKPIProfit, pnlKPITransactions);
                LayoutRowOfThree(pnlKPIRow2, pnlKPIBestSeller, pnlKPIUsers, pnlKPILowStock);
                LayoutRowOfTwo(pnlTwoColumn, pnlAlertsCard, pnlActivityCard);
                LayoutQuickActions();
                StretchListColumns();
            }
            finally
            {
                pnlMainContent.ResumeLayout();
            }
        }

        // Three equal cards with a 10px outer margin and 11px gaps; the last card consumes the
        // remainder so integer rounding never leaves a sliver of dead space on the right.
        private static void LayoutRowOfThree(Panel row, Control c1, Control c2, Control c3)
        {
            const int margin = 10, gap = 11;
            int w = row.ClientSize.Width;
            int cardW = (w - 2 * margin - 2 * gap) / 3;
            if (cardW < 60) return;

            int y = c1.Top, h = c1.Height;
            c1.SetBounds(margin, y, cardW, h);
            c2.SetBounds(margin + cardW + gap, y, cardW, h);
            int x3 = margin + 2 * (cardW + gap);
            c3.SetBounds(x3, y, w - margin - x3, h);
        }

        // Two equal cards (Alerts | Activity) with a 10px outer margin and 10px gap.
        private static void LayoutRowOfTwo(Panel row, Control c1, Control c2)
        {
            const int margin = 10, gap = 10;
            int w = row.ClientSize.Width;
            int cardW = (w - 2 * margin - gap) / 2;
            if (cardW < 80) return;

            int y = c1.Top, h = c1.Height;
            c1.SetBounds(margin, y, cardW, h);
            int x2 = margin + cardW + gap;
            c2.SetBounds(x2, y, w - margin - x2, h);
        }

        // The six quick-action tiles stretch to fill the row so they line up with the sections above.
        private void LayoutQuickActions()
        {
            const int outerMargin = 10, edge = 5, gap = 10;
            int gridW = pnlQuickActions.ClientSize.Width - 2 * outerMargin;
            if (gridW <= 0) return;
            pnlActionsGrid.SetBounds(outerMargin, pnlActionsGrid.Top, gridW, pnlActionsGrid.Height);

            var buttons = new[] { btnActionViewSales, btnActionAddProduct, btnActionViewInventory,
                                  btnActionGenerateReport, btnActionManageExpenses, btnActionManageUsers };
            int innerW = pnlActionsGrid.ClientSize.Width;
            int n = buttons.Length;
            int baseW = (innerW - 2 * edge - (n - 1) * gap) / n;
            if (baseW < 60) return;

            int y = buttons[0].Top, h = buttons[0].Height;
            for (int i = 0; i < n; i++)
            {
                int x = edge + i * (baseW + gap);
                int bw = (i == n - 1) ? innerW - edge - x : baseW;
                buttons[i].SetBounds(x, y, bw, h);
            }
        }

        // Let the descriptive column of each list soak up the extra width so the widened cards
        // don't leave trailing blank space to the right of the last column.
        private void StretchListColumns()
        {
            if (lstAlerts.Columns.Count >= 3)
            {
                int fill = lstAlerts.ClientSize.Width - lstAlerts.Columns[0].Width - lstAlerts.Columns[2].Width;
                lstAlerts.Columns[1].Width = Math.Max(200, fill);
            }
            if (lstActivity.Columns.Count >= 2)
            {
                int fill = lstActivity.ClientSize.Width - lstActivity.Columns[1].Width;
                lstActivity.Columns[0].Width = Math.Max(200, fill);
            }
        }

        private void WireUpEventHandlers()
        {
            // Menu Bar Events (Phase 6: Backup and the other inert items were removed from the menu, so no wiring remains for them)
            this.menuFileNewSale.Click += MenuFileNewSale_Click;
            this.menuFileExit.Click += MenuFileExit_Click;
            this.menuViewRefresh.Click += (s, e) => RefreshRequested?.Invoke(this, EventArgs.Empty);
            this.menuViewFullScreen.Click += MenuViewFullScreen_Click;
            this.menuHelpAbout.Click += (s, e) => MessageBox.Show("Inventory and Sales Management System v1.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Sidebar Events
            this.btnSidebarDashboard.Click += BtnSidebarDashboard_Click;
            this.btnSidebarSales.Click += BtnSidebarSales_Click;
            this.btnSidebarInventory.Click += BtnSidebarInventory_Click;
            this.btnSidebarExpenses.Click += BtnSidebarExpenses_Click;
            this.btnSidebarUsers.Click += BtnSidebarUsers_Click;
            this.btnSidebarReports.Click += BtnSidebarReports_Click;
            this.btnSidebarSettings.Click += BtnSidebarSettings_Click;

            // KPI Card Events
            this.pnlKPISales.Click += (s, e) => KpiCardClicked?.Invoke(this, "Sales");
            this.pnlKPIProfit.Click += (s, e) => KpiCardClicked?.Invoke(this, "Profit");
            this.pnlKPITransactions.Click += (s, e) => KpiCardClicked?.Invoke(this, "Transactions");
            this.pnlKPIBestSeller.Click += (s, e) => KpiCardClicked?.Invoke(this, "BestSeller");
            this.pnlKPIUsers.Click += (s, e) => KpiCardClicked?.Invoke(this, "Users");
            this.pnlKPILowStock.Click += (s, e) => KpiCardClicked?.Invoke(this, "LowStock");

            // Alert Panel Events
            this.btnViewAllAlerts.Click += BtnViewAllAlerts_Click;
            this.btnDismissAllAlerts.Click += BtnDismissAllAlerts_Click;

            // Activity Panel Events
            this.btnViewAllActivity.Click += BtnViewAllActivity_Click;
            this.btnClearActivity.Click += BtnClearActivity_Click;

            // Quick Action Events. Phase 9: every tile now routes to a real screen — the remaining
            // ShowComingSoon calls on these were replaced when Expenses/Users/Reports were built, and
            // "Add Product" opens the Inventory screen (where the Phase 7 product editor lives).
            this.btnActionViewSales.Click += BtnSidebarSales_Click;
            this.btnActionAddProduct.Click += (s, e) => BtnSidebarInventory_Click(s, e);
            this.btnActionViewInventory.Click += (s, e) => BtnSidebarInventory_Click(s, e);
            this.btnActionGenerateReport.Click += (s, e) => BtnSidebarReports_Click(s, e);
            this.btnActionManageExpenses.Click += (s, e) => BtnSidebarExpenses_Click(s, e);
            this.btnActionManageUsers.Click += (s, e) => BtnSidebarUsers_Click(s, e);

            // Logout
            this.btnLogout.Click += BtnLogout_Click;
        }

        // Colours a KPI trend chip by its real direction so the styling can't contradict the data
        // (the designer default is a fixed green "positive" chip; real trends can be flat or down).
        private static void StyleTrend(Label label, string text)
        {
            label.Text = text;
            if (text.StartsWith("↗"))
            {
                label.BackColor = Color.FromArgb(232, 245, 233);
                label.ForeColor = Color.FromArgb(46, 125, 50);
            }
            else if (text.StartsWith("↘"))
            {
                label.BackColor = Color.FromArgb(253, 236, 234);
                label.ForeColor = Color.FromArgb(198, 40, 40);
            }
            else
            {
                // Neutral / no-prior-data messages get a quiet grey chip.
                label.BackColor = Color.FromArgb(238, 238, 238);
                label.ForeColor = Color.FromArgb(90, 90, 90);
            }
        }

        private void InitializeListViews()
        {
            // Initialize Alerts ListView
            lstAlerts.Columns.Clear();
            lstAlerts.Columns.Add("Type", 80);
            lstAlerts.Columns.Add("Message", 350);
            lstAlerts.Columns.Add("Time", 100);

            // Initialize Activity ListView
            lstActivity.Columns.Clear();
            lstActivity.Columns.Add("Activity", 400);
            lstActivity.Columns.Add("Time", 120);
        }

        #endregion

        #region Event Handlers

        private void MenuFileNewSale_Click(object? sender, EventArgs e)
        {
            // Open the real Point of Sale screen (same path as the Sales sidebar button).
            BtnSidebarSales_Click(sender, e);
        }

        // Phase 6: honest, consistent message for actions whose backing module isn't built yet.
        private void ShowComingSoon(string moduleName)
        {
            MessageBox.Show(
                $"The {moduleName} module isn't available in this version yet — it's planned for a later phase.",
                "Not Yet Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MenuFileExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuViewFullScreen_Click(object? sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
        }

        private void BtnSidebarDashboard_Click(object? sender, EventArgs e)
        {
            UpdateSidebarSelection(btnSidebarDashboard);
        }

        private void BtnSidebarSales_Click(object? sender, EventArgs e)
        {
            var posForm = Program.ServiceProvider?.GetService(typeof(frmPOS)) as frmPOS;
            if (posForm != null)
            {
                posForm.ShowDialog();
            }
            UpdateSidebarSelection(btnSidebarSales);
        }

        private void BtnSidebarInventory_Click(object? sender, EventArgs e)
        {
            var inventoryForm = Program.ServiceProvider?.GetService(typeof(frmInventory)) as frmInventory;
            if (inventoryForm != null)
            {
                inventoryForm.ShowDialog();
            }
            UpdateSidebarSelection(btnSidebarInventory);
        }

        private void BtnSidebarExpenses_Click(object? sender, EventArgs e)
        {
            // Phase 9: Expenses is now a real, light CRUD screen (was a coming-soon stub).
            OpenModule<frmExpenses>();
            UpdateSidebarSelection(btnSidebarExpenses);
        }

        private void BtnSidebarUsers_Click(object? sender, EventArgs e)
        {
            // Phase 9: read-only Users list (was a coming-soon stub).
            OpenModule<frmUsers>();
            UpdateSidebarSelection(btnSidebarUsers);
        }

        private void BtnSidebarReports_Click(object? sender, EventArgs e)
        {
            // Phase 9: real Sales report + completed-sale history (was a coming-soon stub).
            OpenModule<frmReports>();
            UpdateSidebarSelection(btnSidebarReports);
        }

        private void BtnSidebarSettings_Click(object? sender, EventArgs e)
        {
            // Phase 9: basic Settings / store profile (was a coming-soon stub).
            OpenModule<frmSettings>();
            UpdateSidebarSelection(btnSidebarSettings);
        }

        // Resolves a module form from the DI container and shows it modally. Central so every
        // sidebar/quick-action entry point handles resolution failures the same way.
        private void OpenModule<TForm>() where TForm : Form
        {
            try
            {
                if (Program.ServiceProvider?.GetService(typeof(TForm)) is TForm form)
                    form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open this screen: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSidebarSelection(Button selectedButton)
        {
            // Reset all buttons
            btnSidebarDashboard.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarDashboard.Font = new Font("Segoe UI", 10F);
            btnSidebarSales.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSales.Font = new Font("Segoe UI", 10F);
            btnSidebarInventory.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarInventory.Font = new Font("Segoe UI", 10F);
            btnSidebarExpenses.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarExpenses.Font = new Font("Segoe UI", 10F);
            btnSidebarUsers.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarUsers.Font = new Font("Segoe UI", 10F);
            btnSidebarReports.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarReports.Font = new Font("Segoe UI", 10F);
            btnSidebarSettings.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSettings.Font = new Font("Segoe UI", 10F);

            // Highlight selected
            selectedButton.BackColor = Color.FromArgb(0, 120, 212);
            selectedButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void BtnViewAllAlerts_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("full Alert Management");
        }

        private void BtnDismissAllAlerts_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Mark all alerts as read?", "Dismiss All", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                lstAlerts.Items.Clear();
                MessageBox.Show("All alerts dismissed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnViewAllActivity_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("full Activity History");
        }

        private void BtnClearActivity_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Clear activity log?", "Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                lstActivity.Items.Clear();
                MessageBox.Show("Activity log cleared!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        #endregion
    }
}
