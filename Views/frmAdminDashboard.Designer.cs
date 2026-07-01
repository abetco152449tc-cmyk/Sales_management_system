using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryAndSalesManagementSystem
{
    partial class frmAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // Menu Bar
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileNewSale = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileImport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileImportProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileImportExpenses = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileImportUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExportPDF = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExportCSV = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFilePrint = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFilePrintDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFilePrintDaily = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFilePrintSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileRestore = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();

            this.menuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditRedo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuEditFind = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuEditRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditProduct = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditUser = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuEditPreferences = new System.Windows.Forms.ToolStripMenuItem();

            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewSales = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewInventory = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuViewCustomize = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewToggleAlerts = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewToggleActivity = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuViewZoomIn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewZoomOut = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewZoomReset = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuViewFullScreen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewRefresh = new System.Windows.Forms.ToolStripMenuItem();

            this.menuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsCalculator = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuToolsDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsDbArchive = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsDbRebuild = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsDbSize = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsDbValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuToolsETL = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsETLTrigger = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsETLHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsETLSchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuToolsSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolsOptions = new System.Windows.Forms.ToolStripMenuItem();

            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsQuick = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsQuickDaily = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsQuickShift = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsQuickCashFlow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuReportsSales = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsInventory = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsPL = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsExpenses = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuReportsValuation = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuReportsSchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsScheduleDaily = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsScheduleWeekly = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsScheduleMonthly = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportsSep4 = new System.Windows.Forms.ToolStripSeparator();
            this.menuReportsExportAll = new System.Windows.Forms.ToolStripMenuItem();

            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpGuide = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpShortcuts = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpSupport = new System.Windows.Forms.ToolStripMenuItem();

            // Top Navigation Panel
            this.pnlTopNav = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();

            // Sidebar Panel
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSidebarDashboard = new System.Windows.Forms.Button();
            this.btnSidebarSales = new System.Windows.Forms.Button();
            this.btnSidebarInventory = new System.Windows.Forms.Button();
            this.btnSidebarExpenses = new System.Windows.Forms.Button();
            this.btnSidebarUsers = new System.Windows.Forms.Button();
            this.btnSidebarReports = new System.Windows.Forms.Button();
            this.btnSidebarSettings = new System.Windows.Forms.Button();

            // Main Content Panel
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();

            // KPI Cards Row 1
            this.pnlKPIRow1 = new System.Windows.Forms.Panel();
            this.pnlKPISales = new System.Windows.Forms.Panel();
            this.lblKPISalesTitle = new System.Windows.Forms.Label();
            this.lblKPISalesValue = new System.Windows.Forms.Label();
            this.lblKPISalesTrend = new System.Windows.Forms.Label();
            this.lblKPISalesBadge = new System.Windows.Forms.Label();

            this.pnlKPIProfit = new System.Windows.Forms.Panel();
            this.lblKPIProfitTitle = new System.Windows.Forms.Label();
            this.lblKPIProfitValue = new System.Windows.Forms.Label();
            this.lblKPIProfitTrend = new System.Windows.Forms.Label();
            this.lblKPIProfitBadge = new System.Windows.Forms.Label();

            this.pnlKPITransactions = new System.Windows.Forms.Panel();
            this.lblKPITransactionsTitle = new System.Windows.Forms.Label();
            this.lblKPITransactionsValue = new System.Windows.Forms.Label();
            this.lblKPITransactionsSubtitle = new System.Windows.Forms.Label();
            this.lblKPITransactionsBadge = new System.Windows.Forms.Label();

            // KPI Cards Row 2
            this.pnlKPIRow2 = new System.Windows.Forms.Panel();
            this.pnlKPIBestSeller = new System.Windows.Forms.Panel();
            this.lblKPIBestSellerTitle = new System.Windows.Forms.Label();
            this.lblKPIBestSellerValue = new System.Windows.Forms.Label();
            this.lblKPIBestSellerSubtitle = new System.Windows.Forms.Label();
            this.lblKPIBestSellerBadge = new System.Windows.Forms.Label();

            this.pnlKPIUsers = new System.Windows.Forms.Panel();
            this.lblKPIUsersTitle = new System.Windows.Forms.Label();
            this.lblKPIUsersValue = new System.Windows.Forms.Label();
            this.lblKPIUsersSubtitle = new System.Windows.Forms.Label();
            this.lblKPIUsersBadge = new System.Windows.Forms.Label();

            this.pnlKPILowStock = new System.Windows.Forms.Panel();
            this.lblKPILowStockTitle = new System.Windows.Forms.Label();
            this.lblKPILowStockValue = new System.Windows.Forms.Label();
            this.lblKPILowStockSubtitle = new System.Windows.Forms.Label();
            this.lblKPILowStockBadge = new System.Windows.Forms.Label();

            // Two Column Section
            this.pnlTwoColumn = new System.Windows.Forms.Panel();

            // System Alerts Panel
            this.pnlAlertsCard = new System.Windows.Forms.Panel();
            this.pnlAlertsHeader = new System.Windows.Forms.Panel();
            this.lblAlertsTitle = new System.Windows.Forms.Label();
            this.lblAlertsRefresh = new System.Windows.Forms.Label();
            this.pnlAlertsContent = new System.Windows.Forms.Panel();
            this.lstAlerts = new System.Windows.Forms.ListView();
            this.btnViewAllAlerts = new System.Windows.Forms.Button();
            this.btnDismissAllAlerts = new System.Windows.Forms.Button();
            this.btnAlertSettings = new System.Windows.Forms.Button();
            this.btnAlertsPrev = new System.Windows.Forms.Button();
            this.btnAlertsNext = new System.Windows.Forms.Button();
            this.lblAlertsPage = new System.Windows.Forms.Label();

            // Recent Activity Panel
            this.pnlActivityCard = new System.Windows.Forms.Panel();
            this.pnlActivityHeader = new System.Windows.Forms.Panel();
            this.lblActivityTitle = new System.Windows.Forms.Label();
            this.lblActivityRefresh = new System.Windows.Forms.Label();
            this.pnlActivityContent = new System.Windows.Forms.Panel();
            this.lstActivity = new System.Windows.Forms.ListView();
            this.btnViewAllActivity = new System.Windows.Forms.Button();
            this.btnClearActivity = new System.Windows.Forms.Button();
            this.btnActivityFilter = new System.Windows.Forms.Button();
            this.btnActivityPrev = new System.Windows.Forms.Button();
            this.btnActivityNext = new System.Windows.Forms.Button();
            this.lblActivityPage = new System.Windows.Forms.Label();

            // Quick Actions
            this.pnlQuickActions = new System.Windows.Forms.Panel();
            this.lblQuickActionsTitle = new System.Windows.Forms.Label();
            this.pnlActionsGrid = new System.Windows.Forms.Panel();
            this.btnActionViewSales = new System.Windows.Forms.Button();
            this.btnActionAddProduct = new System.Windows.Forms.Button();
            this.btnActionViewInventory = new System.Windows.Forms.Button();
            this.btnActionGenerateReport = new System.Windows.Forms.Button();
            this.btnActionManageExpenses = new System.Windows.Forms.Button();
            this.btnActionManageUsers = new System.Windows.Forms.Button();

            // Status Bar
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabelLive = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabelRefresh = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabelDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTipMain = new System.Windows.Forms.ToolTip();

            this.menuStrip.SuspendLayout();
            this.pnlTopNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlKPIRow1.SuspendLayout();
            this.pnlKPISales.SuspendLayout();
            this.pnlKPIProfit.SuspendLayout();
            this.pnlKPITransactions.SuspendLayout();
            this.pnlKPIRow2.SuspendLayout();
            this.pnlKPIBestSeller.SuspendLayout();
            this.pnlKPIUsers.SuspendLayout();
            this.pnlKPILowStock.SuspendLayout();
            this.pnlTwoColumn.SuspendLayout();
            this.pnlAlertsCard.SuspendLayout();
            this.pnlAlertsHeader.SuspendLayout();
            this.pnlAlertsContent.SuspendLayout();
            this.pnlActivityCard.SuspendLayout();
            this.pnlActivityHeader.SuspendLayout();
            this.pnlActivityContent.SuspendLayout();
            this.pnlQuickActions.SuspendLayout();
            this.pnlActionsGrid.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFile,
                this.menuEdit,
                this.menuView,
                this.menuTools,
                this.menuReports,
                this.menuHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1400, 24);
            this.menuStrip.TabIndex = 0;

            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFileNewSale,
                this.menuFileImport,
                this.menuFileExport,
                this.menuFileSep1,
                this.menuFilePrint,
                this.menuFileSep2,
                this.menuFileBackup,
                this.menuFileRestore,
                this.menuFileSep3,
                this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "File";

            // menuFile items
            this.menuFileNewSale.Name = "menuFileNewSale";
            this.menuFileNewSale.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.menuFileNewSale.Size = new System.Drawing.Size(250, 22);
            this.menuFileNewSale.Text = "New Sale";

            this.menuFileImport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFileImportProducts,
                this.menuFileImportExpenses,
                this.menuFileImportUsers});
            this.menuFileImport.Name = "menuFileImport";
            this.menuFileImport.Size = new System.Drawing.Size(250, 22);
            this.menuFileImport.Text = "Import Data";

            this.menuFileImportProducts.Name = "menuFileImportProducts";
            this.menuFileImportProducts.Size = new System.Drawing.Size(220, 22);
            this.menuFileImportProducts.Text = "Import Products (CSV/Excel)";

            this.menuFileImportExpenses.Name = "menuFileImportExpenses";
            this.menuFileImportExpenses.Size = new System.Drawing.Size(220, 22);
            this.menuFileImportExpenses.Text = "Import Expenses";

            this.menuFileImportUsers.Name = "menuFileImportUsers";
            this.menuFileImportUsers.Size = new System.Drawing.Size(220, 22);
            this.menuFileImportUsers.Text = "Import Users";

            this.menuFileExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFileExportPDF,
                this.menuFileExportExcel,
                this.menuFileExportCSV});
            this.menuFileExport.Name = "menuFileExport";
            this.menuFileExport.Size = new System.Drawing.Size(250, 22);
            this.menuFileExport.Text = "Export Data";

            this.menuFileExportPDF.Name = "menuFileExportPDF";
            this.menuFileExportPDF.Size = new System.Drawing.Size(180, 22);
            this.menuFileExportPDF.Text = "Export to PDF";

            this.menuFileExportExcel.Name = "menuFileExportExcel";
            this.menuFileExportExcel.Size = new System.Drawing.Size(180, 22);
            this.menuFileExportExcel.Text = "Export to Excel";

            this.menuFileExportCSV.Name = "menuFileExportCSV";
            this.menuFileExportCSV.Size = new System.Drawing.Size(180, 22);
            this.menuFileExportCSV.Text = "Export to CSV";

            this.menuFileSep1.Name = "menuFileSep1";
            this.menuFileSep1.Size = new System.Drawing.Size(247, 6);

            this.menuFilePrint.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFilePrintDashboard,
                this.menuFilePrintDaily,
                this.menuFilePrintSetup});
            this.menuFilePrint.Name = "menuFilePrint";
            this.menuFilePrint.Size = new System.Drawing.Size(250, 22);
            this.menuFilePrint.Text = "Print";

            this.menuFilePrintDashboard.Name = "menuFilePrintDashboard";
            this.menuFilePrintDashboard.Size = new System.Drawing.Size(200, 22);
            this.menuFilePrintDashboard.Text = "Print Dashboard Summary";

            this.menuFilePrintDaily.Name = "menuFilePrintDaily";
            this.menuFilePrintDaily.Size = new System.Drawing.Size(200, 22);
            this.menuFilePrintDaily.Text = "Print Daily Report";

            this.menuFilePrintSetup.Name = "menuFilePrintSetup";
            this.menuFilePrintSetup.Size = new System.Drawing.Size(200, 22);
            this.menuFilePrintSetup.Text = "Print Setup";

            this.menuFileSep2.Name = "menuFileSep2";
            this.menuFileSep2.Size = new System.Drawing.Size(247, 6);

            this.menuFileBackup.Name = "menuFileBackup";
            this.menuFileBackup.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) | System.Windows.Forms.Keys.B)));
            this.menuFileBackup.Size = new System.Drawing.Size(250, 22);
            this.menuFileBackup.Text = "Backup Database";

            this.menuFileRestore.Name = "menuFileRestore";
            this.menuFileRestore.Size = new System.Drawing.Size(250, 22);
            this.menuFileRestore.Text = "Restore Database";

            this.menuFileSep3.Name = "menuFileSep3";
            this.menuFileSep3.Size = new System.Drawing.Size(247, 6);

            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.menuFileExit.Size = new System.Drawing.Size(250, 22);
            this.menuFileExit.Text = "Exit";

            // 
            // menuEdit
            // 
            this.menuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuEditUndo,
                this.menuEditRedo,
                this.menuEditSep1,
                this.menuEditFind,
                this.menuEditSep2,
                this.menuEditRemove,
                this.menuEditProduct,
                this.menuEditUser,
                this.menuEditSep3,
                this.menuEditPreferences});
            this.menuEdit.Name = "menuEdit";
            this.menuEdit.Size = new System.Drawing.Size(39, 20);
            this.menuEdit.Text = "Edit";

            this.menuEditUndo.Name = "menuEditUndo";
            this.menuEditUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.menuEditUndo.Size = new System.Drawing.Size(230, 22);
            this.menuEditUndo.Text = "Undo";

            this.menuEditRedo.Name = "menuEditRedo";
            this.menuEditRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.menuEditRedo.Size = new System.Drawing.Size(230, 22);
            this.menuEditRedo.Text = "Redo";

            this.menuEditSep1.Name = "menuEditSep1";
            this.menuEditSep1.Size = new System.Drawing.Size(227, 6);

            this.menuEditFind.Name = "menuEditFind";
            this.menuEditFind.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.menuEditFind.Size = new System.Drawing.Size(230, 22);
            this.menuEditFind.Text = "Find/Search";

            this.menuEditSep2.Name = "menuEditSep2";
            this.menuEditSep2.Size = new System.Drawing.Size(227, 6);

            this.menuEditRemove.Name = "menuEditRemove";
            this.menuEditRemove.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.menuEditRemove.Size = new System.Drawing.Size(230, 22);
            this.menuEditRemove.Text = "Remove Selected Item";

            this.menuEditProduct.Name = "menuEditProduct";
            this.menuEditProduct.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.menuEditProduct.Size = new System.Drawing.Size(230, 22);
            this.menuEditProduct.Text = "Edit Product";

            this.menuEditUser.Name = "menuEditUser";
            this.menuEditUser.Size = new System.Drawing.Size(230, 22);
            this.menuEditUser.Text = "Edit User";

            this.menuEditSep3.Name = "menuEditSep3";
            this.menuEditSep3.Size = new System.Drawing.Size(227, 6);

            this.menuEditPreferences.Name = "menuEditPreferences";
            this.menuEditPreferences.Size = new System.Drawing.Size(230, 22);
            this.menuEditPreferences.Text = "Preferences";

            // 
            // menuView
            // 
            this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuViewDashboard,
                this.menuViewSales,
                this.menuViewInventory,
                this.menuViewSep1,
                this.menuViewCustomize,
                this.menuViewToggleAlerts,
                this.menuViewToggleActivity,
                this.menuViewSep2,
                this.menuViewZoomIn,
                this.menuViewZoomOut,
                this.menuViewZoomReset,
                this.menuViewSep3,
                this.menuViewFullScreen,
                this.menuViewRefresh});
            this.menuView.Name = "menuView";
            this.menuView.Size = new System.Drawing.Size(44, 20);
            this.menuView.Text = "View";

            this.menuViewDashboard.Name = "menuViewDashboard";
            this.menuViewDashboard.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.menuViewDashboard.Size = new System.Drawing.Size(240, 22);
            this.menuViewDashboard.Text = "Dashboard View";

            this.menuViewSales.Name = "menuViewSales";
            this.menuViewSales.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.menuViewSales.Size = new System.Drawing.Size(240, 22);
            this.menuViewSales.Text = "Sales History";

            this.menuViewInventory.Name = "menuViewInventory";
            this.menuViewInventory.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D3)));
            this.menuViewInventory.Size = new System.Drawing.Size(240, 22);
            this.menuViewInventory.Text = "Inventory View";

            this.menuViewSep1.Name = "menuViewSep1";
            this.menuViewSep1.Size = new System.Drawing.Size(237, 6);

            this.menuViewCustomize.Name = "menuViewCustomize";
            this.menuViewCustomize.Size = new System.Drawing.Size(240, 22);
            this.menuViewCustomize.Text = "Customize Dashboard Layout";

            this.menuViewToggleAlerts.Name = "menuViewToggleAlerts";
            this.menuViewToggleAlerts.Size = new System.Drawing.Size(240, 22);
            this.menuViewToggleAlerts.Text = "Toggle Alert Panel";

            this.menuViewToggleActivity.Name = "menuViewToggleActivity";
            this.menuViewToggleActivity.Size = new System.Drawing.Size(240, 22);
            this.menuViewToggleActivity.Text = "Toggle Activity Panel";

            this.menuViewSep2.Name = "menuViewSep2";
            this.menuViewSep2.Size = new System.Drawing.Size(237, 6);

            this.menuViewZoomIn.Name = "menuViewZoomIn";
            this.menuViewZoomIn.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Add)));
            this.menuViewZoomIn.Size = new System.Drawing.Size(240, 22);
            this.menuViewZoomIn.Text = "Zoom In";

            this.menuViewZoomOut.Name = "menuViewZoomOut";
            this.menuViewZoomOut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Subtract)));
            this.menuViewZoomOut.Size = new System.Drawing.Size(240, 22);
            this.menuViewZoomOut.Text = "Zoom Out";

            this.menuViewZoomReset.Name = "menuViewZoomReset";
            this.menuViewZoomReset.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D0)));
            this.menuViewZoomReset.Size = new System.Drawing.Size(240, 22);
            this.menuViewZoomReset.Text = "Reset Zoom";

            this.menuViewSep3.Name = "menuViewSep3";
            this.menuViewSep3.Size = new System.Drawing.Size(237, 6);

            this.menuViewFullScreen.Name = "menuViewFullScreen";
            this.menuViewFullScreen.ShortcutKeys = System.Windows.Forms.Keys.F11;
            this.menuViewFullScreen.Size = new System.Drawing.Size(240, 22);
            this.menuViewFullScreen.Text = "Full Screen Mode";

            this.menuViewRefresh.Name = "menuViewRefresh";
            this.menuViewRefresh.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuViewRefresh.Size = new System.Drawing.Size(240, 22);
            this.menuViewRefresh.Text = "Refresh";

            // 
            // menuTools
            // 
            this.menuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuToolsCalculator,
                this.menuToolsSearch,
                this.menuToolsSep1,
                this.menuToolsDatabase,
                this.menuToolsSep2,
                this.menuToolsETL,
                this.menuToolsSep3,
                this.menuToolsSettings,
                this.menuToolsOptions});
            this.menuTools.Name = "menuTools";
            this.menuTools.Size = new System.Drawing.Size(46, 20);
            this.menuTools.Text = "Tools";

            this.menuToolsCalculator.Name = "menuToolsCalculator";
            this.menuToolsCalculator.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) | System.Windows.Forms.Keys.C)));
            this.menuToolsCalculator.Size = new System.Drawing.Size(250, 22);
            this.menuToolsCalculator.Text = "Calculator";

            this.menuToolsSearch.Name = "menuToolsSearch";
            this.menuToolsSearch.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.menuToolsSearch.Size = new System.Drawing.Size(250, 22);
            this.menuToolsSearch.Text = "Product Search";

            this.menuToolsSep1.Name = "menuToolsSep1";
            this.menuToolsSep1.Size = new System.Drawing.Size(247, 6);

            this.menuToolsDatabase.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuToolsDbArchive,
                this.menuToolsDbRebuild,
                this.menuToolsDbSize,
                this.menuToolsDbValidate});
            this.menuToolsDatabase.Name = "menuToolsDatabase";
            this.menuToolsDatabase.Size = new System.Drawing.Size(250, 22);
            this.menuToolsDatabase.Text = "Database Maintenance";

            this.menuToolsDbArchive.Name = "menuToolsDbArchive";
            this.menuToolsDbArchive.Size = new System.Drawing.Size(200, 22);
            this.menuToolsDbArchive.Text = "Archive Old Data";

            this.menuToolsDbRebuild.Name = "menuToolsDbRebuild";
            this.menuToolsDbRebuild.Size = new System.Drawing.Size(200, 22);
            this.menuToolsDbRebuild.Text = "Rebuild Indexes";

            this.menuToolsDbSize.Name = "menuToolsDbSize";
            this.menuToolsDbSize.Size = new System.Drawing.Size(200, 22);
            this.menuToolsDbSize.Text = "Check Database Size";

            this.menuToolsDbValidate.Name = "menuToolsDbValidate";
            this.menuToolsDbValidate.Size = new System.Drawing.Size(200, 22);
            this.menuToolsDbValidate.Text = "Validate Data Integrity";

            this.menuToolsSep2.Name = "menuToolsSep2";
            this.menuToolsSep2.Size = new System.Drawing.Size(247, 6);

            this.menuToolsETL.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuToolsETLTrigger,
                this.menuToolsETLHistory,
                this.menuToolsETLSchedule});
            this.menuToolsETL.Name = "menuToolsETL";
            this.menuToolsETL.Size = new System.Drawing.Size(250, 22);
            this.menuToolsETL.Text = "ETL Management";

            this.menuToolsETLTrigger.Name = "menuToolsETLTrigger";
            this.menuToolsETLTrigger.Size = new System.Drawing.Size(200, 22);
            this.menuToolsETLTrigger.Text = "Manual Trigger ETL Job";

            this.menuToolsETLHistory.Name = "menuToolsETLHistory";
            this.menuToolsETLHistory.Size = new System.Drawing.Size(200, 22);
            this.menuToolsETLHistory.Text = "View ETL History";

            this.menuToolsETLSchedule.Name = "menuToolsETLSchedule";
            this.menuToolsETLSchedule.Size = new System.Drawing.Size(200, 22);
            this.menuToolsETLSchedule.Text = "ETL Schedule Settings";

            this.menuToolsSep3.Name = "menuToolsSep3";
            this.menuToolsSep3.Size = new System.Drawing.Size(247, 6);

            this.menuToolsSettings.Name = "menuToolsSettings";
            this.menuToolsSettings.Size = new System.Drawing.Size(250, 22);
            this.menuToolsSettings.Text = "System Settings";

            this.menuToolsOptions.Name = "menuToolsOptions";
            this.menuToolsOptions.Size = new System.Drawing.Size(250, 22);
            this.menuToolsOptions.Text = "Options/Preferences";

            // 
            // menuReports
            // 
            this.menuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuReportsQuick,
                this.menuReportsSep1,
                this.menuReportsSales,
                this.menuReportsInventory,
                this.menuReportsPL,
                this.menuReportsExpenses,
                this.menuReportsSep2,
                this.menuReportsValuation,
                this.menuReportsSep3,
                this.menuReportsSchedule,
                this.menuReportsSep4,
                this.menuReportsExportAll});
            this.menuReports.Name = "menuReports";
            this.menuReports.Size = new System.Drawing.Size(59, 20);
            this.menuReports.Text = "Reports";

            this.menuReportsQuick.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuReportsQuickDaily,
                this.menuReportsQuickShift,
                this.menuReportsQuickCashFlow});
            this.menuReportsQuick.Name = "menuReportsQuick";
            this.menuReportsQuick.Size = new System.Drawing.Size(220, 22);
            this.menuReportsQuick.Text = "Quick Reports";

            this.menuReportsQuickDaily.Name = "menuReportsQuickDaily";
            this.menuReportsQuickDaily.Size = new System.Drawing.Size(190, 22);
            this.menuReportsQuickDaily.Text = "Daily Sales Summary";

            this.menuReportsQuickShift.Name = "menuReportsQuickShift";
            this.menuReportsQuickShift.Size = new System.Drawing.Size(190, 22);
            this.menuReportsQuickShift.Text = "Shift Report";

            this.menuReportsQuickCashFlow.Name = "menuReportsQuickCashFlow";
            this.menuReportsQuickCashFlow.Size = new System.Drawing.Size(190, 22);
            this.menuReportsQuickCashFlow.Text = "Cash Flow Statement";

            this.menuReportsSep1.Name = "menuReportsSep1";
            this.menuReportsSep1.Size = new System.Drawing.Size(217, 6);

            this.menuReportsSales.Name = "menuReportsSales";
            this.menuReportsSales.Size = new System.Drawing.Size(220, 22);
            this.menuReportsSales.Text = "Sales Reports";

            this.menuReportsInventory.Name = "menuReportsInventory";
            this.menuReportsInventory.Size = new System.Drawing.Size(220, 22);
            this.menuReportsInventory.Text = "Inventory Reports";

            this.menuReportsPL.Name = "menuReportsPL";
            this.menuReportsPL.Size = new System.Drawing.Size(220, 22);
            this.menuReportsPL.Text = "Profit && Loss";

            this.menuReportsExpenses.Name = "menuReportsExpenses";
            this.menuReportsExpenses.Size = new System.Drawing.Size(220, 22);
            this.menuReportsExpenses.Text = "Expense Reports";

            this.menuReportsSep2.Name = "menuReportsSep2";
            this.menuReportsSep2.Size = new System.Drawing.Size(217, 6);

            this.menuReportsValuation.Name = "menuReportsValuation";
            this.menuReportsValuation.Size = new System.Drawing.Size(220, 22);
            this.menuReportsValuation.Text = "Business Valuation Report";

            this.menuReportsSep3.Name = "menuReportsSep3";
            this.menuReportsSep3.Size = new System.Drawing.Size(217, 6);

            this.menuReportsSchedule.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuReportsScheduleDaily,
                this.menuReportsScheduleWeekly,
                this.menuReportsScheduleMonthly});
            this.menuReportsSchedule.Name = "menuReportsSchedule";
            this.menuReportsSchedule.Size = new System.Drawing.Size(220, 22);
            this.menuReportsSchedule.Text = "Schedule Reports";

            this.menuReportsScheduleDaily.Name = "menuReportsScheduleDaily";
            this.menuReportsScheduleDaily.Size = new System.Drawing.Size(180, 22);
            this.menuReportsScheduleDaily.Text = "Daily Auto-Export";

            this.menuReportsScheduleWeekly.Name = "menuReportsScheduleWeekly";
            this.menuReportsScheduleWeekly.Size = new System.Drawing.Size(180, 22);
            this.menuReportsScheduleWeekly.Text = "Weekly Summary";

            this.menuReportsScheduleMonthly.Name = "menuReportsScheduleMonthly";
            this.menuReportsScheduleMonthly.Size = new System.Drawing.Size(180, 22);
            this.menuReportsScheduleMonthly.Text = "Monthly Report";

            this.menuReportsSep4.Name = "menuReportsSep4";
            this.menuReportsSep4.Size = new System.Drawing.Size(217, 6);

            this.menuReportsExportAll.Name = "menuReportsExportAll";
            this.menuReportsExportAll.Size = new System.Drawing.Size(220, 22);
            this.menuReportsExportAll.Text = "Export All Reports";

            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuHelpGuide,
                this.menuHelpShortcuts,
                this.menuHelpSep1,
                this.menuHelpAbout,
                this.menuHelpSupport});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "Help";

            this.menuHelpGuide.Name = "menuHelpGuide";
            this.menuHelpGuide.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuHelpGuide.Size = new System.Drawing.Size(200, 22);
            this.menuHelpGuide.Text = "User Guide";

            this.menuHelpShortcuts.Name = "menuHelpShortcuts";
            this.menuHelpShortcuts.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K)));
            this.menuHelpShortcuts.Size = new System.Drawing.Size(200, 22);
            this.menuHelpShortcuts.Text = "Keyboard Shortcuts";

            this.menuHelpSep1.Name = "menuHelpSep1";
            this.menuHelpSep1.Size = new System.Drawing.Size(197, 6);

            this.menuHelpAbout.Name = "menuHelpAbout";
            this.menuHelpAbout.Size = new System.Drawing.Size(200, 22);
            this.menuHelpAbout.Text = "About System";

            this.menuHelpSupport.Name = "menuHelpSupport";
            this.menuHelpSupport.Size = new System.Drawing.Size(200, 22);
            this.menuHelpSupport.Text = "Contact Support";

            // 
            // pnlTopNav
            // 
            this.pnlTopNav.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.pnlTopNav.Controls.Add(this.btnLogout);
            this.pnlTopNav.Controls.Add(this.lblUserInfo);
            this.pnlTopNav.Controls.Add(this.lblSystemName);
            this.pnlTopNav.Controls.Add(this.picLogo);
            this.pnlTopNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopNav.Location = new System.Drawing.Point(0, 24);
            this.pnlTopNav.Name = "pnlTopNav";
            this.pnlTopNav.Size = new System.Drawing.Size(1400, 55);
            this.pnlTopNav.TabIndex = 1;

            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.White;
            this.picLogo.Location = new System.Drawing.Point(15, 8);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(38, 38);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;

            // 
            // lblSystemName
            // 
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(60, 16);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(340, 21);
            this.lblSystemName.TabIndex = 1;
            this.lblSystemName.Text = "Inventory and Sales Management System";

            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.White;
            this.lblUserInfo.Location = new System.Drawing.Point(1050, 18);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(250, 20);
            this.lblUserInfo.TabIndex = 2;
            this.lblUserInfo.Text = "Administrator: John Doe | Asante Pharmacy";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1310, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;

            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.pnlSidebar.Controls.Add(this.btnSidebarSettings);
            this.pnlSidebar.Controls.Add(this.btnSidebarReports);
            this.pnlSidebar.Controls.Add(this.btnSidebarUsers);
            this.pnlSidebar.Controls.Add(this.btnSidebarExpenses);
            this.pnlSidebar.Controls.Add(this.btnSidebarInventory);
            this.pnlSidebar.Controls.Add(this.btnSidebarSales);
            this.pnlSidebar.Controls.Add(this.btnSidebarDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 79);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 641);
            this.pnlSidebar.TabIndex = 2;

            // 
            // btnSidebarDashboard
            // 
            this.btnSidebarDashboard.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnSidebarDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarDashboard.FlatAppearance.BorderSize = 0;
            this.btnSidebarDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSidebarDashboard.ForeColor = System.Drawing.Color.White;
            this.btnSidebarDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnSidebarDashboard.Name = "btnSidebarDashboard";
            this.btnSidebarDashboard.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarDashboard.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarDashboard.TabIndex = 0;
            this.btnSidebarDashboard.Text = "Dashboard";
            this.btnSidebarDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarDashboard.UseVisualStyleBackColor = false;

            // 
            // btnSidebarSales
            // 
            this.btnSidebarSales.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarSales.FlatAppearance.BorderSize = 0;
            this.btnSidebarSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarSales.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarSales.ForeColor = System.Drawing.Color.White;
            this.btnSidebarSales.Location = new System.Drawing.Point(0, 50);
            this.btnSidebarSales.Name = "btnSidebarSales";
            this.btnSidebarSales.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarSales.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarSales.TabIndex = 1;
            this.btnSidebarSales.Text = "Sales";
            this.btnSidebarSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarSales.UseVisualStyleBackColor = false;

            // 
            // btnSidebarInventory
            // 
            this.btnSidebarInventory.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarInventory.FlatAppearance.BorderSize = 0;
            this.btnSidebarInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarInventory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarInventory.ForeColor = System.Drawing.Color.White;
            this.btnSidebarInventory.Location = new System.Drawing.Point(0, 100);
            this.btnSidebarInventory.Name = "btnSidebarInventory";
            this.btnSidebarInventory.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarInventory.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarInventory.TabIndex = 2;
            this.btnSidebarInventory.Text = "Inventory";
            this.btnSidebarInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarInventory.UseVisualStyleBackColor = false;

            // 
            // btnSidebarExpenses
            // 
            this.btnSidebarExpenses.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarExpenses.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarExpenses.FlatAppearance.BorderSize = 0;
            this.btnSidebarExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarExpenses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarExpenses.ForeColor = System.Drawing.Color.White;
            this.btnSidebarExpenses.Location = new System.Drawing.Point(0, 150);
            this.btnSidebarExpenses.Name = "btnSidebarExpenses";
            this.btnSidebarExpenses.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarExpenses.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarExpenses.TabIndex = 3;
            this.btnSidebarExpenses.Text = "Expenses";
            this.btnSidebarExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarExpenses.UseVisualStyleBackColor = false;

            // 
            // btnSidebarUsers
            // 
            this.btnSidebarUsers.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarUsers.FlatAppearance.BorderSize = 0;
            this.btnSidebarUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarUsers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarUsers.ForeColor = System.Drawing.Color.White;
            this.btnSidebarUsers.Location = new System.Drawing.Point(0, 200);
            this.btnSidebarUsers.Name = "btnSidebarUsers";
            this.btnSidebarUsers.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarUsers.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarUsers.TabIndex = 4;
            this.btnSidebarUsers.Text = "Users";
            this.btnSidebarUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarUsers.UseVisualStyleBackColor = false;

            // 
            // btnSidebarReports
            // 
            this.btnSidebarReports.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarReports.FlatAppearance.BorderSize = 0;
            this.btnSidebarReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarReports.ForeColor = System.Drawing.Color.White;
            this.btnSidebarReports.Location = new System.Drawing.Point(0, 250);
            this.btnSidebarReports.Name = "btnSidebarReports";
            this.btnSidebarReports.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarReports.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarReports.TabIndex = 5;
            this.btnSidebarReports.Text = "Reports";
            this.btnSidebarReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarReports.UseVisualStyleBackColor = false;

            // 
            // btnSidebarSettings
            // 
            this.btnSidebarSettings.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.btnSidebarSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSidebarSettings.FlatAppearance.BorderSize = 0;
            this.btnSidebarSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSidebarSettings.ForeColor = System.Drawing.Color.White;
            this.btnSidebarSettings.Location = new System.Drawing.Point(0, 300);
            this.btnSidebarSettings.Name = "btnSidebarSettings";
            this.btnSidebarSettings.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnSidebarSettings.Size = new System.Drawing.Size(220, 50);
            this.btnSidebarSettings.TabIndex = 6;
            this.btnSidebarSettings.Text = "Settings";
            this.btnSidebarSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarSettings.UseVisualStyleBackColor = false;

            // 
            // pnlMainContent
            // 
            this.pnlMainContent.AutoScroll = true;
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlMainContent.Controls.Add(this.pnlQuickActions);
            this.pnlMainContent.Controls.Add(this.pnlTwoColumn);
            this.pnlMainContent.Controls.Add(this.pnlKPIRow2);
            this.pnlMainContent.Controls.Add(this.pnlKPIRow1);
            this.pnlMainContent.Controls.Add(this.lblPageTitle);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(220, 79);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Padding = new System.Windows.Forms.Padding(32);
            this.pnlMainContent.Size = new System.Drawing.Size(1180, 619);
            this.pnlMainContent.TabIndex = 3;

            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblPageTitle.Location = new System.Drawing.Point(32, 32);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(1116, 50);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";

            // TO BE CONTINUED IN NEXT PART DUE TO LENGTH...
            // This is getting very long. Should I continue with the rest of the controls?

            // 
            // pnlKPIRow1
            // 
            this.pnlKPIRow1.Controls.Add(this.pnlKPITransactions);
            this.pnlKPIRow1.Controls.Add(this.pnlKPIProfit);
            this.pnlKPIRow1.Controls.Add(this.pnlKPISales);
            this.pnlKPIRow1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKPIRow1.Location = new System.Drawing.Point(32, 82);
            this.pnlKPIRow1.Name = "pnlKPIRow1";
            this.pnlKPIRow1.Size = new System.Drawing.Size(1116, 160);
            this.pnlKPIRow1.TabIndex = 1;

            // 
            // pnlKPISales
            // 
            this.pnlKPISales.BackColor = System.Drawing.Color.White;
            this.pnlKPISales.Controls.Add(this.lblKPISalesBadge);
            this.pnlKPISales.Controls.Add(this.lblKPISalesTrend);
            this.pnlKPISales.Controls.Add(this.lblKPISalesValue);
            this.pnlKPISales.Controls.Add(this.lblKPISalesTitle);
            this.pnlKPISales.Location = new System.Drawing.Point(10, 10);
            this.pnlKPISales.Name = "pnlKPISales";
            this.pnlKPISales.Size = new System.Drawing.Size(358, 140);
            this.pnlKPISales.TabIndex = 0;
            this.pnlKPISales.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPISalesBadge
            // 
            this.lblKPISalesBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPISalesBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPISalesBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPISalesBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPISalesBadge.Name = "lblKPISalesBadge";
            this.lblKPISalesBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPISalesBadge.TabIndex = 3;
            this.lblKPISalesBadge.Text = "LIVE";
            this.lblKPISalesBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPISalesTitle
            // 
            this.lblKPISalesTitle.AutoSize = true;
            this.lblKPISalesTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPISalesTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPISalesTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPISalesTitle.Name = "lblKPISalesTitle";
            this.lblKPISalesTitle.Size = new System.Drawing.Size(110, 15);
            this.lblKPISalesTitle.TabIndex = 0;
            this.lblKPISalesTitle.Text = "TODAY'S SALES";

            // 
            // lblKPISalesValue
            // 
            this.lblKPISalesValue.AutoSize = true;
            this.lblKPISalesValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKPISalesValue.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblKPISalesValue.Location = new System.Drawing.Point(10, 45);
            this.lblKPISalesValue.Name = "lblKPISalesValue";
            this.lblKPISalesValue.Size = new System.Drawing.Size(151, 51);
            this.lblKPISalesValue.TabIndex = 1;
            this.lblKPISalesValue.Text = "₵2,450";

            // 
            // lblKPISalesTrend
            // 
            this.lblKPISalesTrend.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPISalesTrend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPISalesTrend.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPISalesTrend.Location = new System.Drawing.Point(15, 105);
            this.lblKPISalesTrend.Name = "lblKPISalesTrend";
            this.lblKPISalesTrend.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblKPISalesTrend.Size = new System.Drawing.Size(160, 25);
            this.lblKPISalesTrend.TabIndex = 2;
            this.lblKPISalesTrend.Text = "↗ +15% vs Yesterday";

            // 
            // pnlKPIProfit
            // 
            this.pnlKPIProfit.BackColor = System.Drawing.Color.White;
            this.pnlKPIProfit.Controls.Add(this.lblKPIProfitBadge);
            this.pnlKPIProfit.Controls.Add(this.lblKPIProfitTrend);
            this.pnlKPIProfit.Controls.Add(this.lblKPIProfitValue);
            this.pnlKPIProfit.Controls.Add(this.lblKPIProfitTitle);
            this.pnlKPIProfit.Location = new System.Drawing.Point(379, 10);
            this.pnlKPIProfit.Name = "pnlKPIProfit";
            this.pnlKPIProfit.Size = new System.Drawing.Size(358, 140);
            this.pnlKPIProfit.TabIndex = 1;
            this.pnlKPIProfit.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPIProfitBadge
            // 
            this.lblKPIProfitBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPIProfitBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPIProfitBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPIProfitBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPIProfitBadge.Name = "lblKPIProfitBadge";
            this.lblKPIProfitBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPIProfitBadge.TabIndex = 3;
            this.lblKPIProfitBadge.Text = "LIVE";
            this.lblKPIProfitBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPIProfitTitle
            // 
            this.lblKPIProfitTitle.AutoSize = true;
            this.lblKPIProfitTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPIProfitTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPIProfitTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPIProfitTitle.Name = "lblKPIProfitTitle";
            this.lblKPIProfitTitle.Size = new System.Drawing.Size(80, 15);
            this.lblKPIProfitTitle.TabIndex = 0;
            this.lblKPIProfitTitle.Text = "NET PROFIT";

            // 
            // lblKPIProfitValue
            // 
            this.lblKPIProfitValue.AutoSize = true;
            this.lblKPIProfitValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKPIProfitValue.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblKPIProfitValue.Location = new System.Drawing.Point(10, 45);
            this.lblKPIProfitValue.Name = "lblKPIProfitValue";
            this.lblKPIProfitValue.Size = new System.Drawing.Size(182, 51);
            this.lblKPIProfitValue.TabIndex = 1;
            this.lblKPIProfitValue.Text = "₵15,680";

            // 
            // lblKPIProfitTrend
            // 
            this.lblKPIProfitTrend.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPIProfitTrend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPIProfitTrend.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPIProfitTrend.Location = new System.Drawing.Point(15, 105);
            this.lblKPIProfitTrend.Name = "lblKPIProfitTrend";
            this.lblKPIProfitTrend.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblKPIProfitTrend.Size = new System.Drawing.Size(180, 25);
            this.lblKPIProfitTrend.TabIndex = 2;
            this.lblKPIProfitTrend.Text = "↗ +8.2% vs Last Month";

            // 
            // pnlKPITransactions
            // 
            this.pnlKPITransactions.BackColor = System.Drawing.Color.White;
            this.pnlKPITransactions.Controls.Add(this.lblKPITransactionsBadge);
            this.pnlKPITransactions.Controls.Add(this.lblKPITransactionsSubtitle);
            this.pnlKPITransactions.Controls.Add(this.lblKPITransactionsValue);
            this.pnlKPITransactions.Controls.Add(this.lblKPITransactionsTitle);
            this.pnlKPITransactions.Location = new System.Drawing.Point(748, 10);
            this.pnlKPITransactions.Name = "pnlKPITransactions";
            this.pnlKPITransactions.Size = new System.Drawing.Size(358, 140);
            this.pnlKPITransactions.TabIndex = 2;
            this.pnlKPITransactions.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPITransactionsBadge
            // 
            this.lblKPITransactionsBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPITransactionsBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPITransactionsBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPITransactionsBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPITransactionsBadge.Name = "lblKPITransactionsBadge";
            this.lblKPITransactionsBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPITransactionsBadge.TabIndex = 3;
            this.lblKPITransactionsBadge.Text = "LIVE";
            this.lblKPITransactionsBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPITransactionsTitle
            // 
            this.lblKPITransactionsTitle.AutoSize = true;
            this.lblKPITransactionsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPITransactionsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPITransactionsTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPITransactionsTitle.Name = "lblKPITransactionsTitle";
            this.lblKPITransactionsTitle.Size = new System.Drawing.Size(155, 15);
            this.lblKPITransactionsTitle.TabIndex = 0;
            this.lblKPITransactionsTitle.Text = "TRANSACTIONS TODAY";

            // 
            // lblKPITransactionsValue
            // 
            this.lblKPITransactionsValue.AutoSize = true;
            this.lblKPITransactionsValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKPITransactionsValue.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblKPITransactionsValue.Location = new System.Drawing.Point(10, 45);
            this.lblKPITransactionsValue.Name = "lblKPITransactionsValue";
            this.lblKPITransactionsValue.Size = new System.Drawing.Size(67, 51);
            this.lblKPITransactionsValue.TabIndex = 1;
            this.lblKPITransactionsValue.Text = "47";

            // 
            // lblKPITransactionsSubtitle
            // 
            this.lblKPITransactionsSubtitle.AutoSize = true;
            this.lblKPITransactionsSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKPITransactionsSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPITransactionsSubtitle.Location = new System.Drawing.Point(15, 105);
            this.lblKPITransactionsSubtitle.Name = "lblKPITransactionsSubtitle";
            this.lblKPITransactionsSubtitle.Size = new System.Drawing.Size(136, 15);
            this.lblKPITransactionsSubtitle.TabIndex = 2;
            this.lblKPITransactionsSubtitle.Text = "2 pending completion";

            // 
            // pnlKPIRow2
            // 
            this.pnlKPIRow2.Controls.Add(this.pnlKPILowStock);
            this.pnlKPIRow2.Controls.Add(this.pnlKPIUsers);
            this.pnlKPIRow2.Controls.Add(this.pnlKPIBestSeller);
            this.pnlKPIRow2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKPIRow2.Location = new System.Drawing.Point(32, 242);
            this.pnlKPIRow2.Name = "pnlKPIRow2";
            this.pnlKPIRow2.Size = new System.Drawing.Size(1116, 160);
            this.pnlKPIRow2.TabIndex = 2;

            // 
            // pnlKPIBestSeller
            // 
            this.pnlKPIBestSeller.BackColor = System.Drawing.Color.White;
            this.pnlKPIBestSeller.Controls.Add(this.lblKPIBestSellerBadge);
            this.pnlKPIBestSeller.Controls.Add(this.lblKPIBestSellerSubtitle);
            this.pnlKPIBestSeller.Controls.Add(this.lblKPIBestSellerValue);
            this.pnlKPIBestSeller.Controls.Add(this.lblKPIBestSellerTitle);
            this.pnlKPIBestSeller.Location = new System.Drawing.Point(10, 10);
            this.pnlKPIBestSeller.Name = "pnlKPIBestSeller";
            this.pnlKPIBestSeller.Size = new System.Drawing.Size(358, 140);
            this.pnlKPIBestSeller.TabIndex = 0;
            this.pnlKPIBestSeller.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPIBestSellerBadge
            // 
            this.lblKPIBestSellerBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPIBestSellerBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPIBestSellerBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPIBestSellerBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPIBestSellerBadge.Name = "lblKPIBestSellerBadge";
            this.lblKPIBestSellerBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPIBestSellerBadge.TabIndex = 3;
            this.lblKPIBestSellerBadge.Text = "LIVE";
            this.lblKPIBestSellerBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPIBestSellerTitle
            // 
            this.lblKPIBestSellerTitle.AutoSize = true;
            this.lblKPIBestSellerTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPIBestSellerTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPIBestSellerTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPIBestSellerTitle.Name = "lblKPIBestSellerTitle";
            this.lblKPIBestSellerTitle.Size = new System.Drawing.Size(85, 15);
            this.lblKPIBestSellerTitle.TabIndex = 0;
            this.lblKPIBestSellerTitle.Text = "BEST SELLER";

            // 
            // lblKPIBestSellerValue
            // 
            this.lblKPIBestSellerValue.AutoSize = true;
            this.lblKPIBestSellerValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKPIBestSellerValue.ForeColor = System.Drawing.Color.FromArgb(124, 77, 255);
            this.lblKPIBestSellerValue.Location = new System.Drawing.Point(10, 50);
            this.lblKPIBestSellerValue.Name = "lblKPIBestSellerValue";
            this.lblKPIBestSellerValue.Size = new System.Drawing.Size(184, 37);
            this.lblKPIBestSellerValue.TabIndex = 1;
            this.lblKPIBestSellerValue.Text = "Paracetamol";

            // 
            // lblKPIBestSellerSubtitle
            // 
            this.lblKPIBestSellerSubtitle.AutoSize = true;
            this.lblKPIBestSellerSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKPIBestSellerSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPIBestSellerSubtitle.Location = new System.Drawing.Point(15, 105);
            this.lblKPIBestSellerSubtitle.Name = "lblKPIBestSellerSubtitle";
            this.lblKPIBestSellerSubtitle.Size = new System.Drawing.Size(109, 15);
            this.lblKPIBestSellerSubtitle.TabIndex = 2;
            this.lblKPIBestSellerSubtitle.Text = "25 units sold today";

            // 
            // pnlKPIUsers
            // 
            this.pnlKPIUsers.BackColor = System.Drawing.Color.White;
            this.pnlKPIUsers.Controls.Add(this.lblKPIUsersBadge);
            this.pnlKPIUsers.Controls.Add(this.lblKPIUsersSubtitle);
            this.pnlKPIUsers.Controls.Add(this.lblKPIUsersValue);
            this.pnlKPIUsers.Controls.Add(this.lblKPIUsersTitle);
            this.pnlKPIUsers.Location = new System.Drawing.Point(379, 10);
            this.pnlKPIUsers.Name = "pnlKPIUsers";
            this.pnlKPIUsers.Size = new System.Drawing.Size(358, 140);
            this.pnlKPIUsers.TabIndex = 1;
            this.pnlKPIUsers.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPIUsersBadge
            // 
            this.lblKPIUsersBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPIUsersBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPIUsersBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPIUsersBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPIUsersBadge.Name = "lblKPIUsersBadge";
            this.lblKPIUsersBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPIUsersBadge.TabIndex = 3;
            this.lblKPIUsersBadge.Text = "LIVE";
            this.lblKPIUsersBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPIUsersTitle
            // 
            this.lblKPIUsersTitle.AutoSize = true;
            this.lblKPIUsersTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPIUsersTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPIUsersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPIUsersTitle.Name = "lblKPIUsersTitle";
            this.lblKPIUsersTitle.Size = new System.Drawing.Size(95, 15);
            this.lblKPIUsersTitle.TabIndex = 0;
            this.lblKPIUsersTitle.Text = "ACTIVE USERS";

            // 
            // lblKPIUsersValue
            // 
            this.lblKPIUsersValue.AutoSize = true;
            this.lblKPIUsersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKPIUsersValue.ForeColor = System.Drawing.Color.FromArgb(124, 77, 255);
            this.lblKPIUsersValue.Location = new System.Drawing.Point(10, 45);
            this.lblKPIUsersValue.Name = "lblKPIUsersValue";
            this.lblKPIUsersValue.Size = new System.Drawing.Size(123, 51);
            this.lblKPIUsersValue.TabIndex = 1;
            this.lblKPIUsersValue.Text = "3 / 10";

            // 
            // lblKPIUsersSubtitle
            // 
            this.lblKPIUsersSubtitle.AutoSize = true;
            this.lblKPIUsersSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKPIUsersSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPIUsersSubtitle.Location = new System.Drawing.Point(15, 105);
            this.lblKPIUsersSubtitle.Name = "lblKPIUsersSubtitle";
            this.lblKPIUsersSubtitle.Size = new System.Drawing.Size(122, 15);
            this.lblKPIUsersSubtitle.TabIndex = 2;
            this.lblKPIUsersSubtitle.Text = "Currently logged in";

            // 
            // pnlKPILowStock
            // 
            this.pnlKPILowStock.BackColor = System.Drawing.Color.FromArgb(255, 245, 245);
            this.pnlKPILowStock.Controls.Add(this.lblKPILowStockBadge);
            this.pnlKPILowStock.Controls.Add(this.lblKPILowStockSubtitle);
            this.pnlKPILowStock.Controls.Add(this.lblKPILowStockValue);
            this.pnlKPILowStock.Controls.Add(this.lblKPILowStockTitle);
            this.pnlKPILowStock.Location = new System.Drawing.Point(748, 10);
            this.pnlKPILowStock.Name = "pnlKPILowStock";
            this.pnlKPILowStock.Size = new System.Drawing.Size(358, 140);
            this.pnlKPILowStock.TabIndex = 2;
            this.pnlKPILowStock.Cursor = System.Windows.Forms.Cursors.Hand;

            // 
            // lblKPILowStockBadge
            // 
            this.lblKPILowStockBadge.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblKPILowStockBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKPILowStockBadge.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblKPILowStockBadge.Location = new System.Drawing.Point(290, 12);
            this.lblKPILowStockBadge.Name = "lblKPILowStockBadge";
            this.lblKPILowStockBadge.Size = new System.Drawing.Size(50, 20);
            this.lblKPILowStockBadge.TabIndex = 3;
            this.lblKPILowStockBadge.Text = "LIVE";
            this.lblKPILowStockBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKPILowStockTitle
            // 
            this.lblKPILowStockTitle.AutoSize = true;
            this.lblKPILowStockTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPILowStockTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPILowStockTitle.Location = new System.Drawing.Point(15, 15);
            this.lblKPILowStockTitle.Name = "lblKPILowStockTitle";
            this.lblKPILowStockTitle.Size = new System.Drawing.Size(125, 15);
            this.lblKPILowStockTitle.TabIndex = 0;
            this.lblKPILowStockTitle.Text = "LOW STOCK ITEMS";

            // 
            // lblKPILowStockValue
            // 
            this.lblKPILowStockValue.AutoSize = true;
            this.lblKPILowStockValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKPILowStockValue.ForeColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.lblKPILowStockValue.Location = new System.Drawing.Point(10, 45);
            this.lblKPILowStockValue.Name = "lblKPILowStockValue";
            this.lblKPILowStockValue.Size = new System.Drawing.Size(45, 51);
            this.lblKPILowStockValue.TabIndex = 1;
            this.lblKPILowStockValue.Text = "8";

            // 
            // lblKPILowStockSubtitle
            // 
            this.lblKPILowStockSubtitle.AutoSize = true;
            this.lblKPILowStockSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKPILowStockSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblKPILowStockSubtitle.Location = new System.Drawing.Point(15, 105);
            this.lblKPILowStockSubtitle.Name = "lblKPILowStockSubtitle";
            this.lblKPILowStockSubtitle.Size = new System.Drawing.Size(174, 15);
            this.lblKPILowStockSubtitle.TabIndex = 2;
            this.lblKPILowStockSubtitle.Text = "Require immediate attention";

            // 
            // pnlTwoColumn
            // 
            this.pnlTwoColumn.Controls.Add(this.pnlActivityCard);
            this.pnlTwoColumn.Controls.Add(this.pnlAlertsCard);
            this.pnlTwoColumn.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTwoColumn.Location = new System.Drawing.Point(32, 402);
            this.pnlTwoColumn.Name = "pnlTwoColumn";
            this.pnlTwoColumn.Size = new System.Drawing.Size(1116, 280);
            this.pnlTwoColumn.TabIndex = 3;

            // 
            // pnlAlertsCard
            // 
            this.pnlAlertsCard.BackColor = System.Drawing.Color.White;
            this.pnlAlertsCard.Controls.Add(this.pnlAlertsContent);
            this.pnlAlertsCard.Controls.Add(this.pnlAlertsHeader);
            this.pnlAlertsCard.Location = new System.Drawing.Point(10, 10);
            this.pnlAlertsCard.Name = "pnlAlertsCard";
            this.pnlAlertsCard.Size = new System.Drawing.Size(543, 260);
            this.pnlAlertsCard.TabIndex = 0;

            // 
            // pnlAlertsHeader
            // 
            this.pnlAlertsHeader.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            // Restore original order: Title, Refresh label, ViewAll, Dismiss, Settings
            this.pnlAlertsHeader.Controls.Add(this.lblAlertsTitle);
            this.pnlAlertsHeader.Controls.Add(this.lblAlertsRefresh);
            this.pnlAlertsHeader.Controls.Add(this.btnViewAllAlerts);
            this.pnlAlertsHeader.Controls.Add(this.btnDismissAllAlerts);
            this.pnlAlertsHeader.Controls.Add(this.btnAlertSettings);
            this.pnlAlertsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAlertsHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlAlertsHeader.Name = "pnlAlertsHeader";
            this.pnlAlertsHeader.Size = new System.Drawing.Size(543, 40);
            this.pnlAlertsHeader.TabIndex = 0;

            // 
            // lblAlertsTitle
            // 
            this.lblAlertsTitle.AutoSize = true;
            this.lblAlertsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAlertsTitle.Location = new System.Drawing.Point(15, 10);
            this.lblAlertsTitle.Name = "lblAlertsTitle";
            this.lblAlertsTitle.Size = new System.Drawing.Size(106, 20);
            this.lblAlertsTitle.TabIndex = 0;
            this.lblAlertsTitle.Text = "System Alerts";

            // 
            // lblAlertsRefresh
            // 
            this.lblAlertsRefresh.AutoSize = true;
            this.lblAlertsRefresh.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAlertsRefresh.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblAlertsRefresh.Location = new System.Drawing.Point(130, 13);
            this.lblAlertsRefresh.Name = "lblAlertsRefresh";
            this.lblAlertsRefresh.Size = new System.Drawing.Size(130, 13);
            this.lblAlertsRefresh.TabIndex = 1;
            this.lblAlertsRefresh.Text = "🔄 Refreshes every 30s";

            // 
            // btnViewAllAlerts
            // 
            this.btnViewAllAlerts.BackColor = System.Drawing.Color.White;
            this.btnViewAllAlerts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAllAlerts.FlatAppearance.BorderSize = 0;
            this.btnViewAllAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAllAlerts.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnViewAllAlerts.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnViewAllAlerts.Location = new System.Drawing.Point(290, 8);
            this.btnViewAllAlerts.Name = "btnViewAllAlerts";
            this.btnViewAllAlerts.Size = new System.Drawing.Size(75, 24);
            this.btnViewAllAlerts.TabIndex = 2;
            this.btnViewAllAlerts.Text = "🔔 View All";
            this.btnViewAllAlerts.UseVisualStyleBackColor = false;

            // 
            // btnDismissAllAlerts
            // 
            this.btnDismissAllAlerts.BackColor = System.Drawing.Color.White;
            this.btnDismissAllAlerts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDismissAllAlerts.FlatAppearance.BorderSize = 0;
            this.btnDismissAllAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDismissAllAlerts.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnDismissAllAlerts.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnDismissAllAlerts.Location = new System.Drawing.Point(370, 8);
            this.btnDismissAllAlerts.Name = "btnDismissAllAlerts";
            this.btnDismissAllAlerts.Size = new System.Drawing.Size(75, 24);
            this.btnDismissAllAlerts.TabIndex = 3;
            this.btnDismissAllAlerts.Text = "🚫 Dismiss All";
            this.btnDismissAllAlerts.UseVisualStyleBackColor = false;

            // 
            // btnAlertSettings
            // 
            this.btnAlertSettings.BackColor = System.Drawing.Color.White;
            this.btnAlertSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlertSettings.FlatAppearance.BorderSize = 0;
            this.btnAlertSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlertSettings.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnAlertSettings.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAlertSettings.Location = new System.Drawing.Point(450, 8);
            this.btnAlertSettings.Name = "btnAlertSettings";
            this.btnAlertSettings.Size = new System.Drawing.Size(75, 24);
            this.btnAlertSettings.TabIndex = 4;
            this.btnAlertSettings.Text = "⚙️ Settings";
            this.btnAlertSettings.UseVisualStyleBackColor = false;

            // 
            // pnlAlertsContent
            // 
            this.pnlAlertsContent.Controls.Add(this.lstAlerts);
            this.pnlAlertsContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAlertsContent.Location = new System.Drawing.Point(0, 40);
            this.pnlAlertsContent.Name = "pnlAlertsContent";
            this.pnlAlertsContent.Padding = new System.Windows.Forms.Padding(15);
            this.pnlAlertsContent.Size = new System.Drawing.Size(543, 220);
            this.pnlAlertsContent.TabIndex = 1;

            // 
            // lstAlerts
            // 
            this.lstAlerts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAlerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAlerts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstAlerts.FullRowSelect = true;
            this.lstAlerts.Location = new System.Drawing.Point(15, 15);
            this.lstAlerts.Name = "lstAlerts";
            this.lstAlerts.Size = new System.Drawing.Size(513, 190);
            this.lstAlerts.TabIndex = 0;
            this.lstAlerts.UseCompatibleStateImageBehavior = false;
            this.lstAlerts.View = System.Windows.Forms.View.Details;

            // 
            // pnlActivityCard
            // 
            this.pnlActivityCard.BackColor = System.Drawing.Color.White;
            this.pnlActivityCard.Controls.Add(this.pnlActivityContent);
            this.pnlActivityCard.Controls.Add(this.pnlActivityHeader);
            this.pnlActivityCard.Location = new System.Drawing.Point(563, 10);
            this.pnlActivityCard.Name = "pnlActivityCard";
            this.pnlActivityCard.Size = new System.Drawing.Size(543, 260);
            this.pnlActivityCard.TabIndex = 1;

            // 
            // pnlActivityHeader
            // 
            this.pnlActivityHeader.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.pnlActivityHeader.Controls.Add(this.btnActivityFilter);
            this.pnlActivityHeader.Controls.Add(this.btnClearActivity);
            this.pnlActivityHeader.Controls.Add(this.btnViewAllActivity);
            this.pnlActivityHeader.Controls.Add(this.lblActivityRefresh);
            this.pnlActivityHeader.Controls.Add(this.lblActivityTitle);
            this.pnlActivityHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlActivityHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlActivityHeader.Name = "pnlActivityHeader";
            this.pnlActivityHeader.Size = new System.Drawing.Size(543, 40);
            this.pnlActivityHeader.TabIndex = 0;

            // 
            // lblActivityTitle
            // 
            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblActivityTitle.Location = new System.Drawing.Point(15, 10);
            this.lblActivityTitle.Name = "lblActivityTitle";
            this.lblActivityTitle.Size = new System.Drawing.Size(119, 20);
            this.lblActivityTitle.TabIndex = 0;
            this.lblActivityTitle.Text = "Recent Activity";

            // 
            // lblActivityRefresh
            // 
            this.lblActivityRefresh.AutoSize = true;
            this.lblActivityRefresh.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblActivityRefresh.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblActivityRefresh.Location = new System.Drawing.Point(145, 13);
            this.lblActivityRefresh.Name = "lblActivityRefresh";
            this.lblActivityRefresh.Size = new System.Drawing.Size(130, 13);
            this.lblActivityRefresh.TabIndex = 1;
            this.lblActivityRefresh.Text = "🔄 Refreshes every 60s";

            // 
            // btnViewAllActivity
            // 
            this.btnViewAllActivity.BackColor = System.Drawing.Color.White;
            this.btnViewAllActivity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAllActivity.FlatAppearance.BorderSize = 0;
            this.btnViewAllActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAllActivity.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnViewAllActivity.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnViewAllActivity.Location = new System.Drawing.Point(300, 8);
            this.btnViewAllActivity.Name = "btnViewAllActivity";
            this.btnViewAllActivity.Size = new System.Drawing.Size(75, 24);
            this.btnViewAllActivity.TabIndex = 2;
            this.btnViewAllActivity.Text = "📋 View All";
            this.btnViewAllActivity.UseVisualStyleBackColor = false;

            // 
            // btnClearActivity
            // 
            this.btnClearActivity.BackColor = System.Drawing.Color.White;
            this.btnClearActivity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearActivity.FlatAppearance.BorderSize = 0;
            this.btnClearActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearActivity.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnClearActivity.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnClearActivity.Location = new System.Drawing.Point(380, 8);
            this.btnClearActivity.Name = "btnClearActivity";
            this.btnClearActivity.Size = new System.Drawing.Size(75, 24);
            this.btnClearActivity.TabIndex = 3;
            this.btnClearActivity.Text = "🗑️ Clear";
            this.btnClearActivity.UseVisualStyleBackColor = false;

            // 
            // btnActivityFilter
            // 
            this.btnActivityFilter.BackColor = System.Drawing.Color.White;
            this.btnActivityFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivityFilter.FlatAppearance.BorderSize = 0;
            this.btnActivityFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivityFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnActivityFilter.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnActivityFilter.Location = new System.Drawing.Point(460, 8);
            this.btnActivityFilter.Name = "btnActivityFilter";
            this.btnActivityFilter.Size = new System.Drawing.Size(70, 24);
            this.btnActivityFilter.TabIndex = 4;
            this.btnActivityFilter.Text = "🔍 Filter";
            this.btnActivityFilter.UseVisualStyleBackColor = false;

            // 
            // pnlActivityContent
            // 
            this.pnlActivityContent.Controls.Add(this.lstActivity);
            this.pnlActivityContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActivityContent.Location = new System.Drawing.Point(0, 40);
            this.pnlActivityContent.Name = "pnlActivityContent";
            this.pnlActivityContent.Padding = new System.Windows.Forms.Padding(15);
            this.pnlActivityContent.Size = new System.Drawing.Size(543, 220);
            this.pnlActivityContent.TabIndex = 1;

            // 
            // lstActivity
            // 
            this.lstActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstActivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstActivity.FullRowSelect = true;
            this.lstActivity.Location = new System.Drawing.Point(15, 15);
            this.lstActivity.Name = "lstActivity";
            this.lstActivity.Size = new System.Drawing.Size(513, 190);
            this.lstActivity.TabIndex = 0;
            this.lstActivity.UseCompatibleStateImageBehavior = false;
            this.lstActivity.View = System.Windows.Forms.View.Details;

            // 
            // pnlQuickActions
            // 
            this.pnlQuickActions.Controls.Add(this.pnlActionsGrid);
            this.pnlQuickActions.Controls.Add(this.lblQuickActionsTitle);
            this.pnlQuickActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuickActions.Location = new System.Drawing.Point(32, 682);
            this.pnlQuickActions.Name = "pnlQuickActions";
            this.pnlQuickActions.Size = new System.Drawing.Size(1116, 180);
            this.pnlQuickActions.TabIndex = 4;

            // 
            // lblQuickActionsTitle
            // 
            this.lblQuickActionsTitle.AutoSize = true;
            this.lblQuickActionsTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblQuickActionsTitle.Location = new System.Drawing.Point(10, 20);
            this.lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            this.lblQuickActionsTitle.Size = new System.Drawing.Size(128, 25);
            this.lblQuickActionsTitle.TabIndex = 0;
            this.lblQuickActionsTitle.Text = "Quick Actions";

            // 
            // pnlActionsGrid
            // 
            this.pnlActionsGrid.Controls.Add(this.btnActionManageUsers);
            this.pnlActionsGrid.Controls.Add(this.btnActionManageExpenses);
            this.pnlActionsGrid.Controls.Add(this.btnActionGenerateReport);
            this.pnlActionsGrid.Controls.Add(this.btnActionViewInventory);
            this.pnlActionsGrid.Controls.Add(this.btnActionAddProduct);
            this.pnlActionsGrid.Controls.Add(this.btnActionViewSales);
            this.pnlActionsGrid.Location = new System.Drawing.Point(10, 55);
            this.pnlActionsGrid.Name = "pnlActionsGrid";
            this.pnlActionsGrid.Size = new System.Drawing.Size(1096, 110);
            this.pnlActionsGrid.TabIndex = 1;

            // 
            // btnActionViewSales
            // 
            this.btnActionViewSales.BackColor = System.Drawing.Color.White;
            this.btnActionViewSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionViewSales.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionViewSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionViewSales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionViewSales.Location = new System.Drawing.Point(5, 5);
            this.btnActionViewSales.Name = "btnActionViewSales";
            this.btnActionViewSales.Size = new System.Drawing.Size(175, 100);
            this.btnActionViewSales.TabIndex = 0;
            this.btnActionViewSales.Text = "📊\r\n\r\nView Sales";
            this.btnActionViewSales.UseVisualStyleBackColor = false;

            // 
            // btnActionAddProduct
            // 
            this.btnActionAddProduct.BackColor = System.Drawing.Color.White;
            this.btnActionAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionAddProduct.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionAddProduct.Location = new System.Drawing.Point(190, 5);
            this.btnActionAddProduct.Name = "btnActionAddProduct";
            this.btnActionAddProduct.Size = new System.Drawing.Size(175, 100);
            this.btnActionAddProduct.TabIndex = 1;
            this.btnActionAddProduct.Text = "➕\r\n\r\nAdd Product";
            this.btnActionAddProduct.UseVisualStyleBackColor = false;

            // 
            // btnActionViewInventory
            // 
            this.btnActionViewInventory.BackColor = System.Drawing.Color.White;
            this.btnActionViewInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionViewInventory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionViewInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionViewInventory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionViewInventory.Location = new System.Drawing.Point(375, 5);
            this.btnActionViewInventory.Name = "btnActionViewInventory";
            this.btnActionViewInventory.Size = new System.Drawing.Size(175, 100);
            this.btnActionViewInventory.TabIndex = 2;
            this.btnActionViewInventory.Text = "📦\r\n\r\nView Inventory";
            this.btnActionViewInventory.UseVisualStyleBackColor = false;

            // 
            // btnActionGenerateReport
            // 
            this.btnActionGenerateReport.BackColor = System.Drawing.Color.White;
            this.btnActionGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionGenerateReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionGenerateReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionGenerateReport.Location = new System.Drawing.Point(560, 5);
            this.btnActionGenerateReport.Name = "btnActionGenerateReport";
            this.btnActionGenerateReport.Size = new System.Drawing.Size(175, 100);
            this.btnActionGenerateReport.TabIndex = 3;
            this.btnActionGenerateReport.Text = "📈\r\n\r\nGenerate Report";
            this.btnActionGenerateReport.UseVisualStyleBackColor = false;

            // 
            // btnActionManageExpenses
            // 
            this.btnActionManageExpenses.BackColor = System.Drawing.Color.White;
            this.btnActionManageExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionManageExpenses.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionManageExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionManageExpenses.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionManageExpenses.Location = new System.Drawing.Point(745, 5);
            this.btnActionManageExpenses.Name = "btnActionManageExpenses";
            this.btnActionManageExpenses.Size = new System.Drawing.Size(175, 100);
            this.btnActionManageExpenses.TabIndex = 4;
            this.btnActionManageExpenses.Text = "💳\r\n\r\nManage Expenses";
            this.btnActionManageExpenses.UseVisualStyleBackColor = false;

            // 
            // btnActionManageUsers
            // 
            this.btnActionManageUsers.BackColor = System.Drawing.Color.White;
            this.btnActionManageUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActionManageUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.btnActionManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActionManageUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActionManageUsers.Location = new System.Drawing.Point(930, 5);
            this.btnActionManageUsers.Name = "btnActionManageUsers";
            this.btnActionManageUsers.Size = new System.Drawing.Size(175, 100);
            this.btnActionManageUsers.TabIndex = 5;
            this.btnActionManageUsers.Text = "👥\r\n\r\nManage Users";
            this.btnActionManageUsers.UseVisualStyleBackColor = false;

            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.statusLabelLive,
                this.statusLabelRefresh,
                this.statusLabelDateTime});
            this.statusStrip.Location = new System.Drawing.Point(220, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1180, 22);
            this.statusStrip.TabIndex = 4;

            // 
            // statusLabelLive
            // 
            this.statusLabelLive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusLabelLive.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.statusLabelLive.Name = "statusLabelLive";
            this.statusLabelLive.Size = new System.Drawing.Size(190, 17);
            this.statusLabelLive.Text = "🟢 Live - Last Update: 10:15:32 AM";

            // 
            // statusLabelRefresh
            // 
            this.statusLabelRefresh.Name = "statusLabelRefresh";
            this.statusLabelRefresh.Size = new System.Drawing.Size(320, 17);
            this.statusLabelRefresh.Spring = true;
            this.statusLabelRefresh.Text = "KPIs: Auto-refresh 5s | Alerts: 30s | Activity: 60s";
            this.statusLabelRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // statusLabelDateTime
            // 
            this.statusLabelDateTime.Name = "statusLabelDateTime";
            this.statusLabelDateTime.Size = new System.Drawing.Size(320, 17);
            this.statusLabelDateTime.Text = "Wednesday, October 15, 2025 | DB: 2.3GB / 10GB | Health: Good";
            this.statusLabelDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // frmAdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 720);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopNav);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "frmAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory and Sales Management System";

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlTopNav.ResumeLayout(false);
            this.pnlTopNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlMainContent.PerformLayout();
            this.pnlKPIRow1.ResumeLayout(false);
            this.pnlKPISales.ResumeLayout(false);
            this.pnlKPIProfit.ResumeLayout(false);
            this.pnlKPITransactions.ResumeLayout(false);
            this.pnlKPIRow2.ResumeLayout(false);
            this.pnlKPIBestSeller.ResumeLayout(false);
            this.pnlKPIUsers.ResumeLayout(false);
            this.pnlKPILowStock.ResumeLayout(false);
            this.pnlTwoColumn.ResumeLayout(false);
            this.pnlAlertsCard.ResumeLayout(false);
            this.pnlAlertsHeader.ResumeLayout(false);
            this.pnlAlertsHeader.PerformLayout();
            this.pnlAlertsContent.ResumeLayout(false);
            this.pnlActivityCard.ResumeLayout(false);
            this.pnlActivityHeader.ResumeLayout(false);
            this.pnlActivityHeader.PerformLayout();
            this.pnlActivityContent.ResumeLayout(false);
            this.pnlQuickActions.ResumeLayout(false);
            this.pnlQuickActions.PerformLayout();
            this.pnlActionsGrid.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Menu Bar
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileNewSale;
        private System.Windows.Forms.ToolStripMenuItem menuFileImport;
        private System.Windows.Forms.ToolStripMenuItem menuFileImportProducts;
        private System.Windows.Forms.ToolStripMenuItem menuFileImportExpenses;
        private System.Windows.Forms.ToolStripMenuItem menuFileImportUsers;
        private System.Windows.Forms.ToolStripMenuItem menuFileExport;
        private System.Windows.Forms.ToolStripMenuItem menuFileExportPDF;
        private System.Windows.Forms.ToolStripMenuItem menuFileExportExcel;
        private System.Windows.Forms.ToolStripMenuItem menuFileExportCSV;
        private System.Windows.Forms.ToolStripSeparator menuFileSep1;
        private System.Windows.Forms.ToolStripMenuItem menuFilePrint;
        private System.Windows.Forms.ToolStripMenuItem menuFilePrintDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuFilePrintDaily;
        private System.Windows.Forms.ToolStripMenuItem menuFilePrintSetup;
        private System.Windows.Forms.ToolStripSeparator menuFileSep2;
        private System.Windows.Forms.ToolStripMenuItem menuFileBackup;
        private System.Windows.Forms.ToolStripMenuItem menuFileRestore;
        private System.Windows.Forms.ToolStripSeparator menuFileSep3;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;

        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuEditUndo;
        private System.Windows.Forms.ToolStripMenuItem menuEditRedo;
        private System.Windows.Forms.ToolStripSeparator menuEditSep1;
        private System.Windows.Forms.ToolStripMenuItem menuEditFind;
        private System.Windows.Forms.ToolStripSeparator menuEditSep2;
        private System.Windows.Forms.ToolStripMenuItem menuEditRemove;
        private System.Windows.Forms.ToolStripMenuItem menuEditProduct;
        private System.Windows.Forms.ToolStripMenuItem menuEditUser;
        private System.Windows.Forms.ToolStripSeparator menuEditSep3;
        private System.Windows.Forms.ToolStripMenuItem menuEditPreferences;

        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuViewDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuViewSales;
        private System.Windows.Forms.ToolStripMenuItem menuViewInventory;
        private System.Windows.Forms.ToolStripSeparator menuViewSep1;
        private System.Windows.Forms.ToolStripMenuItem menuViewCustomize;
        private System.Windows.Forms.ToolStripMenuItem menuViewToggleAlerts;
        private System.Windows.Forms.ToolStripMenuItem menuViewToggleActivity;
        private System.Windows.Forms.ToolStripSeparator menuViewSep2;
        private System.Windows.Forms.ToolStripMenuItem menuViewZoomIn;
        private System.Windows.Forms.ToolStripMenuItem menuViewZoomOut;
        private System.Windows.Forms.ToolStripMenuItem menuViewZoomReset;
        private System.Windows.Forms.ToolStripSeparator menuViewSep3;
        private System.Windows.Forms.ToolStripMenuItem menuViewFullScreen;
        private System.Windows.Forms.ToolStripMenuItem menuViewRefresh;

        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuToolsCalculator;
        private System.Windows.Forms.ToolStripMenuItem menuToolsSearch;
        private System.Windows.Forms.ToolStripSeparator menuToolsSep1;
        private System.Windows.Forms.ToolStripMenuItem menuToolsDatabase;
        private System.Windows.Forms.ToolStripMenuItem menuToolsDbArchive;
        private System.Windows.Forms.ToolStripMenuItem menuToolsDbRebuild;
        private System.Windows.Forms.ToolStripMenuItem menuToolsDbSize;
        private System.Windows.Forms.ToolStripMenuItem menuToolsDbValidate;
        private System.Windows.Forms.ToolStripSeparator menuToolsSep2;
        private System.Windows.Forms.ToolStripMenuItem menuToolsETL;
        private System.Windows.Forms.ToolStripMenuItem menuToolsETLTrigger;
        private System.Windows.Forms.ToolStripMenuItem menuToolsETLHistory;
        private System.Windows.Forms.ToolStripMenuItem menuToolsETLSchedule;
        private System.Windows.Forms.ToolStripSeparator menuToolsSep3;
        private System.Windows.Forms.ToolStripMenuItem menuToolsSettings;
        private System.Windows.Forms.ToolStripMenuItem menuToolsOptions;

        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.ToolStripMenuItem menuReportsQuick;
        private System.Windows.Forms.ToolStripMenuItem menuReportsQuickDaily;
        private System.Windows.Forms.ToolStripMenuItem menuReportsQuickShift;
        private System.Windows.Forms.ToolStripMenuItem menuReportsQuickCashFlow;
        private System.Windows.Forms.ToolStripSeparator menuReportsSep1;
        private System.Windows.Forms.ToolStripMenuItem menuReportsSales;
        private System.Windows.Forms.ToolStripMenuItem menuReportsInventory;
        private System.Windows.Forms.ToolStripMenuItem menuReportsPL;
        private System.Windows.Forms.ToolStripMenuItem menuReportsExpenses;
        private System.Windows.Forms.ToolStripSeparator menuReportsSep2;
        private System.Windows.Forms.ToolStripMenuItem menuReportsValuation;
        private System.Windows.Forms.ToolStripSeparator menuReportsSep3;
        private System.Windows.Forms.ToolStripMenuItem menuReportsSchedule;
        private System.Windows.Forms.ToolStripMenuItem menuReportsScheduleDaily;
        private System.Windows.Forms.ToolStripMenuItem menuReportsScheduleWeekly;
        private System.Windows.Forms.ToolStripMenuItem menuReportsScheduleMonthly;
        private System.Windows.Forms.ToolStripSeparator menuReportsSep4;
        private System.Windows.Forms.ToolStripMenuItem menuReportsExportAll;

        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHelpGuide;
        private System.Windows.Forms.ToolStripMenuItem menuHelpShortcuts;
        private System.Windows.Forms.ToolStripSeparator menuHelpSep1;
        private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
        private System.Windows.Forms.ToolStripMenuItem menuHelpSupport;

        // Top Navigation
        private System.Windows.Forms.Panel pnlTopNav;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnLogout;

        // Sidebar
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnSidebarDashboard;
        private System.Windows.Forms.Button btnSidebarSales;
        private System.Windows.Forms.Button btnSidebarInventory;
        private System.Windows.Forms.Button btnSidebarExpenses;
        private System.Windows.Forms.Button btnSidebarUsers;
        private System.Windows.Forms.Button btnSidebarReports;
        private System.Windows.Forms.Button btnSidebarSettings;

        // Main Content
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Label lblPageTitle;

        // KPI Cards - Row 1
        private System.Windows.Forms.Panel pnlKPIRow1;
        private System.Windows.Forms.Panel pnlKPISales;
        private System.Windows.Forms.Label lblKPISalesTitle;
        private System.Windows.Forms.Label lblKPISalesValue;
        private System.Windows.Forms.Label lblKPISalesTrend;
        private System.Windows.Forms.Label lblKPISalesBadge;

        private System.Windows.Forms.Panel pnlKPIProfit;
        private System.Windows.Forms.Label lblKPIProfitTitle;
        private System.Windows.Forms.Label lblKPIProfitValue;
        private System.Windows.Forms.Label lblKPIProfitTrend;
        private System.Windows.Forms.Label lblKPIProfitBadge;

        private System.Windows.Forms.Panel pnlKPITransactions;
        private System.Windows.Forms.Label lblKPITransactionsTitle;
        private System.Windows.Forms.Label lblKPITransactionsValue;
        private System.Windows.Forms.Label lblKPITransactionsSubtitle;
        private System.Windows.Forms.Label lblKPITransactionsBadge;

        // KPI Cards - Row 2
        private System.Windows.Forms.Panel pnlKPIRow2;
        private System.Windows.Forms.Panel pnlKPIBestSeller;
        private System.Windows.Forms.Label lblKPIBestSellerTitle;
        private System.Windows.Forms.Label lblKPIBestSellerValue;
        private System.Windows.Forms.Label lblKPIBestSellerSubtitle;
        private System.Windows.Forms.Label lblKPIBestSellerBadge;

        private System.Windows.Forms.Panel pnlKPIUsers;
        private System.Windows.Forms.Label lblKPIUsersTitle;
        private System.Windows.Forms.Label lblKPIUsersValue;
        private System.Windows.Forms.Label lblKPIUsersSubtitle;
        private System.Windows.Forms.Label lblKPIUsersBadge;

        private System.Windows.Forms.Panel pnlKPILowStock;
        private System.Windows.Forms.Label lblKPILowStockTitle;
        private System.Windows.Forms.Label lblKPILowStockValue;
        private System.Windows.Forms.Label lblKPILowStockSubtitle;
        private System.Windows.Forms.Label lblKPILowStockBadge;

        // Two Column Section
        private System.Windows.Forms.Panel pnlTwoColumn;

        // System Alerts
        private System.Windows.Forms.Panel pnlAlertsCard;
        private System.Windows.Forms.Panel pnlAlertsHeader;
        private System.Windows.Forms.Label lblAlertsTitle;
        private System.Windows.Forms.Label lblAlertsRefresh;
        private System.Windows.Forms.Panel pnlAlertsContent;
        private System.Windows.Forms.ListView lstAlerts;
        private System.Windows.Forms.Button btnViewAllAlerts;
        private System.Windows.Forms.Button btnDismissAllAlerts;
        private System.Windows.Forms.Button btnAlertSettings;
        // Pagination for Alerts (declared because InitializeComponent creates these controls)
        private System.Windows.Forms.Button btnAlertsPrev;
        private System.Windows.Forms.Button btnAlertsNext;
        private System.Windows.Forms.Label lblAlertsPage;

        // Recent Activity
        private System.Windows.Forms.Panel pnlActivityCard;
        private System.Windows.Forms.Panel pnlActivityHeader;
        private System.Windows.Forms.Label lblActivityTitle;
        private System.Windows.Forms.Label lblActivityRefresh;
        private System.Windows.Forms.Panel pnlActivityContent;
        private System.Windows.Forms.ListView lstActivity;
        private System.Windows.Forms.Button btnViewAllActivity;
        private System.Windows.Forms.Button btnClearActivity;
        private System.Windows.Forms.Button btnActivityFilter;
        private System.Windows.Forms.Button btnActivityPrev;
        private System.Windows.Forms.Button btnActivityNext;
        private System.Windows.Forms.Label lblActivityPage;

        // Quick Actions
        private System.Windows.Forms.Panel pnlQuickActions;
        private System.Windows.Forms.Label lblQuickActionsTitle;
        private System.Windows.Forms.Panel pnlActionsGrid;
        private System.Windows.Forms.Button btnActionViewSales;
        private System.Windows.Forms.Button btnActionAddProduct;
        private System.Windows.Forms.Button btnActionViewInventory;
        private System.Windows.Forms.Button btnActionGenerateReport;
        private System.Windows.Forms.Button btnActionManageExpenses;
        private System.Windows.Forms.Button btnActionManageUsers;

        // Status Bar
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelLive;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelRefresh;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelDateTime;
        private System.Windows.Forms.ToolTip toolTipMain;
    }
}