using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmAdminDashboard : Form, IAdminDashboardView
    {
        private readonly IAdminDashboardPresenter _presenter;
        private bool _canManageUsers;

        public frmAdminDashboard(IAdminDashboardPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetView(this);
            InitializeForm();
            ApplyRoleAccess();
            ModernTheme.Apply(this);
            StyleModernDashboard();
        }

        // Sidebar follows the signed-in role: Administrator sees everything; a Manager has no
        // Users / Settings; the Audit Report entry is added for roles allowed to view it.
        private void ApplyRoleAccess()
        {
            var session = Program.ServiceProvider?.GetService(typeof(Services.Interfaces.ICurrentUserSession)) as Services.Interfaces.ICurrentUserSession;
            var role = session?.Role ?? string.Empty;

            picLogo.BackColor = Color.Transparent;

            _canManageUsers = RolePolicy.CanManageUsers(role);
            btnSidebarUsers.Visible = btnActionManageUsers.Enabled = _canManageUsers;

            // Buttons with nothing behind them are not shown.
            btnDismissAllAlerts.Visible = btnAlertSettings.Visible = false;
            btnClearActivity.Visible = btnActivityFilter.Visible = false;
            btnViewAllActivity.Visible = RolePolicy.CanViewAuditReport(role);
            btnSidebarSettings.Visible = RolePolicy.CanAccessSettings(role);
            btnSidebarExpenses.Visible = RolePolicy.CanAccessExpenses(role);
            btnActionManageUsers.Visible = RolePolicy.CanManageUsers(role);

            if (RolePolicy.CanViewAuditReport(role))
            {
                var audit = new Button
                {
                    Name = "btnSidebarAudit", Text = "Audit Report", Dock = DockStyle.Top, Height = btnSidebarReports.Height,
                    FlatStyle = FlatStyle.Flat, Font = btnSidebarReports.Font, ForeColor = btnSidebarReports.ForeColor,
                    BackColor = ModernTheme.SidebarBackground, TextAlign = btnSidebarReports.TextAlign,
                    Padding = btnSidebarReports.Padding, Cursor = Cursors.Hand
                };
                audit.FlatAppearance.BorderSize = 0;
                audit.Click += (s, e) => OpenModule<frmAuditReport>();
                ModernTheme.AttachSidebarItem(audit, "");
                pnlSidebar.Controls.Add(audit);
                // Dock.Top stacks by child index; put it directly beneath Reports.
                pnlSidebar.Controls.SetChildIndex(audit, pnlSidebar.Controls.GetChildIndex(btnSidebarReports));
            }
        }

        #region Modern dashboard look (white top bar, navy sidebar with pill, rounded cards, tiles)

        private readonly Panel _avatar = new() { Size = new Size(36, 36) };
        private string _initials = "SA";

        private void StyleModernDashboard()
        {
            var teal = ModernTheme.AccentBlue;
            menuStrip.Visible = false; // every action is on the sidebar / quick actions

            // ---- top bar -------------------------------------------------------------
            pnlTopNav.BackColor = Color.White;
            pnlTopNav.Height = 62;
            lblSystemName.ForeColor = ModernTheme.TextPrimary;
            lblSystemName.Font = new Font("Segoe UI Semibold", 11.5F);
            lblSystemName.BackColor = Color.White;
            lblSystemName.Location = new Point(66, 20);
            picLogo.Size = new Size(170, 42);
            picLogo.Location = new Point(18, 8);
            picLogo.BackColor = Color.White;
            picLogo.Image = Branding.Logo;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            lblSystemName.Visible = false; // the logo carries the name

            btnLogout.BackColor = Color.FromArgb(254, 242, 242);
            btnLogout.ForeColor = ModernTheme.DangerText;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(252, 202, 202);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnLogout.Size = new Size(78, 34);
            btnLogout.Font = new Font("Segoe UI Semibold", 9F);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            lblUserInfo.BackColor = Color.White;
            lblUserInfo.ForeColor = ModernTheme.TextPrimary;
            lblUserInfo.Font = new Font("Segoe UI Semibold", 9F);
            lblUserInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblUserInfo.Size = new Size(190, 38);
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            _avatar.BackColor = Color.White;
            _avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var br = new SolidBrush(ModernTheme.PrimaryLight);
                e.Graphics.FillEllipse(br, 0, 0, 35, 35);
                using var f = new Font("Segoe UI Semibold", 9F);
                TextRenderer.DrawText(e.Graphics, _initials, f, new Rectangle(0, 0, 36, 36), teal,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
            pnlTopNav.Controls.Add(_avatar);
            pnlTopNav.Paint += (s, e) => { using var pen = new Pen(ModernTheme.CardBorder); e.Graphics.DrawLine(pen, 0, pnlTopNav.Height - 1, pnlTopNav.Width, pnlTopNav.Height - 1); };
            void LayoutTop()
            {
                btnLogout.Location = new Point(pnlTopNav.Width - 20 - btnLogout.Width, 14);
                lblUserInfo.Location = new Point(btnLogout.Left - 14 - lblUserInfo.Width, 12);
                _avatar.Location = new Point(lblUserInfo.Left - 10 - _avatar.Width, 13);
            }
            pnlTopNav.SizeChanged += (s, e) => LayoutTop();
            LayoutTop();

            // ---- sidebar ---------------------------------------------------------------
            pnlSidebar.BackColor = ModernTheme.SidebarBackground;
            pnlSidebar.Width = 230;
            pnlSidebar.Padding = new Padding(0, 14, 0, 0);
            ModernTheme.AttachSidebarItem(btnSidebarDashboard, "\uE80F");
            ModernTheme.AttachSidebarItem(btnSidebarSales, "\uE9D9");
            ModernTheme.AttachSidebarItem(btnSidebarInventory, "\uE7B8");
            ModernTheme.AttachSidebarItem(btnSidebarExpenses, "\uE8C7");
            ModernTheme.AttachSidebarItem(btnSidebarUsers, "\uE716");
            ModernTheme.AttachSidebarItem(btnSidebarReports, "\uE9F9");
            ModernTheme.AttachSidebarItem(btnSidebarSettings, "\uE713");
            foreach (var b in new[] { btnSidebarDashboard, btnSidebarSales, btnSidebarInventory, btnSidebarExpenses, btnSidebarUsers, btnSidebarReports, btnSidebarSettings })
                b.Height = 46;

            // ---- page ------------------------------------------------------------------
            pnlMainContent.BackColor = ModernTheme.PageBackground;
            pnlMainContent.Padding = new Padding(28, 18, 28, 20);
            foreach (var row in new Control[] { pnlKPIRow1, pnlKPIRow2, pnlTwoColumn, pnlQuickActions, pnlActionsGrid })
                row.BackColor = ModernTheme.PageBackground;
            lblPageTitle.ForeColor = ModernTheme.TextPrimary;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 20F);
            lblPageTitle.BackColor = ModernTheme.PageBackground;
            lblPageTitle.Height = 42;
            var sub = new Label
            {
                Text = "Live overview of sales, stock and system activity", Dock = DockStyle.Top, Height = 28,
                ForeColor = ModernTheme.TextSecondary, Font = new Font("Segoe UI", 10F), BackColor = ModernTheme.PageBackground
            };
            pnlMainContent.Controls.Add(sub);
            pnlMainContent.Controls.SetChildIndex(sub, pnlMainContent.Controls.GetChildIndex(lblPageTitle));

            // ---- cards -----------------------------------------------------------------
            foreach (var card in new Control[] { pnlKPISales, pnlKPIProfit, pnlKPITransactions, pnlKPIBestSeller, pnlKPIUsers, pnlKPILowStock, pnlAlertsCard, pnlActivityCard })
                ModernTheme.RoundCard(card, 12);
            foreach (var v in new[] { lblKPISalesValue, lblKPIProfitValue, lblKPITransactionsValue })
                v.ForeColor = teal;
            lblKPIBestSellerValue.ForeColor = Color.FromArgb(67, 56, 202);
            lblKPIUsersValue.ForeColor = Color.FromArgb(67, 56, 202);
            lblKPILowStockValue.ForeColor = ModernTheme.DangerText;
            foreach (var l in new[] { lblKPISalesTitle, lblKPIProfitTitle, lblKPITransactionsTitle, lblKPIBestSellerTitle, lblKPIUsersTitle, lblKPILowStockTitle })
                l.Font = new Font("Segoe UI Semibold", 8.5F);
            foreach (var badge in new[] { lblKPISalesBadge, lblKPIProfitBadge, lblKPITransactionsBadge, lblKPIBestSellerBadge, lblKPIUsersBadge, lblKPILowStockBadge })
            {
                badge.Text = "\u25CF LIVE";
                badge.BackColor = Color.FromArgb(220, 252, 231);
                badge.ForeColor = Color.FromArgb(22, 101, 52);
                badge.Font = new Font("Segoe UI Semibold", 7.5F);
            }
            pnlKPILowStock.BackColor = Color.FromArgb(254, 242, 242);
            foreach (var h in new[] { pnlAlertsHeader, pnlActivityHeader })
                h.BackColor = Color.White;
            foreach (var h in new[] { pnlAlertsContent, pnlActivityContent })
                h.BackColor = Color.White;
            lblAlertsTitle.Font = new Font("Segoe UI Semibold", 10.5F);
            lblActivityTitle.Font = new Font("Segoe UI Semibold", 10.5F);
            lblQuickActionsTitle.Font = new Font("Segoe UI Semibold", 12F);
            lblQuickActionsTitle.ForeColor = ModernTheme.TextPrimary;

            CompactLayout();

            // ---- alerts list: header text + CRITICAL / WARNING pills ---------------------
            var rowHeight = new ImageList { ImageSize = new Size(1, 40) };
            lstAlerts.SmallImageList = rowHeight;
            lstActivity.SmallImageList = rowHeight;
            foreach (var lv in new[] { lstAlerts, lstActivity })
            {
                lv.OwnerDraw = true;
                lv.BorderStyle = BorderStyle.None;
                lv.FullRowSelect = true;
                lv.HeaderStyle = ColumnHeaderStyle.Nonclickable;
                lv.BackColor = Color.White;
                lv.DrawColumnHeader += (s, e) =>
                {
                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);
                    using var f = new Font("Segoe UI Semibold", 8F);
                    TextRenderer.DrawText(e.Graphics, e.Header!.Text.ToUpperInvariant(), f, new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height),
                        ModernTheme.TextSecondary, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | (e.ColumnIndex == ((ListView)s!).Columns.Count - 1 ? TextFormatFlags.Right : 0));
                    using var pen = new Pen(ModernTheme.CardBorder);
                    e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                };
                lv.DrawItem += (s, e) => { };
                lv.DrawSubItem += (s, e) =>
                {
                    var lvw = (ListView)s!;
                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);
                    using var pen = new Pen(Color.FromArgb(241, 245, 249));
                    e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                    string text = e.SubItem!.Text;
                    if (lvw == lstAlerts && e.ColumnIndex == 0)
                    {
                        var (bg, fg) = text switch
                        {
                            "CRITICAL" => (ModernTheme.DangerLight, ModernTheme.DangerText),
                            "WARNING" => (Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
                            _ => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175))
                        };
                        ModernTheme.DrawPill(e.Graphics, e.Bounds, text, bg, fg);
                        return;
                    }
                    bool last = e.ColumnIndex == lvw.Columns.Count - 1 && lvw.Columns.Count > 1;
                    using var font = new Font("Segoe UI", 9F);
                    TextRenderer.DrawText(e.Graphics, text, font, new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height),
                        last ? ModernTheme.TextSecondary : ModernTheme.TextPrimary,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | (last ? TextFormatFlags.Right : TextFormatFlags.Left));
                };
            }
            // Item colour-coding (red text) is now done by the pills; keep message text neutral.


            // ---- quick action tiles ----------------------------------------------------
            ModernTheme.AttachTile(btnActionViewSales, "\uE9D9", "View Sales");
            ModernTheme.AttachTile(btnActionAddProduct, "\uE710", "Add Product");
            ModernTheme.AttachTile(btnActionViewInventory, "\uE7B8", "View Inventory");
            ModernTheme.AttachTile(btnActionGenerateReport, "\uE9F9", "Generate Report");
            ModernTheme.AttachTile(btnActionManageExpenses, "\uE8C7", "Manage Expenses");
            ModernTheme.AttachTile(btnActionManageUsers, "\uE716", "Manage Users");
        }

        // Sizes everything so the whole dashboard, quick actions included, fits a 1080p screen
        // without scrolling (the content area still scrolls on smaller displays).
        private void CompactLayout()
        {
            int S(int v) => DialogTheme.Scale(this, v);

            pnlKPIRow1.Height = pnlKPIRow2.Height = S(124);
            foreach (var card in new Control[] { pnlKPISales, pnlKPIProfit, pnlKPITransactions, pnlKPIBestSeller, pnlKPIUsers, pnlKPILowStock })
            {
                card.Top = S(6);
                card.Height = S(114);
            }
            foreach (var title in new[] { lblKPISalesTitle, lblKPIProfitTitle, lblKPITransactionsTitle, lblKPIBestSellerTitle, lblKPIUsersTitle, lblKPILowStockTitle })
            {
                title.AutoSize = true;
                title.Location = new Point(S(14), S(12));
            }
            foreach (var value in new[] { lblKPISalesValue, lblKPIProfitValue, lblKPITransactionsValue, lblKPIUsersValue, lblKPILowStockValue })
            {
                value.AutoSize = true;
                value.Font = new Font("Segoe UI Semibold", 22F);
                value.Location = new Point(S(10), S(34));
            }
            lblKPIBestSellerValue.AutoSize = true;
            lblKPIBestSellerValue.Font = new Font("Segoe UI Semibold", 15F);
            lblKPIBestSellerValue.Location = new Point(S(11), S(42));
            foreach (var note in new[] { lblKPISalesTrend, lblKPIProfitTrend, lblKPITransactionsSubtitle, lblKPIBestSellerSubtitle, lblKPIUsersSubtitle, lblKPILowStockSubtitle })
            {
                note.AutoSize = true;
                note.Padding = new Padding(0);
                note.Location = new Point(S(14), S(86));
            }
            foreach (var trend in new[] { lblKPISalesTrend, lblKPIProfitTrend })
                trend.Padding = new Padding(S(6), S(2), S(6), S(2));

            pnlTwoColumn.Height = S(216);
            foreach (var card in new Control[] { pnlAlertsCard, pnlActivityCard })
            {
                card.Top = S(6);
                card.Height = S(204);
            }
            pnlAlertsContent.Padding = pnlActivityContent.Padding = new Padding(S(10), S(4), S(10), S(8));

            pnlQuickActions.Height = S(130);
            lblQuickActionsTitle.Location = new Point(S(10), S(6));
            pnlActionsGrid.SetBounds(pnlActionsGrid.Left, S(34), pnlActionsGrid.Width, S(92));
            foreach (var tile in new[] { btnActionViewSales, btnActionAddProduct, btnActionViewInventory, btnActionGenerateReport, btnActionManageExpenses, btnActionManageUsers })
            {
                tile.Top = S(3);
                tile.Height = S(86);
            }
        }

        private void SetUserIdentityText(string identity)
        {
            // "Administrator: System Administrator" -> name over role, avatar initials.
            string role = string.Empty, name = identity;
            int i = identity.IndexOf(':');
            if (i > 0) { role = identity[..i].Trim(); name = identity[(i + 1)..].Trim(); }
            lblUserInfo.Text = string.IsNullOrEmpty(role) ? name : name + Environment.NewLine + role;
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _initials = parts.Length == 0 ? "?" : (parts.Length == 1 ? parts[0][..1] : parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
            _avatar.Invalidate();
        }

        #endregion

        #region IAdminDashboardView Implementation

        public event EventHandler? DashboardLoaded;
        public event EventHandler? RefreshRequested;
        public event EventHandler? DashboardClosed;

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
                    item.ForeColor = Color.FromArgb(220, 38, 38);
                else if (alert.Type == "WARNING")
                    item.ForeColor = Color.FromArgb(255, 152, 0);
                else
                    item.ForeColor = Color.FromArgb(33, 150, 243);

                lstAlerts.Items.Add(item);
            }
            StretchListColumns();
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
            if (lstActivity.Items.Count == 0) lstActivity.Items.Add(new ListViewItem("No recent activity"));
        }

        public void UpdateStatusBar(DateTime lastUpdate, bool databaseConnected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatusBar(lastUpdate, databaseConnected)));
                return;
            }

            statusLabelLive.Text = $"Live - Last Update: {lastUpdate:hh:mm:ss tt}";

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

            SetUserIdentityText(identity);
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

            pnlAlertsHeader.SizeChanged += (s, e) => btnViewAllAlerts.Left = pnlAlertsHeader.Width - btnViewAllAlerts.Width - DialogTheme.Scale(this, 12);
            pnlActivityHeader.SizeChanged += (s, e) => btnViewAllActivity.Left = pnlActivityHeader.Width - btnViewAllActivity.Width - DialogTheme.Scale(this, 12);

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
            int scrollbar = SystemInformation.VerticalScrollBarWidth + 2;
            if (lstAlerts.Columns.Count >= 3)
            {
                lstAlerts.Columns[0].Width = DialogTheme.Scale(this, 86);
                lstAlerts.Columns[2].Width = DialogTheme.Scale(this, 76);
                int fill = lstAlerts.ClientSize.Width - lstAlerts.Columns[0].Width - lstAlerts.Columns[2].Width - scrollbar;
                lstAlerts.Columns[1].Width = Math.Max(200, fill);
            }
            if (lstActivity.Columns.Count >= 2)
            {
                lstActivity.Columns[1].Width = DialogTheme.Scale(this, 96);
                int fill = lstActivity.ClientSize.Width - lstActivity.Columns[1].Width - scrollbar;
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
            this.menuHelpAbout.Click += (s, e) => MessageBox.Show("Sales Management System v1.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Sidebar Events
            this.btnSidebarDashboard.Click += BtnSidebarDashboard_Click;
            this.btnSidebarSales.Click += BtnSidebarSales_Click;
            this.btnSidebarInventory.Click += BtnSidebarInventory_Click;
            this.btnSidebarExpenses.Click += BtnSidebarExpenses_Click;
            this.btnSidebarUsers.Click += BtnSidebarUsers_Click;
            this.btnSidebarReports.Click += BtnSidebarReports_Click;
            this.btnSidebarSettings.Click += BtnSidebarSettings_Click;

            // KPI cards open the screen behind the figure. Clicks on a card's labels count too.
            WireCard(pnlKPISales, () => BtnSidebarReports_Click(this, EventArgs.Empty));
            WireCard(pnlKPIProfit, () => BtnSidebarReports_Click(this, EventArgs.Empty));
            WireCard(pnlKPITransactions, () => BtnSidebarReports_Click(this, EventArgs.Empty));
            WireCard(pnlKPIBestSeller, () => BtnSidebarReports_Click(this, EventArgs.Empty));
            WireCard(pnlKPIUsers, () => { if (_canManageUsers) BtnSidebarUsers_Click(this, EventArgs.Empty); });
            WireCard(pnlKPILowStock, () => BtnSidebarInventory_Click(this, EventArgs.Empty));
            this.FormClosed += (s, e) => DashboardClosed?.Invoke(this, EventArgs.Empty);

            // Panel links
            this.btnViewAllAlerts.Click += (s, e) => BtnSidebarInventory_Click(s, e);
            this.btnViewAllActivity.Click += (s, e) => OpenModuleAndReturn<frmAuditReport>();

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

        private void BtnSidebarSales_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmPOS>();

        private void BtnSidebarInventory_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmInventory>();

        private void BtnSidebarExpenses_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmExpenses>();

        private void BtnSidebarUsers_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmUsers>();

        private void BtnSidebarReports_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmReports>();

        private void BtnSidebarSettings_Click(object? sender, EventArgs e) => OpenModuleAndReturn<frmSettings>();

        private void OpenModuleAndReturn<TForm>() where TForm : Form
        {
            OpenModule<TForm>();
            UpdateSidebarSelection(btnSidebarDashboard);
            RefreshRequested?.Invoke(this, EventArgs.Empty);
        }

        private static void WireCard(Control card, Action open)
        {
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => open();
            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += (s, e) => open();
            }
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
            btnSidebarDashboard.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarDashboard.Font = new Font("Segoe UI", 10F);
            btnSidebarSales.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarSales.Font = new Font("Segoe UI", 10F);
            btnSidebarInventory.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarInventory.Font = new Font("Segoe UI", 10F);
            btnSidebarExpenses.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarExpenses.Font = new Font("Segoe UI", 10F);
            btnSidebarUsers.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarUsers.Font = new Font("Segoe UI", 10F);
            btnSidebarReports.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarReports.Font = new Font("Segoe UI", 10F);
            btnSidebarSettings.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarSettings.Font = new Font("Segoe UI", 10F);

            // Highlight selected
            selectedButton.BackColor = Color.FromArgb(15, 118, 110);
            selectedButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
