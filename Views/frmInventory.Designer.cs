namespace InventoryAndSalesManagementSystem
{
    partial class frmInventory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuFileNewProduct = new ToolStripMenuItem();
            menuFileImport = new ToolStripMenuItem();
            menuFileExport = new ToolStripMenuItem();
            menuFileSep1 = new ToolStripSeparator();
            menuFileExit = new ToolStripMenuItem();
            menuEdit = new ToolStripMenuItem();
            menuEditUndo = new ToolStripMenuItem();
            menuEditRedo = new ToolStripMenuItem();
            menuEditSep1 = new ToolStripSeparator();
            menuEditFind = new ToolStripMenuItem();
            menuEditSep2 = new ToolStripSeparator();
            menuEditDelete = new ToolStripMenuItem();
            menuView = new ToolStripMenuItem();
            menuViewRefresh = new ToolStripMenuItem();
            menuViewSep1 = new ToolStripSeparator();
            menuViewFullScreen = new ToolStripMenuItem();
            menuTools = new ToolStripMenuItem();
            menuToolsBarcode = new ToolStripMenuItem();
            menuToolsBatch = new ToolStripMenuItem();
            menuToolsSep1 = new ToolStripSeparator();
            menuToolsSettings = new ToolStripMenuItem();
            menuReports = new ToolStripMenuItem();
            menuReportsInventory = new ToolStripMenuItem();
            menuReportsStock = new ToolStripMenuItem();
            menuReportsExpiry = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpAbout = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            pnlSidebar = new Panel();
            btnSidebarSettings = new Button();
            btnSidebarReports = new Button();
            btnSidebarBatches = new Button();
            btnSidebarSuppliers = new Button();
            btnSidebarCategories = new Button();
            btnSidebarProducts = new Button();
            pnlMainContent = new Panel();
            pnlProductDetails = new Panel();
            tabProductDetails = new TabControl();
            tabGeneral = new TabPage();
            tabPricing = new TabPage();
            tabBarcode = new TabPage();
            tabBatch = new TabPage();
            tabHistory = new TabPage();
            tabBulkOps = new TabPage();
            pnlActions = new Panel();
            btnAddProduct = new Button();
            btnEditProduct = new Button();
            btnDeleteProduct = new Button();
            btnBulkImport = new Button();
            btnExport = new Button();
            btnPrintBarcodes = new Button();
            btnRefresh = new Button();
            pnlProductList = new Panel();
            lblProducts = new Label();
            dgvProducts = new DataGridView();
            pnlPagination = new Panel();
            lblPageSize = new Label();
            numPageSize = new NumericUpDown();
            btnPrevPage = new Button();
            lblPageInfo = new Label();
            btnNextPage = new Button();
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAdvancedSearch = new Button();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            chkLowStock = new CheckBox();
            chkExpiringSoon = new CheckBox();
            chkFlaggedForReview = new CheckBox();
            btnApplyFilters = new Button();
            btnClearFilters = new Button();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnSaveAndNew = new Button();
            btnReset = new Button();
            btnCancel = new Button();
            btnDelete = new Button();
            btnDuplicate = new Button();
            pnlMessage = new Panel();
            picMessageIcon = new PictureBox();
            lblMessage = new Label();
            progressBar = new ProgressBar();
            menuStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlMainContent.SuspendLayout();
            pnlProductDetails.SuspendLayout();
            tabProductDetails.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            pnlPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPageSize).BeginInit();
            pnlSearch.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMessage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMessageIcon).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            // Phase 6: the Tools and Reports menus were entirely inert ("coming soon"),
            // so they are removed rather than left as a half-built menu.
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuEdit, menuView, menuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(1371, 30);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // menuFile
            // 
            // Export was inert; dropped from the File menu.
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileNewProduct, menuFileImport, menuFileSep1, menuFileExit });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(46, 24);
            menuFile.Text = "File";
            // 
            // menuFileNewProduct
            // 
            menuFileNewProduct.Name = "menuFileNewProduct";
            menuFileNewProduct.Size = new Size(198, 26);
            menuFileNewProduct.Text = "New Product";
            // 
            // menuFileImport
            // 
            menuFileImport.Name = "menuFileImport";
            menuFileImport.Size = new Size(198, 26);
            menuFileImport.Text = "Import Products";
            // 
            // menuFileExport
            // 
            menuFileExport.Name = "menuFileExport";
            menuFileExport.Size = new Size(198, 26);
            menuFileExport.Text = "Export Products";
            // 
            // menuFileSep1
            // 
            menuFileSep1.Name = "menuFileSep1";
            menuFileSep1.Size = new Size(195, 6);
            // 
            // menuFileExit
            // 
            menuFileExit.Name = "menuFileExit";
            menuFileExit.Size = new Size(198, 26);
            menuFileExit.Text = "Exit";
            // 
            // menuEdit
            // 
            // Phase 6: Undo/Redo were inert placeholders; only Find and Delete do anything, so the rest are dropped.
            menuEdit.DropDownItems.AddRange(new ToolStripItem[] { menuEditFind, menuEditSep2, menuEditDelete });
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(49, 24);
            menuEdit.Text = "Edit";
            // 
            // menuEditUndo
            // 
            menuEditUndo.Name = "menuEditUndo";
            menuEditUndo.Size = new Size(191, 26);
            menuEditUndo.Text = "Undo";
            // 
            // menuEditRedo
            // 
            menuEditRedo.Name = "menuEditRedo";
            menuEditRedo.Size = new Size(191, 26);
            menuEditRedo.Text = "Redo";
            // 
            // menuEditSep1
            // 
            menuEditSep1.Name = "menuEditSep1";
            menuEditSep1.Size = new Size(188, 6);
            // 
            // menuEditFind
            // 
            menuEditFind.Name = "menuEditFind";
            menuEditFind.Size = new Size(191, 26);
            menuEditFind.Text = "Find Product";
            // 
            // menuEditSep2
            // 
            menuEditSep2.Name = "menuEditSep2";
            menuEditSep2.Size = new Size(188, 6);
            // 
            // menuEditDelete
            // 
            menuEditDelete.Name = "menuEditDelete";
            menuEditDelete.Size = new Size(191, 26);
            menuEditDelete.Text = "Delete Product";
            // 
            // menuView
            // 
            menuView.DropDownItems.AddRange(new ToolStripItem[] { menuViewRefresh, menuViewSep1, menuViewFullScreen });
            menuView.Name = "menuView";
            menuView.Size = new Size(55, 24);
            menuView.Text = "View";
            // 
            // menuViewRefresh
            // 
            menuViewRefresh.Name = "menuViewRefresh";
            menuViewRefresh.Size = new Size(163, 26);
            menuViewRefresh.Text = "Refresh";
            // 
            // menuViewSep1
            // 
            menuViewSep1.Name = "menuViewSep1";
            menuViewSep1.Size = new Size(160, 6);
            // 
            // menuViewFullScreen
            // 
            menuViewFullScreen.Name = "menuViewFullScreen";
            menuViewFullScreen.Size = new Size(163, 26);
            menuViewFullScreen.Text = "Full Screen";
            // 
            // menuTools
            // 
            menuTools.DropDownItems.AddRange(new ToolStripItem[] { menuToolsBarcode, menuToolsBatch, menuToolsSep1, menuToolsSettings });
            menuTools.Name = "menuTools";
            menuTools.Size = new Size(58, 24);
            menuTools.Text = "Tools";
            // 
            // menuToolsBarcode
            // 
            menuToolsBarcode.Name = "menuToolsBarcode";
            menuToolsBarcode.Size = new Size(221, 26);
            menuToolsBarcode.Text = "Barcode Generator";
            // 
            // menuToolsBatch
            // 
            menuToolsBatch.Name = "menuToolsBatch";
            menuToolsBatch.Size = new Size(221, 26);
            menuToolsBatch.Text = "Batch Management";
            // 
            // menuToolsSep1
            // 
            menuToolsSep1.Name = "menuToolsSep1";
            menuToolsSep1.Size = new Size(218, 6);
            // 
            // menuToolsSettings
            // 
            menuToolsSettings.Name = "menuToolsSettings";
            menuToolsSettings.Size = new Size(221, 26);
            menuToolsSettings.Text = "Settings";
            // 
            // menuReports
            // 
            menuReports.DropDownItems.AddRange(new ToolStripItem[] { menuReportsInventory, menuReportsStock, menuReportsExpiry });
            menuReports.Name = "menuReports";
            menuReports.Size = new Size(74, 24);
            menuReports.Text = "Reports";
            // 
            // menuReportsInventory
            // 
            menuReportsInventory.Name = "menuReportsInventory";
            menuReportsInventory.Size = new Size(202, 26);
            menuReportsInventory.Text = "Inventory Report";
            // 
            // menuReportsStock
            // 
            menuReportsStock.Name = "menuReportsStock";
            menuReportsStock.Size = new Size(202, 26);
            menuReportsStock.Text = "Stock Report";
            // 
            // menuReportsExpiry
            // 
            menuReportsExpiry.Name = "menuReportsExpiry";
            menuReportsExpiry.Size = new Size(202, 26);
            menuReportsExpiry.Text = "Expiry Report";
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(55, 24);
            menuHelp.Text = "Help";
            // 
            // menuHelpAbout
            // 
            menuHelpAbout.Name = "menuHelpAbout";
            menuHelpAbout.Size = new Size(133, 26);
            menuHelpAbout.Text = "About";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 120, 212);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(lblPageSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 30);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1371, 73);
            pnlHeader.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(23, 13);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(366, 37);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "📦 Inventory and Sales Management System";
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F);
            lblPageSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            lblPageSubtitle.Location = new Point(23, 47);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(306, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Manage products, stock, and inventory";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(45, 45, 48);
            pnlSidebar.Controls.Add(btnSidebarSettings);
            pnlSidebar.Controls.Add(btnSidebarReports);
            pnlSidebar.Controls.Add(btnSidebarBatches);
            pnlSidebar.Controls.Add(btnSidebarSuppliers);
            pnlSidebar.Controls.Add(btnSidebarCategories);
            pnlSidebar.Controls.Add(btnSidebarProducts);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 103);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(251, 857);
            pnlSidebar.TabIndex = 2;
            // 
            // btnSidebarSettings
            // 
            btnSidebarSettings.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSettings.Dock = DockStyle.Top;
            btnSidebarSettings.FlatAppearance.BorderSize = 0;
            btnSidebarSettings.FlatStyle = FlatStyle.Flat;
            btnSidebarSettings.Font = new Font("Segoe UI", 10F);
            btnSidebarSettings.ForeColor = Color.White;
            btnSidebarSettings.Location = new Point(0, 335);
            btnSidebarSettings.Margin = new Padding(3, 4, 3, 4);
            btnSidebarSettings.Name = "btnSidebarSettings";
            btnSidebarSettings.Padding = new Padding(27, 0, 0, 0);
            btnSidebarSettings.Size = new Size(251, 67);
            btnSidebarSettings.TabIndex = 5;
            btnSidebarSettings.Text = "Settings";
            btnSidebarSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarSettings.UseVisualStyleBackColor = false;
            // 
            // btnSidebarReports
            // 
            btnSidebarReports.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarReports.Dock = DockStyle.Top;
            btnSidebarReports.FlatAppearance.BorderSize = 0;
            btnSidebarReports.FlatStyle = FlatStyle.Flat;
            btnSidebarReports.Font = new Font("Segoe UI", 10F);
            btnSidebarReports.ForeColor = Color.White;
            btnSidebarReports.Location = new Point(0, 268);
            btnSidebarReports.Margin = new Padding(3, 4, 3, 4);
            btnSidebarReports.Name = "btnSidebarReports";
            btnSidebarReports.Padding = new Padding(27, 0, 0, 0);
            btnSidebarReports.Size = new Size(251, 67);
            btnSidebarReports.TabIndex = 4;
            btnSidebarReports.Text = "Reports";
            btnSidebarReports.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarReports.UseVisualStyleBackColor = false;
            // 
            // btnSidebarBatches
            // 
            btnSidebarBatches.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarBatches.Dock = DockStyle.Top;
            btnSidebarBatches.FlatAppearance.BorderSize = 0;
            btnSidebarBatches.FlatStyle = FlatStyle.Flat;
            btnSidebarBatches.Font = new Font("Segoe UI", 10F);
            btnSidebarBatches.ForeColor = Color.White;
            btnSidebarBatches.Location = new Point(0, 201);
            btnSidebarBatches.Margin = new Padding(3, 4, 3, 4);
            btnSidebarBatches.Name = "btnSidebarBatches";
            btnSidebarBatches.Padding = new Padding(27, 0, 0, 0);
            btnSidebarBatches.Size = new Size(251, 67);
            btnSidebarBatches.TabIndex = 3;
            btnSidebarBatches.Text = "Batches";
            btnSidebarBatches.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarBatches.UseVisualStyleBackColor = false;
            // 
            // btnSidebarSuppliers
            // 
            btnSidebarSuppliers.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSuppliers.Dock = DockStyle.Top;
            btnSidebarSuppliers.FlatAppearance.BorderSize = 0;
            btnSidebarSuppliers.FlatStyle = FlatStyle.Flat;
            btnSidebarSuppliers.Font = new Font("Segoe UI", 10F);
            btnSidebarSuppliers.ForeColor = Color.White;
            btnSidebarSuppliers.Location = new Point(0, 134);
            btnSidebarSuppliers.Margin = new Padding(3, 4, 3, 4);
            btnSidebarSuppliers.Name = "btnSidebarSuppliers";
            btnSidebarSuppliers.Padding = new Padding(27, 0, 0, 0);
            btnSidebarSuppliers.Size = new Size(251, 67);
            btnSidebarSuppliers.TabIndex = 2;
            btnSidebarSuppliers.Text = "Suppliers";
            btnSidebarSuppliers.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarSuppliers.UseVisualStyleBackColor = false;
            // 
            // btnSidebarCategories
            // 
            btnSidebarCategories.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarCategories.Dock = DockStyle.Top;
            btnSidebarCategories.FlatAppearance.BorderSize = 0;
            btnSidebarCategories.FlatStyle = FlatStyle.Flat;
            btnSidebarCategories.Font = new Font("Segoe UI", 10F);
            btnSidebarCategories.ForeColor = Color.White;
            btnSidebarCategories.Location = new Point(0, 67);
            btnSidebarCategories.Margin = new Padding(3, 4, 3, 4);
            btnSidebarCategories.Name = "btnSidebarCategories";
            btnSidebarCategories.Padding = new Padding(27, 0, 0, 0);
            btnSidebarCategories.Size = new Size(251, 67);
            btnSidebarCategories.TabIndex = 1;
            btnSidebarCategories.Text = "Categories";
            btnSidebarCategories.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarCategories.UseVisualStyleBackColor = false;
            // 
            // btnSidebarProducts
            // 
            btnSidebarProducts.BackColor = Color.FromArgb(0, 120, 212);
            btnSidebarProducts.Dock = DockStyle.Top;
            btnSidebarProducts.FlatAppearance.BorderSize = 0;
            btnSidebarProducts.FlatStyle = FlatStyle.Flat;
            btnSidebarProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSidebarProducts.ForeColor = Color.White;
            btnSidebarProducts.Location = new Point(0, 0);
            btnSidebarProducts.Margin = new Padding(3, 4, 3, 4);
            btnSidebarProducts.Name = "btnSidebarProducts";
            btnSidebarProducts.Padding = new Padding(27, 0, 0, 0);
            btnSidebarProducts.Size = new Size(251, 67);
            btnSidebarProducts.TabIndex = 0;
            btnSidebarProducts.Text = "Products";
            btnSidebarProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarProducts.UseVisualStyleBackColor = false;
            // 
            // pnlMainContent
            // 
            pnlMainContent.Controls.Add(pnlProductDetails);
            pnlMainContent.Controls.Add(pnlActions);
            pnlMainContent.Controls.Add(pnlProductList);
            pnlMainContent.Controls.Add(pnlSearch);
            // Scroll when the stacked content is taller than the visible area (all children are
            // Dock.Top, so the panel reports the full 857px extent and shows a vertical scrollbar).
            pnlMainContent.AutoScroll = true;
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(251, 103);
            pnlMainContent.Margin = new Padding(3, 4, 3, 4);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(1120, 857);
            pnlMainContent.TabIndex = 3;
            // 
            // pnlProductDetails
            // 
            pnlProductDetails.Controls.Add(tabProductDetails);
            // Top (fixed height) rather than Fill so every panel in pnlMainContent contributes to the
            // AutoScroll extent; a Fill child would instead absorb slack and defeat scrolling.
            pnlProductDetails.Dock = DockStyle.Top;
            pnlProductDetails.Location = new Point(0, 613);
            pnlProductDetails.Margin = new Padding(3, 4, 3, 4);
            pnlProductDetails.Name = "pnlProductDetails";
            pnlProductDetails.Padding = new Padding(23, 27, 23, 27);
            pnlProductDetails.Size = new Size(1120, 244);
            pnlProductDetails.TabIndex = 3;
            // 
            // tabProductDetails
            // 
            tabProductDetails.Controls.Add(tabGeneral);
            tabProductDetails.Controls.Add(tabPricing);
            tabProductDetails.Controls.Add(tabBarcode);
            tabProductDetails.Controls.Add(tabBatch);
            tabProductDetails.Controls.Add(tabHistory);
            tabProductDetails.Controls.Add(tabBulkOps);
            tabProductDetails.Dock = DockStyle.Fill;
            tabProductDetails.Font = new Font("Segoe UI", 9F);
            tabProductDetails.Location = new Point(23, 27);
            tabProductDetails.Margin = new Padding(3, 4, 3, 4);
            tabProductDetails.Name = "tabProductDetails";
            tabProductDetails.SelectedIndex = 0;
            tabProductDetails.Size = new Size(1074, 190);
            tabProductDetails.TabIndex = 0;
            // 
            // tabGeneral
            // 
            tabGeneral.Location = new Point(4, 29);
            tabGeneral.Margin = new Padding(3, 4, 3, 4);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(3, 4, 3, 4);
            tabGeneral.Size = new Size(1066, 157);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "General Information";
            tabGeneral.UseVisualStyleBackColor = true;
            // 
            // tabPricing
            // 
            tabPricing.Location = new Point(4, 29);
            tabPricing.Margin = new Padding(3, 4, 3, 4);
            tabPricing.Name = "tabPricing";
            tabPricing.Padding = new Padding(3, 4, 3, 4);
            tabPricing.Size = new Size(1066, 155);
            tabPricing.TabIndex = 1;
            tabPricing.Text = "Pricing";
            tabPricing.UseVisualStyleBackColor = true;
            // 
            // tabBarcode
            // 
            tabBarcode.Location = new Point(4, 29);
            tabBarcode.Margin = new Padding(3, 4, 3, 4);
            tabBarcode.Name = "tabBarcode";
            tabBarcode.Padding = new Padding(3, 4, 3, 4);
            tabBarcode.Size = new Size(1066, 155);
            tabBarcode.TabIndex = 2;
            tabBarcode.Text = "Barcode";
            tabBarcode.UseVisualStyleBackColor = true;
            // 
            // tabBatch
            // 
            tabBatch.Location = new Point(4, 29);
            tabBatch.Margin = new Padding(3, 4, 3, 4);
            tabBatch.Name = "tabBatch";
            tabBatch.Padding = new Padding(3, 4, 3, 4);
            tabBatch.Size = new Size(1066, 155);
            tabBatch.TabIndex = 3;
            tabBatch.Text = "Batch Management";
            tabBatch.UseVisualStyleBackColor = true;
            // 
            // tabHistory
            // 
            tabHistory.Location = new Point(4, 29);
            tabHistory.Margin = new Padding(3, 4, 3, 4);
            tabHistory.Name = "tabHistory";
            tabHistory.Padding = new Padding(3, 4, 3, 4);
            tabHistory.Size = new Size(1066, 155);
            tabHistory.TabIndex = 4;
            tabHistory.Text = "Product History";
            tabHistory.UseVisualStyleBackColor = true;
            // 
            // tabBulkOps
            // 
            tabBulkOps.Controls.Add(pnlBulkImport);
            tabBulkOps.Controls.Add(pnlBulkExport);
            tabBulkOps.Controls.Add(pnlBulkUpdate);
            tabBulkOps.Controls.Add(pnlBulkDelete);
            tabBulkOps.Location = new Point(4, 29);
            tabBulkOps.Margin = new Padding(3, 4, 3, 4);
            tabBulkOps.Name = "tabBulkOps";
            tabBulkOps.Padding = new Padding(3, 4, 3, 4);
            tabBulkOps.Size = new Size(1066, 155);
            tabBulkOps.TabIndex = 5;
            tabBulkOps.Text = "Bulk Operations";
            tabBulkOps.UseVisualStyleBackColor = true;
            // 
            // pnlBulkImport
            // 
            pnlBulkImport = new Panel();
            pnlBulkImport.Location = new Point(6, 7);
            pnlBulkImport.Size = new Size(1054, 140);
            pnlBulkImport.BorderStyle = BorderStyle.FixedSingle;
            // instantiate bulk import controls
            lblBulkImportTitle = new Label();
            btnImportFromFile = new Button();
            dgvImportHistory = new DataGridView();
            btnViewImportLog = new Button();
            btnReimport = new Button();
            pnlBulkImport.Controls.Add(lblBulkImportTitle);
            pnlBulkImport.Controls.Add(btnImportFromFile);
            pnlBulkImport.Controls.Add(dgvImportHistory);
            pnlBulkImport.Controls.Add(btnViewImportLog);
            pnlBulkImport.Controls.Add(btnReimport);
            // 
            // pnlBulkExport
            // 
            pnlBulkExport = new Panel();
            pnlBulkExport.Location = new Point(6, 7);
            pnlBulkExport.Size = new Size(1054, 140);
            pnlBulkExport.BorderStyle = BorderStyle.FixedSingle;
            pnlBulkExport.Visible = false;
            // instantiate bulk export controls
            lblBulkExportTitle = new Label();
            lblExportFormat = new Label();
            cmbExportFormat = new ComboBox();
            chkIncludeInactive = new CheckBox();
            chkIncludePricing = new CheckBox();
            chkIncludeBatches = new CheckBox();
            btnExport = new Button();
            pnlBulkExport.Controls.Add(lblBulkExportTitle);
            pnlBulkExport.Controls.Add(lblExportFormat);
            pnlBulkExport.Controls.Add(cmbExportFormat);
            pnlBulkExport.Controls.Add(chkIncludeInactive);
            pnlBulkExport.Controls.Add(chkIncludePricing);
            pnlBulkExport.Controls.Add(chkIncludeBatches);
            pnlBulkExport.Controls.Add(btnExport);
            // 
            // pnlBulkUpdate
            // 
            pnlBulkUpdate = new Panel();
            pnlBulkUpdate.Location = new Point(6, 7);
            pnlBulkUpdate.Size = new Size(1054, 140);
            pnlBulkUpdate.BorderStyle = BorderStyle.FixedSingle;
            pnlBulkUpdate.Visible = false;
            // instantiate bulk update controls
            lblBulkUpdateTitle = new Label();
            lblUpdateField = new Label();
            cmbUpdateField = new ComboBox();
            lblNewValue = new Label();
            txtNewValue = new TextBox();
            dgvProductsToUpdate = new DataGridView();
            btnApplyBulkUpdate = new Button();
            pnlBulkUpdate.Controls.Add(lblBulkUpdateTitle);
            pnlBulkUpdate.Controls.Add(lblUpdateField);
            pnlBulkUpdate.Controls.Add(cmbUpdateField);
            pnlBulkUpdate.Controls.Add(lblNewValue);
            pnlBulkUpdate.Controls.Add(txtNewValue);
            pnlBulkUpdate.Controls.Add(dgvProductsToUpdate);
            pnlBulkUpdate.Controls.Add(btnApplyBulkUpdate);
            // 
            // pnlBulkDelete
            // 
            pnlBulkDelete = new Panel();
            pnlBulkDelete.Location = new Point(6, 7);
            pnlBulkDelete.Size = new Size(1054, 140);
            pnlBulkDelete.BorderStyle = BorderStyle.FixedSingle;
            pnlBulkDelete.Visible = false;
            // instantiate bulk delete controls
            lblBulkDeleteTitle = new Label();
            dgvProductsToDelete = new DataGridView();
            lblDeleteReason = new Label();
            txtDeleteReason = new TextBox();
            btnBulkDelete = new Button();
            pnlBulkDelete.Controls.Add(lblBulkDeleteTitle);
            pnlBulkDelete.Controls.Add(dgvProductsToDelete);
            pnlBulkDelete.Controls.Add(lblDeleteReason);
            pnlBulkDelete.Controls.Add(txtDeleteReason);
            pnlBulkDelete.Controls.Add(btnBulkDelete);
            // 
            // Bulk Import Controls
            // 
            lblBulkImportTitle.Location = new Point(10, 10);
            lblBulkImportTitle.Size = new Size(200, 20);
            lblBulkImportTitle.Text = "Bulk Import Products";
            lblBulkImportTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            btnImportFromFile.Location = new Point(10, 35);
            btnImportFromFile.Size = new Size(120, 30);
            btnImportFromFile.Text = "Import from File";
            btnImportFromFile.BackColor = Color.Blue;
            btnImportFromFile.ForeColor = Color.White;

            dgvImportHistory.Location = new Point(150, 35);
            dgvImportHistory.Size = new Size(600, 80);
            dgvImportHistory.AllowUserToAddRows = false;
            dgvImportHistory.AllowUserToDeleteRows = false;
            dgvImportHistory.ReadOnly = true;
            dgvImportHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnViewImportLog.Location = new Point(760, 35);
            btnViewImportLog.Size = new Size(100, 30);
            btnViewImportLog.Text = "View Log";

            btnReimport.Location = new Point(870, 35);
            btnReimport.Size = new Size(100, 30);
            btnReimport.Text = "Reimport";

            // Bulk Export Controls
            // 
            lblBulkExportTitle.Location = new Point(10, 10);
            lblBulkExportTitle.Size = new Size(200, 20);
            lblBulkExportTitle.Text = "Bulk Export Products";
            lblBulkExportTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblExportFormat.Location = new Point(10, 35);
            lblExportFormat.Size = new Size(80, 20);
            lblExportFormat.Text = "Format:";

            cmbExportFormat.Location = new Point(100, 32);
            cmbExportFormat.Size = new Size(100, 25);
            cmbExportFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExportFormat.Items.AddRange(new object[] { "CSV", "Excel" });
            cmbExportFormat.SelectedIndex = 0;

            chkIncludeInactive.Location = new Point(220, 35);
            chkIncludeInactive.Size = new Size(120, 20);
            chkIncludeInactive.Text = "Include Inactive";

            chkIncludePricing.Location = new Point(350, 35);
            chkIncludePricing.Size = new Size(120, 20);
            chkIncludePricing.Text = "Include Pricing";

            chkIncludeBatches.Location = new Point(480, 35);
            chkIncludeBatches.Size = new Size(120, 20);
            chkIncludeBatches.Text = "Include Batches";

            btnExport.Location = new Point(10, 70);
            btnExport.Size = new Size(120, 30);
            btnExport.Text = "Export";
            btnExport.BackColor = Color.Green;
            btnExport.ForeColor = Color.White;

            // Bulk Update Controls
            // 
            lblBulkUpdateTitle.Location = new Point(10, 10);
            lblBulkUpdateTitle.Size = new Size(200, 20);
            lblBulkUpdateTitle.Text = "Bulk Update Products";
            lblBulkUpdateTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblUpdateField.Location = new Point(10, 35);
            lblUpdateField.Size = new Size(80, 20);
            lblUpdateField.Text = "Update Field:";

            cmbUpdateField.Location = new Point(100, 32);
            cmbUpdateField.Size = new Size(120, 25);
            cmbUpdateField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUpdateField.Items.AddRange(new object[] { "Category", "Supplier", "Markup %", "Tax Rate" });

            lblNewValue.Location = new Point(240, 35);
            lblNewValue.Size = new Size(60, 20);
            lblNewValue.Text = "New Value:";

            txtNewValue.Location = new Point(310, 32);
            txtNewValue.Size = new Size(100, 25);

            dgvProductsToUpdate.Location = new Point(10, 65);
            dgvProductsToUpdate.Size = new Size(800, 60);
            dgvProductsToUpdate.AllowUserToAddRows = false;
            dgvProductsToUpdate.AllowUserToDeleteRows = false;
            dgvProductsToUpdate.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductsToUpdate.MultiSelect = true;

            btnApplyBulkUpdate.Location = new Point(820, 65);
            btnApplyBulkUpdate.Size = new Size(120, 30);
            btnApplyBulkUpdate.Text = "Apply Update";
            btnApplyBulkUpdate.BackColor = Color.Orange;
            btnApplyBulkUpdate.ForeColor = Color.White;

            // Bulk Delete Controls
            // 
            lblBulkDeleteTitle.Location = new Point(10, 10);
            lblBulkDeleteTitle.Size = new Size(200, 20);
            lblBulkDeleteTitle.Text = "Bulk Delete Products";
            lblBulkDeleteTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvProductsToDelete.Location = new Point(10, 35);
            dgvProductsToDelete.Size = new Size(600, 60);
            dgvProductsToDelete.AllowUserToAddRows = false;
            dgvProductsToDelete.AllowUserToDeleteRows = false;
            dgvProductsToDelete.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductsToDelete.MultiSelect = true;

            lblDeleteReason.Location = new Point(620, 35);
            lblDeleteReason.Size = new Size(100, 20);
            lblDeleteReason.Text = "Delete Reason*:";

            txtDeleteReason.Location = new Point(620, 55);
            txtDeleteReason.Size = new Size(200, 25);

            btnBulkDelete.Location = new Point(830, 55);
            btnBulkDelete.Size = new Size(120, 30);
            btnBulkDelete.Text = "Bulk Delete";
            btnBulkDelete.BackColor = Color.Red;
            btnBulkDelete.ForeColor = Color.White;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnAddProduct);
            pnlActions.Controls.Add(btnEditProduct);
            pnlActions.Controls.Add(btnDeleteProduct);
            pnlActions.Controls.Add(btnBulkImport);
            pnlActions.Controls.Add(btnExport);
            pnlActions.Controls.Add(btnPrintBarcodes);
            pnlActions.Controls.Add(btnRefresh);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 533);
            pnlActions.Margin = new Padding(3, 4, 3, 4);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(23, 27, 23, 27);
            pnlActions.Size = new Size(1120, 80);
            pnlActions.TabIndex = 2;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.FromArgb(40, 167, 69);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(23, 21);
            btnAddProduct.Margin = new Padding(3, 4, 3, 4);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(137, 46);
            btnAddProduct.TabIndex = 0;
            btnAddProduct.Text = "➕ Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // btnEditProduct
            // 
            btnEditProduct.BackColor = Color.FromArgb(0, 120, 212);
            btnEditProduct.Enabled = false;
            btnEditProduct.FlatStyle = FlatStyle.Flat;
            btnEditProduct.Font = new Font("Segoe UI", 10F);
            btnEditProduct.ForeColor = Color.White;
            btnEditProduct.Location = new Point(171, 20);
            btnEditProduct.Margin = new Padding(3, 4, 3, 4);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(120, 47);
            btnEditProduct.TabIndex = 1;
            btnEditProduct.Text = "✏️ Edit";
            btnEditProduct.UseVisualStyleBackColor = false;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteProduct.Enabled = false;
            btnDeleteProduct.FlatStyle = FlatStyle.Flat;
            btnDeleteProduct.Font = new Font("Segoe UI", 10F);
            btnDeleteProduct.ForeColor = Color.White;
            btnDeleteProduct.Location = new Point(308, 21);
            btnDeleteProduct.Margin = new Padding(3, 4, 3, 4);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(114, 47);
            btnDeleteProduct.TabIndex = 2;
            btnDeleteProduct.Text = "🗑️ Delete";
            btnDeleteProduct.UseVisualStyleBackColor = false;
            // 
            // btnBulkImport
            // 
            btnBulkImport.BackColor = Color.FromArgb(255, 193, 7);
            btnBulkImport.FlatStyle = FlatStyle.Flat;
            btnBulkImport.Font = new Font("Segoe UI", 10F);
            btnBulkImport.ForeColor = Color.White;
            btnBulkImport.Location = new Point(438, 20);
            btnBulkImport.Margin = new Padding(3, 4, 3, 4);
            btnBulkImport.Name = "btnBulkImport";
            btnBulkImport.Size = new Size(137, 47);
            btnBulkImport.TabIndex = 3;
            btnBulkImport.Text = "📥 Import";
            btnBulkImport.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(23, 162, 184);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(593, 20);
            btnExport.Margin = new Padding(3, 4, 3, 4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 47);
            btnExport.TabIndex = 4;
            btnExport.Text = "📤 Export";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnPrintBarcodes
            // 
            btnPrintBarcodes.BackColor = Color.FromArgb(102, 16, 242);
            btnPrintBarcodes.FlatStyle = FlatStyle.Flat;
            btnPrintBarcodes.Font = new Font("Segoe UI", 10F);
            btnPrintBarcodes.ForeColor = Color.White;
            btnPrintBarcodes.Location = new Point(730, 20);
            btnPrintBarcodes.Margin = new Padding(3, 4, 3, 4);
            btnPrintBarcodes.Name = "btnPrintBarcodes";
            btnPrintBarcodes.Size = new Size(126, 47);
            btnPrintBarcodes.TabIndex = 5;
            btnPrintBarcodes.Text = "🏷️ Print";
            btnPrintBarcodes.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(983, 20);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(114, 47);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlProductList
            // 
            pnlProductList.Controls.Add(lblProducts);
            pnlProductList.Controls.Add(dgvProducts);
            pnlProductList.Controls.Add(pnlPagination);
            pnlProductList.Dock = DockStyle.Top;
            pnlProductList.Location = new Point(0, 133);
            pnlProductList.Margin = new Padding(3, 4, 3, 4);
            pnlProductList.Name = "pnlProductList";
            pnlProductList.Padding = new Padding(23, 27, 23, 27);
            pnlProductList.Size = new Size(1120, 400);
            pnlProductList.TabIndex = 1;
            // 
            // lblProducts
            // 
            lblProducts.AutoSize = true;
            lblProducts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProducts.Location = new Point(23, 13);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(95, 28);
            lblProducts.TabIndex = 0;
            lblProducts.Text = "Products";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.Fixed3D;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(23, 27);
            dgvProducts.Margin = new Padding(3, 4, 3, 4);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1074, 293);
            dgvProducts.TabIndex = 1;
            // 
            // pnlPagination
            // 
            pnlPagination.Controls.Add(lblPageSize);
            pnlPagination.Controls.Add(numPageSize);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.Location = new Point(23, 320);
            pnlPagination.Margin = new Padding(3, 4, 3, 4);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Size = new Size(1074, 53);
            pnlPagination.TabIndex = 2;
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Font = new Font("Segoe UI", 9F);
            lblPageSize.Location = new Point(0, 16);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(75, 20);
            lblPageSize.TabIndex = 0;
            lblPageSize.Text = "Page Size:";
            // 
            // numPageSize
            // 
            numPageSize.Font = new Font("Segoe UI", 9F);
            numPageSize.Location = new Point(80, 13);
            numPageSize.Margin = new Padding(3, 4, 3, 4);
            numPageSize.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numPageSize.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numPageSize.Name = "numPageSize";
            numPageSize.Size = new Size(69, 27);
            numPageSize.TabIndex = 1;
            numPageSize.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // btnPrevPage
            // 
            btnPrevPage.BackColor = Color.FromArgb(108, 117, 125);
            btnPrevPage.FlatStyle = FlatStyle.Flat;
            btnPrevPage.Font = new Font("Segoe UI", 9F);
            btnPrevPage.ForeColor = Color.White;
            btnPrevPage.Location = new Point(171, 11);
            btnPrevPage.Margin = new Padding(3, 4, 3, 4);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(69, 33);
            btnPrevPage.TabIndex = 2;
            btnPrevPage.Text = "◀ Prev";
            btnPrevPage.UseVisualStyleBackColor = false;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 9F);
            lblPageInfo.Location = new Point(281, 18);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(145, 20);
            lblPageInfo.TabIndex = 3;
            lblPageInfo.Text = "Page 1 of 1 (0 items)";
            // 
            // btnNextPage
            // 
            btnNextPage.BackColor = Color.FromArgb(108, 117, 125);
            btnNextPage.FlatStyle = FlatStyle.Flat;
            btnNextPage.Font = new Font("Segoe UI", 9F);
            btnNextPage.ForeColor = Color.White;
            btnNextPage.Location = new Point(465, 11);
            btnNextPage.Margin = new Padding(3, 4, 3, 4);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(69, 33);
            btnNextPage.TabIndex = 4;
            btnNextPage.Text = "Next ▶";
            btnNextPage.UseVisualStyleBackColor = false;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(245, 245, 245);
            pnlSearch.Controls.Add(progressBar);
            pnlSearch.Controls.Add(pnlMessage);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnAdvancedSearch);
            pnlSearch.Controls.Add(lblCategory);
            pnlSearch.Controls.Add(cmbCategory);
            pnlSearch.Controls.Add(lblSupplier);
            pnlSearch.Controls.Add(cmbSupplier);
            pnlSearch.Controls.Add(lblStatus);
            pnlSearch.Controls.Add(cmbStatus);
            pnlSearch.Controls.Add(chkLowStock);
            pnlSearch.Controls.Add(chkExpiringSoon);
            pnlSearch.Controls.Add(chkFlaggedForReview);
            pnlSearch.Controls.Add(btnApplyFilters);
            pnlSearch.Controls.Add(btnClearFilters);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Margin = new Padding(3, 4, 3, 4);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(23, 27, 23, 27);
            pnlSearch.Size = new Size(1120, 133);
            pnlSearch.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.Location = new Point(23, 20);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(65, 23);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(91, 16);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name, code, or barcode...";
            txtSearch.Size = new Size(285, 30);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 120, 212);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(389, 16);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(91, 33);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnAdvancedSearch
            // 
            btnAdvancedSearch.BackColor = Color.FromArgb(108, 117, 125);
            btnAdvancedSearch.FlatStyle = FlatStyle.Flat;
            btnAdvancedSearch.Font = new Font("Segoe UI", 9F);
            btnAdvancedSearch.ForeColor = Color.White;
            btnAdvancedSearch.Location = new Point(491, 16);
            btnAdvancedSearch.Margin = new Padding(3, 4, 3, 4);
            btnAdvancedSearch.Name = "btnAdvancedSearch";
            btnAdvancedSearch.Size = new Size(114, 33);
            btnAdvancedSearch.TabIndex = 3;
            btnAdvancedSearch.Text = "Advanced";
            btnAdvancedSearch.UseVisualStyleBackColor = false;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.Location = new Point(23, 67);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(83, 23);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(103, 63);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(137, 31);
            cmbCategory.TabIndex = 5;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI", 10F);
            lblSupplier.Location = new Point(263, 67);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(76, 23);
            lblSupplier.TabIndex = 6;
            lblSupplier.Text = "Supplier:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Font = new Font("Segoe UI", 10F);
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(343, 63);
            cmbSupplier.Margin = new Padding(3, 4, 3, 4);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(137, 31);
            cmbSupplier.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(503, 67);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 23);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "All", "Active", "Inactive" });
            cmbStatus.Location = new Point(571, 63);
            cmbStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(91, 31);
            cmbStatus.TabIndex = 9;
            // 
            // chkLowStock
            // 
            chkLowStock.AutoSize = true;
            chkLowStock.Font = new Font("Segoe UI", 9F);
            chkLowStock.Location = new Point(686, 67);
            chkLowStock.Margin = new Padding(3, 4, 3, 4);
            chkLowStock.Name = "chkLowStock";
            chkLowStock.Size = new Size(98, 24);
            chkLowStock.TabIndex = 10;
            chkLowStock.Text = "Low Stock";
            chkLowStock.UseVisualStyleBackColor = true;
            // 
            // chkExpiringSoon
            // 
            chkExpiringSoon.AutoSize = true;
            chkExpiringSoon.Font = new Font("Segoe UI", 9F);
            chkExpiringSoon.Location = new Point(789, 67);
            chkExpiringSoon.Margin = new Padding(3, 4, 3, 4);
            chkExpiringSoon.Name = "chkExpiringSoon";
            chkExpiringSoon.Size = new Size(123, 24);
            chkExpiringSoon.TabIndex = 11;
            chkExpiringSoon.Text = "Expiring Soon";
            chkExpiringSoon.UseVisualStyleBackColor = true;
            // 
            // chkFlaggedForReview
            // 
            chkFlaggedForReview.AutoSize = true;
            chkFlaggedForReview.Font = new Font("Segoe UI", 9F);
            chkFlaggedForReview.Location = new Point(921, 67);
            chkFlaggedForReview.Margin = new Padding(3, 4, 3, 4);
            chkFlaggedForReview.Name = "chkFlaggedForReview";
            chkFlaggedForReview.Size = new Size(159, 24);
            chkFlaggedForReview.TabIndex = 12;
            chkFlaggedForReview.Text = "Flagged for Review";
            chkFlaggedForReview.UseVisualStyleBackColor = true;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.BackColor = Color.FromArgb(40, 167, 69);
            btnApplyFilters.FlatStyle = FlatStyle.Flat;
            btnApplyFilters.Font = new Font("Segoe UI", 9F);
            btnApplyFilters.ForeColor = Color.White;
            btnApplyFilters.Location = new Point(23, 100);
            btnApplyFilters.Margin = new Padding(3, 4, 3, 4);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(114, 33);
            btnApplyFilters.TabIndex = 13;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = false;
            // 
            // btnClearFilters
            // 
            btnClearFilters.BackColor = Color.FromArgb(108, 117, 125);
            btnClearFilters.FlatStyle = FlatStyle.Flat;
            btnClearFilters.Font = new Font("Segoe UI", 9F);
            btnClearFilters.ForeColor = Color.White;
            btnClearFilters.Location = new Point(149, 100);
            btnClearFilters.Margin = new Padding(3, 4, 3, 4);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(114, 33);
            btnClearFilters.TabIndex = 14;
            btnClearFilters.Text = "Clear Filters";
            btnClearFilters.UseVisualStyleBackColor = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(245, 245, 245);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnSaveAndNew);
            pnlFooter.Controls.Add(btnReset);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnDelete);
            pnlFooter.Controls.Add(btnDuplicate);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 960);
            pnlFooter.Margin = new Padding(3, 4, 3, 4);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(23, 27, 23, 27);
            pnlFooter.Size = new Size(1371, 80);
            pnlFooter.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(26, 20);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(169, 47);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnSaveAndNew
            // 
            btnSaveAndNew.BackColor = Color.FromArgb(0, 120, 212);
            btnSaveAndNew.FlatStyle = FlatStyle.Flat;
            btnSaveAndNew.Font = new Font("Segoe UI", 10F);
            btnSaveAndNew.ForeColor = Color.White;
            btnSaveAndNew.Location = new Point(258, 20);
            btnSaveAndNew.Margin = new Padding(3, 4, 3, 4);
            btnSaveAndNew.Name = "btnSaveAndNew";
            btnSaveAndNew.Size = new Size(168, 47);
            btnSaveAndNew.TabIndex = 1;
            btnSaveAndNew.Text = "💾 Save & New";
            btnSaveAndNew.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(108, 117, 125);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(492, 20);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(168, 47);
            btnReset.TabIndex = 2;
            btnReset.Text = "🔄 Reset";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(725, 20);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(164, 47);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "❌ Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(962, 20);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(163, 47);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "🗑️ Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnDuplicate
            // 
            btnDuplicate.BackColor = Color.FromArgb(255, 193, 7);
            btnDuplicate.FlatStyle = FlatStyle.Flat;
            btnDuplicate.Font = new Font("Segoe UI", 10F);
            btnDuplicate.ForeColor = Color.White;
            btnDuplicate.Location = new Point(1191, 20);
            btnDuplicate.Margin = new Padding(3, 4, 3, 4);
            btnDuplicate.Name = "btnDuplicate";
            btnDuplicate.Size = new Size(153, 47);
            btnDuplicate.TabIndex = 5;
            btnDuplicate.Text = "📋 Duplicate";
            btnDuplicate.UseVisualStyleBackColor = false;
            // 
            // pnlMessage
            // 
            pnlMessage.BackColor = Color.FromArgb(243, 249, 253);
            pnlMessage.BorderStyle = BorderStyle.FixedSingle;
            pnlMessage.Controls.Add(picMessageIcon);
            pnlMessage.Controls.Add(lblMessage);
            pnlMessage.Location = new Point(327, 113);
            pnlMessage.Margin = new Padding(3, 4, 3, 4);
            pnlMessage.Name = "pnlMessage";
            pnlMessage.Size = new Size(571, 39);
            pnlMessage.TabIndex = 5;
            pnlMessage.Visible = false;
            // 
            // picMessageIcon
            // 
            picMessageIcon.Location = new Point(6, 7);
            picMessageIcon.Margin = new Padding(3, 4, 3, 4);
            picMessageIcon.Name = "picMessageIcon";
            picMessageIcon.Size = new Size(23, 27);
            picMessageIcon.TabIndex = 0;
            picMessageIcon.TabStop = false;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 9F);
            lblMessage.Location = new Point(34, 11);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 20);
            lblMessage.TabIndex = 1;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(627, 20);
            progressBar.Margin = new Padding(3, 4, 3, 4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(229, 27);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 6;
            progressBar.Visible = false;
            // 
            // frmInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 1040);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmInventory";
            StartPosition = FormStartPosition.CenterScreen;
            // The content is ~1040px tall; on a typical laptop screen (e.g. 1536x816) the un-maximized
            // window ran off the bottom, putting the footer out of reach. Maximize so the whole frame
            // sits on screen; pnlMainContent scrolls (below) if the content is taller than the viewport.
            WindowState = FormWindowState.Maximized;
            Text = "Inventory and Sales Management System";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlMainContent.ResumeLayout(false);
            pnlProductDetails.ResumeLayout(false);
            tabProductDetails.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlProductList.ResumeLayout(false);
            pnlProductList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPageSize).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlMessage.ResumeLayout(false);
            pnlMessage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMessageIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileNewProduct;
        private System.Windows.Forms.ToolStripMenuItem menuFileImport;
        private System.Windows.Forms.ToolStripMenuItem menuFileExport;
        private System.Windows.Forms.ToolStripSeparator menuFileSep1;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuEditUndo;
        private System.Windows.Forms.ToolStripMenuItem menuEditRedo;
        private System.Windows.Forms.ToolStripSeparator menuEditSep1;
        private System.Windows.Forms.ToolStripMenuItem menuEditFind;
        private System.Windows.Forms.ToolStripSeparator menuEditSep2;
        private System.Windows.Forms.ToolStripMenuItem menuEditDelete;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuViewRefresh;
        private System.Windows.Forms.ToolStripSeparator menuViewSep1;
        private System.Windows.Forms.ToolStripMenuItem menuViewFullScreen;
        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuToolsBarcode;
        private System.Windows.Forms.ToolStripMenuItem menuToolsBatch;
        private System.Windows.Forms.ToolStripSeparator menuToolsSep1;
        private System.Windows.Forms.ToolStripMenuItem menuToolsSettings;
        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.ToolStripMenuItem menuReportsInventory;
        private System.Windows.Forms.ToolStripMenuItem menuReportsStock;
        private System.Windows.Forms.ToolStripMenuItem menuReportsExpiry;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnSidebarProducts;
        private System.Windows.Forms.Button btnSidebarCategories;
        private System.Windows.Forms.Button btnSidebarSuppliers;
        private System.Windows.Forms.Button btnSidebarBatches;
        private System.Windows.Forms.Button btnSidebarReports;
        private System.Windows.Forms.Button btnSidebarSettings;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAdvancedSearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.CheckBox chkLowStock;
        private System.Windows.Forms.CheckBox chkExpiringSoon;
        private System.Windows.Forms.CheckBox chkFlaggedForReview;
        private System.Windows.Forms.Button btnApplyFilters;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Panel pnlProductList;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel pnlPagination;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.NumericUpDown numPageSize;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnBulkImport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrintBarcodes;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlProductDetails;
        private System.Windows.Forms.TabControl tabProductDetails;
        private System.Windows.Forms.TabPage tabGeneral;
        private System.Windows.Forms.TabPage tabPricing;
        private System.Windows.Forms.TabPage tabBarcode;
        private System.Windows.Forms.TabPage tabBatch;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.TabPage tabBulkOps;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaveAndNew;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDuplicate;
        private System.Windows.Forms.Panel pnlMessage;
        private System.Windows.Forms.PictureBox picMessageIcon;
        private System.Windows.Forms.Label lblMessage;
        // Bulk Operations Controls
        private System.Windows.Forms.Panel pnlBulkImport;
        private System.Windows.Forms.Panel pnlBulkExport;
        private System.Windows.Forms.Panel pnlBulkUpdate;
        private System.Windows.Forms.Panel pnlBulkDelete;
        private System.Windows.Forms.Label lblBulkImportTitle;
        private System.Windows.Forms.Button btnImportFromFile;
        private System.Windows.Forms.DataGridView dgvImportHistory;
        private System.Windows.Forms.Button btnViewImportLog;
        private System.Windows.Forms.Button btnReimport;
        private System.Windows.Forms.Label lblBulkExportTitle;
        private System.Windows.Forms.Label lblExportFormat;
        private System.Windows.Forms.ComboBox cmbExportFormat;
        private System.Windows.Forms.CheckBox chkIncludeInactive;
        private System.Windows.Forms.CheckBox chkIncludePricing;
        private System.Windows.Forms.CheckBox chkIncludeBatches;
        private System.Windows.Forms.Button btnBulkExport;
        private System.Windows.Forms.Label lblBulkUpdateTitle;
        private System.Windows.Forms.Label lblUpdateField;
        private System.Windows.Forms.ComboBox cmbUpdateField;
        private System.Windows.Forms.Label lblNewValue;
        private System.Windows.Forms.TextBox txtNewValue;
        private System.Windows.Forms.DataGridView dgvProductsToUpdate;
        private System.Windows.Forms.Button btnApplyBulkUpdate;
        private System.Windows.Forms.Label lblBulkDeleteTitle;
        private System.Windows.Forms.DataGridView dgvProductsToDelete;
        private System.Windows.Forms.Label lblDeleteReason;
        private System.Windows.Forms.TextBox txtDeleteReason;
        private System.Windows.Forms.Button btnBulkDelete;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}