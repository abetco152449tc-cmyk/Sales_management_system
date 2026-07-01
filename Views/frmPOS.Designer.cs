namespace InventoryAndSalesManagementSystem
{
    partial class frmPOS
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitContainerMain = new SplitContainer();
            pnlLeft = new Panel();
            pnlProducts = new Panel();
            pnlCardPayment = new Panel();
            lblCardReference = new Label();
            txtCardReference = new TextBox();
            lblCardLastFour = new Label();
            txtCardLastFour = new TextBox();
            lblProducts = new Label();
            grpDisplayMode = new GroupBox();
            rbTileView = new RadioButton();
            rbListView = new RadioButton();
            dgvProductTiles = new DataGridView();
            colProductName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            pnlSearch = new Panel();
            txtBarcodeSearch = new TextBox();
            btnSearch = new Button();
            btnScanBarcode = new Button();
            btnClearSearch = new Button();
            grpSearchMode = new GroupBox();
            rbName = new RadioButton();
            rbBarcode = new RadioButton();
            rbCode = new RadioButton();
            pnlFilters = new Panel();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            btnApplyFilters = new Button();
            btnResetFilters = new Button();
            lblStockAlert = new Label();
            pnlRecentlySold = new Panel();
            lblRecentlySold = new Label();
            lstRecentlySold = new ListBox();
            pnlPagination = new Panel();
            btnPrevPage = new Button();
            lblPage = new Label();
            btnNextPage = new Button();
            pnlRight = new Panel();
            pnlRightScroll = new Panel();
            pnlRightContent = new Panel();
            pnlActions = new Panel();
            pnlCashPayment = new Panel();
            lblAmountReceived = new Label();
            numAmountReceived = new NumericUpDown();
            lblChange = new Label();
            btnQuick20 = new Button();
            btnQuick50 = new Button();
            btnQuick100 = new Button();
            btnSuspendSale = new Button();
            btnQuickAdd = new Button();
            btnSuspendedSales = new Button();
            btnRefund = new Button();
            btnProcessSale = new Button();
            pnlPayment = new Panel();
            pnlMoMoPayment = new Panel();
            lblMoMoReference = new Label();
            txtMoMoReference = new TextBox();
            lblMoMoProvider = new Label();
            cmbMoMoProvider = new ComboBox();
            btnVerifyMoMo = new Button();
            grpPaymentMethod = new GroupBox();
            rbCash = new RadioButton();
            rbMobileMoney = new RadioButton();
            rbCard = new RadioButton();
            lblPaymentMethod = new Label();
            pnlCartSummary = new Panel();
            lblSubtotal = new Label();
            lblDiscountAmount = new Label();
            lblTax = new Label();
            lblTotal = new Label();
            dgvCart = new DataGridView();
            colCartProduct = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            colCartQty = new DataGridViewTextBoxColumn();
            colCartSubtotal = new DataGridViewTextBoxColumn();
            colCartRemove = new DataGridViewButtonColumn();
            pnlCartHeader = new Panel();
            lblCartTitle = new Label();
            lblItemCount = new Label();
            btnClearCart = new Button();
            pnlRightNav = new Panel();
            btnRightNavDown = new Button();
            btnRightNavUp = new Button();
            progressBar = new ProgressBar();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlProducts.SuspendLayout();
            pnlCardPayment.SuspendLayout();
            grpDisplayMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductTiles).BeginInit();
            pnlSearch.SuspendLayout();
            grpSearchMode.SuspendLayout();
            pnlFilters.SuspendLayout();
            pnlRecentlySold.SuspendLayout();
            pnlPagination.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlRightScroll.SuspendLayout();
            pnlRightContent.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlCashPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmountReceived).BeginInit();
            pnlPayment.SuspendLayout();
            pnlMoMoPayment.SuspendLayout();
            grpPaymentMethod.SuspendLayout();
            pnlCartSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartHeader.SuspendLayout();
            pnlRightNav.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainerMain
            // 
            splitContainerMain.Dock = DockStyle.Fill;
            splitContainerMain.Location = new Point(0, 0);
            splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(pnlLeft);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(pnlRight);
            splitContainerMain.Size = new Size(1870, 800);
            splitContainerMain.SplitterDistance = 1457;
            splitContainerMain.SplitterWidth = 8;
            splitContainerMain.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(pnlProducts);
            pnlLeft.Controls.Add(pnlSearch);
            pnlLeft.Controls.Add(pnlFilters);
            pnlLeft.Controls.Add(lblStockAlert);
            pnlLeft.Controls.Add(pnlRecentlySold);
            pnlLeft.Controls.Add(pnlPagination);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(1457, 800);
            pnlLeft.TabIndex = 0;
            // 
            // pnlProducts
            // 
            pnlProducts.Controls.Add(lblProducts);
            pnlProducts.Controls.Add(dgvProductTiles);
            pnlProducts.Dock = DockStyle.Fill;
            pnlProducts.Location = new Point(0, 154);
            pnlProducts.Name = "pnlProducts";
            pnlProducts.Size = new Size(1457, 486);
            pnlProducts.TabIndex = 2;
            // 
            // pnlCardPayment
            // 
            pnlCardPayment.Controls.Add(lblCardReference);
            pnlCardPayment.Controls.Add(txtCardReference);
            pnlCardPayment.Controls.Add(lblCardLastFour);
            pnlCardPayment.Controls.Add(txtCardLastFour);
            pnlCardPayment.Location = new Point(3, 117);
            pnlCardPayment.Name = "pnlCardPayment";
            pnlCardPayment.Size = new Size(500, 86);
            pnlCardPayment.TabIndex = 4;
            pnlCardPayment.Visible = false;
            // 
            // lblCardReference
            // 
            lblCardReference.Location = new Point(10, 15);
            lblCardReference.Name = "lblCardReference";
            lblCardReference.Size = new Size(100, 20);
            lblCardReference.TabIndex = 0;
            lblCardReference.Text = "Card Reference:";
            // 
            // txtCardReference
            // 
            txtCardReference.Location = new Point(120, 12);
            txtCardReference.Name = "txtCardReference";
            txtCardReference.Size = new Size(150, 27);
            txtCardReference.TabIndex = 1;
            // 
            // lblCardLastFour
            // 
            lblCardLastFour.Location = new Point(10, 45);
            lblCardLastFour.Name = "lblCardLastFour";
            lblCardLastFour.Size = new Size(100, 20);
            lblCardLastFour.TabIndex = 2;
            lblCardLastFour.Text = "Last 4 Digits:";
            // 
            // txtCardLastFour
            // 
            txtCardLastFour.Location = new Point(120, 42);
            txtCardLastFour.Name = "txtCardLastFour";
            txtCardLastFour.Size = new Size(80, 27);
            txtCardLastFour.TabIndex = 3;
            // 
            // lblProducts
            // 
            lblProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProducts.Location = new Point(10, 10);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(100, 20);
            lblProducts.TabIndex = 0;
            lblProducts.Text = "Products";
            // 
            // grpDisplayMode
            // 
            grpDisplayMode.Controls.Add(rbTileView);
            grpDisplayMode.Controls.Add(rbListView);
            grpDisplayMode.Location = new Point(402, 33);
            grpDisplayMode.Name = "grpDisplayMode";
            grpDisplayMode.Size = new Size(200, 54);
            grpDisplayMode.TabIndex = 1;
            grpDisplayMode.TabStop = false;
            grpDisplayMode.Text = "Display";
            // 
            // rbTileView
            // 
            rbTileView.Checked = true;
            rbTileView.Location = new Point(10, 29);
            rbTileView.Name = "rbTileView";
            rbTileView.Size = new Size(60, 20);
            rbTileView.TabIndex = 0;
            rbTileView.TabStop = true;
            rbTileView.Text = "Tiles";
            // 
            // rbListView
            // 
            rbListView.Location = new Point(80, 29);
            rbListView.Name = "rbListView";
            rbListView.Size = new Size(60, 20);
            rbListView.TabIndex = 1;
            rbListView.Text = "List";
            // 
            // dgvProductTiles
            // 
            dgvProductTiles.AllowUserToAddRows = false;
            dgvProductTiles.AllowUserToDeleteRows = false;
            dgvProductTiles.ColumnHeadersHeight = 29;
            dgvProductTiles.Columns.AddRange(new DataGridViewColumn[] { colProductName, colPrice, colStock, colCategory });
            dgvProductTiles.Dock = DockStyle.Fill;
            dgvProductTiles.Location = new Point(0, 0);
            dgvProductTiles.MultiSelect = false;
            dgvProductTiles.Name = "dgvProductTiles";
            dgvProductTiles.ReadOnly = true;
            dgvProductTiles.RowHeadersWidth = 51;
            dgvProductTiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductTiles.Size = new Size(1457, 486);
            dgvProductTiles.TabIndex = 2;
            // 
            // colProductName
            // 
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 6;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 200;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 80;
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            colStock.Width = 80;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 120;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(txtBarcodeSearch);
            pnlSearch.Controls.Add(grpDisplayMode);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnScanBarcode);
            pnlSearch.Controls.Add(btnClearSearch);
            pnlSearch.Controls.Add(grpSearchMode);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 64);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1457, 90);
            pnlSearch.TabIndex = 0;
            // 
            // txtBarcodeSearch
            // 
            txtBarcodeSearch.Location = new Point(10, 10);
            txtBarcodeSearch.Name = "txtBarcodeSearch";
            txtBarcodeSearch.PlaceholderText = "Search products...";
            txtBarcodeSearch.Size = new Size(300, 27);
            txtBarcodeSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(316, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 25);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            // 
            // btnScanBarcode
            // 
            btnScanBarcode.Location = new Point(406, 10);
            btnScanBarcode.Name = "btnScanBarcode";
            btnScanBarcode.Size = new Size(86, 25);
            btnScanBarcode.TabIndex = 2;
            btnScanBarcode.Text = "Scan Barcode";
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(504, 10);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(80, 25);
            btnClearSearch.TabIndex = 3;
            btnClearSearch.Text = "Clear";
            // 
            // grpSearchMode
            // 
            grpSearchMode.Controls.Add(rbName);
            grpSearchMode.Controls.Add(rbBarcode);
            grpSearchMode.Controls.Add(rbCode);
            grpSearchMode.Location = new Point(10, 45);
            grpSearchMode.Name = "grpSearchMode";
            grpSearchMode.Size = new Size(375, 40);
            grpSearchMode.TabIndex = 4;
            grpSearchMode.TabStop = false;
            grpSearchMode.Text = "Search Mode";
            // 
            // rbName
            // 
            rbName.Checked = true;
            rbName.Location = new Point(10, 15);
            rbName.Name = "rbName";
            rbName.Size = new Size(74, 20);
            rbName.TabIndex = 0;
            rbName.TabStop = true;
            rbName.Text = "Name";
            // 
            // rbBarcode
            // 
            rbBarcode.Location = new Point(119, 15);
            rbBarcode.Name = "rbBarcode";
            rbBarcode.Size = new Size(117, 20);
            rbBarcode.TabIndex = 1;
            rbBarcode.Text = "Barcode";
            // 
            // rbCode
            // 
            rbCode.Location = new Point(238, 15);
            rbCode.Name = "rbCode";
            rbCode.Size = new Size(87, 25);
            rbCode.TabIndex = 2;
            rbCode.Text = "Code";
            // 
            // pnlFilters
            // 
            pnlFilters.Controls.Add(lblCategory);
            pnlFilters.Controls.Add(cmbCategory);
            pnlFilters.Controls.Add(lblSupplier);
            pnlFilters.Controls.Add(cmbSupplier);
            pnlFilters.Controls.Add(btnApplyFilters);
            pnlFilters.Controls.Add(btnResetFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 24);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(1457, 40);
            pnlFilters.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(10, 10);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(60, 20);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(80, 8);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(120, 28);
            cmbCategory.TabIndex = 1;
            // 
            // lblSupplier
            // 
            lblSupplier.Location = new Point(220, 10);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(60, 20);
            lblSupplier.TabIndex = 2;
            lblSupplier.Text = "Supplier:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Location = new Point(286, 8);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(120, 28);
            cmbSupplier.TabIndex = 3;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.Location = new Point(420, 8);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(80, 25);
            btnApplyFilters.TabIndex = 4;
            btnApplyFilters.Text = "Apply";
            // 
            // btnResetFilters
            // 
            btnResetFilters.Location = new Point(510, 8);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(80, 25);
            btnResetFilters.TabIndex = 5;
            btnResetFilters.Text = "Reset";
            // 
            // lblStockAlert
            // 
            lblStockAlert.Dock = DockStyle.Top;
            lblStockAlert.ForeColor = Color.Red;
            lblStockAlert.Location = new Point(0, 0);
            lblStockAlert.Name = "lblStockAlert";
            lblStockAlert.Padding = new Padding(10, 4, 0, 0);
            lblStockAlert.Size = new Size(1457, 24);
            lblStockAlert.TabIndex = 5;
            lblStockAlert.Visible = false;
            // 
            // pnlRecentlySold
            // 
            pnlRecentlySold.Controls.Add(lblRecentlySold);
            pnlRecentlySold.Controls.Add(lstRecentlySold);
            pnlRecentlySold.Dock = DockStyle.Bottom;
            pnlRecentlySold.Location = new Point(0, 640);
            pnlRecentlySold.Name = "pnlRecentlySold";
            pnlRecentlySold.Size = new Size(1457, 120);
            pnlRecentlySold.TabIndex = 4;
            // 
            // lblRecentlySold
            // 
            lblRecentlySold.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecentlySold.Location = new Point(10, 5);
            lblRecentlySold.Name = "lblRecentlySold";
            lblRecentlySold.Size = new Size(120, 20);
            lblRecentlySold.TabIndex = 0;
            lblRecentlySold.Text = "Recently Sold";
            // 
            // lstRecentlySold
            // 
            lstRecentlySold.Location = new Point(10, 25);
            lstRecentlySold.Name = "lstRecentlySold";
            lstRecentlySold.Size = new Size(800, 84);
            lstRecentlySold.TabIndex = 1;
            // 
            // pnlPagination
            // 
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Controls.Add(lblPage);
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.Location = new Point(0, 760);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Size = new Size(1457, 40);
            pnlPagination.TabIndex = 3;
            // 
            // btnPrevPage
            // 
            btnPrevPage.Location = new Point(10, 8);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(60, 25);
            btnPrevPage.TabIndex = 0;
            btnPrevPage.Text = "Prev";
            // 
            // lblPage
            // 
            lblPage.Location = new Point(80, 12);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(100, 20);
            lblPage.TabIndex = 1;
            lblPage.Text = "Page 1 of 1";
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(190, 8);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(60, 25);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Next";
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlRightScroll);
            pnlRight.Controls.Add(pnlRightNav);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(0, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(405, 800);
            pnlRight.TabIndex = 0;
            // 
            // pnlRightScroll
            // 
            pnlRightScroll.AutoScroll = true;
            pnlRightScroll.Controls.Add(pnlRightContent);
            pnlRightScroll.Dock = DockStyle.Fill;
            pnlRightScroll.Location = new Point(0, 36);
            pnlRightScroll.Name = "pnlRightScroll";
            pnlRightScroll.Size = new Size(405, 764);
            pnlRightScroll.TabIndex = 0;
            // 
            // pnlRightContent
            // 
            pnlRightContent.AutoSize = true;
            pnlRightContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRightContent.Controls.Add(pnlActions);
            pnlRightContent.Controls.Add(pnlPayment);
            pnlRightContent.Controls.Add(pnlCartSummary);
            pnlRightContent.Controls.Add(dgvCart);
            pnlRightContent.Controls.Add(pnlCartHeader);
            pnlRightContent.Dock = DockStyle.Top;
            pnlRightContent.Location = new Point(0, 0);
            pnlRightContent.Name = "pnlRightContent";
            pnlRightContent.Size = new Size(384, 863);
            pnlRightContent.TabIndex = 0;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(pnlCashPayment);
            pnlActions.Controls.Add(btnSuspendSale);
            pnlActions.Controls.Add(btnQuickAdd);
            pnlActions.Controls.Add(btnSuspendedSales);
            pnlActions.Controls.Add(btnRefund);
            pnlActions.Controls.Add(btnProcessSale);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 605);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(384, 258);
            pnlActions.TabIndex = 4;
            // 
            // pnlCashPayment
            // 
            pnlCashPayment.Controls.Add(pnlMoMoPayment);
            pnlCashPayment.Controls.Add(lblAmountReceived);
            pnlCashPayment.Controls.Add(numAmountReceived);
            pnlCashPayment.Controls.Add(lblChange);
            pnlCashPayment.Controls.Add(btnQuick20);
            pnlCashPayment.Controls.Add(btnQuick50);
            pnlCashPayment.Controls.Add(btnQuick100);
            pnlCashPayment.Location = new Point(3, 0);
            pnlCashPayment.Name = "pnlCashPayment";
            pnlCashPayment.Size = new Size(505, 106);
            pnlCashPayment.TabIndex = 2;
            // 
            // lblAmountReceived
            // 
            lblAmountReceived.Location = new Point(10, 15);
            lblAmountReceived.Name = "lblAmountReceived";
            lblAmountReceived.Size = new Size(100, 20);
            lblAmountReceived.TabIndex = 0;
            lblAmountReceived.Text = "Amount Received:";
            // 
            // numAmountReceived
            // 
            numAmountReceived.DecimalPlaces = 2;
            numAmountReceived.Location = new Point(120, 12);
            numAmountReceived.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAmountReceived.Name = "numAmountReceived";
            numAmountReceived.Size = new Size(100, 27);
            numAmountReceived.TabIndex = 1;
            // 
            // lblChange
            // 
            lblChange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChange.Location = new Point(240, 15);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(100, 20);
            lblChange.TabIndex = 2;
            lblChange.Text = "Change: ₵0.00";
            // 
            // btnQuick20
            // 
            btnQuick20.Location = new Point(10, 45);
            btnQuick20.Name = "btnQuick20";
            btnQuick20.Size = new Size(50, 25);
            btnQuick20.TabIndex = 3;
            btnQuick20.Text = "₵20";
            // 
            // btnQuick50
            // 
            btnQuick50.Location = new Point(70, 45);
            btnQuick50.Name = "btnQuick50";
            btnQuick50.Size = new Size(50, 25);
            btnQuick50.TabIndex = 4;
            btnQuick50.Text = "₵50";
            // 
            // btnQuick100
            // 
            btnQuick100.Location = new Point(130, 45);
            btnQuick100.Name = "btnQuick100";
            btnQuick100.Size = new Size(50, 25);
            btnQuick100.TabIndex = 5;
            btnQuick100.Text = "₵100";
            // 
            // btnSuspendSale
            // 
            btnSuspendSale.Location = new Point(10, 112);
            btnSuspendSale.Name = "btnSuspendSale";
            btnSuspendSale.Size = new Size(80, 30);
            btnSuspendSale.TabIndex = 0;
            btnSuspendSale.Text = "Suspend";
            // 
            // btnQuickAdd
            // 
            btnQuickAdd.Location = new Point(100, 113);
            btnQuickAdd.Name = "btnQuickAdd";
            btnQuickAdd.Size = new Size(80, 30);
            btnQuickAdd.TabIndex = 1;
            btnQuickAdd.Text = "Quick Add";
            // 
            // btnSuspendedSales
            // 
            btnSuspendedSales.Location = new Point(190, 113);
            btnSuspendedSales.Name = "btnSuspendedSales";
            btnSuspendedSales.Size = new Size(100, 30);
            btnSuspendedSales.TabIndex = 2;
            btnSuspendedSales.Text = "Suspended";
            // 
            // btnRefund
            // 
            btnRefund.Location = new Point(300, 113);
            btnRefund.Name = "btnRefund";
            btnRefund.Size = new Size(80, 30);
            btnRefund.TabIndex = 3;
            btnRefund.Text = "Refund";
            // 
            // btnProcessSale
            // 
            btnProcessSale.BackColor = Color.Green;
            btnProcessSale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnProcessSale.ForeColor = Color.White;
            btnProcessSale.Location = new Point(400, 15);
            btnProcessSale.Name = "btnProcessSale";
            btnProcessSale.Size = new Size(120, 30);
            btnProcessSale.TabIndex = 4;
            btnProcessSale.Text = "Process Sale";
            btnProcessSale.UseVisualStyleBackColor = false;
            // 
            // pnlPayment
            // 
            pnlPayment.Controls.Add(pnlCardPayment);
            pnlPayment.Controls.Add(grpPaymentMethod);
            pnlPayment.Controls.Add(lblPaymentMethod);
            pnlPayment.Dock = DockStyle.Top;
            pnlPayment.Location = new Point(0, 399);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(384, 206);
            pnlPayment.TabIndex = 3;
            // 
            // pnlMoMoPayment
            // 
            pnlMoMoPayment.Controls.Add(lblMoMoReference);
            pnlMoMoPayment.Controls.Add(txtMoMoReference);
            pnlMoMoPayment.Controls.Add(lblMoMoProvider);
            pnlMoMoPayment.Controls.Add(cmbMoMoProvider);
            pnlMoMoPayment.Controls.Add(btnVerifyMoMo);
            pnlMoMoPayment.Location = new Point(230, 38);
            pnlMoMoPayment.Name = "pnlMoMoPayment";
            pnlMoMoPayment.Size = new Size(172, 46);
            pnlMoMoPayment.TabIndex = 3;
            pnlMoMoPayment.Visible = false;
            // 
            // lblMoMoReference
            // 
            lblMoMoReference.Location = new Point(10, 56);
            lblMoMoReference.Name = "lblMoMoReference";
            lblMoMoReference.Size = new Size(100, 20);
            lblMoMoReference.TabIndex = 0;
            lblMoMoReference.Text = "MoMo Reference:";
            // 
            // txtMoMoReference
            // 
            txtMoMoReference.Location = new Point(120, 53);
            txtMoMoReference.Name = "txtMoMoReference";
            txtMoMoReference.Size = new Size(150, 27);
            txtMoMoReference.TabIndex = 1;
            // 
            // lblMoMoProvider
            // 
            lblMoMoProvider.Location = new Point(10, 86);
            lblMoMoProvider.Name = "lblMoMoProvider";
            lblMoMoProvider.Size = new Size(100, 20);
            lblMoMoProvider.TabIndex = 2;
            lblMoMoProvider.Text = "Provider:";
            // 
            // cmbMoMoProvider
            // 
            cmbMoMoProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoMoProvider.Items.AddRange(new object[] { "MTN", "Vodafone", "AirtelTigo" });
            cmbMoMoProvider.Location = new Point(120, 83);
            cmbMoMoProvider.Name = "cmbMoMoProvider";
            cmbMoMoProvider.Size = new Size(120, 28);
            cmbMoMoProvider.TabIndex = 3;
            // 
            // btnVerifyMoMo
            // 
            btnVerifyMoMo.Location = new Point(250, 83);
            btnVerifyMoMo.Name = "btnVerifyMoMo";
            btnVerifyMoMo.Size = new Size(80, 25);
            btnVerifyMoMo.TabIndex = 4;
            btnVerifyMoMo.Text = "Verify";
            // 
            // grpPaymentMethod
            // 
            grpPaymentMethod.Controls.Add(rbCash);
            grpPaymentMethod.Controls.Add(rbMobileMoney);
            grpPaymentMethod.Controls.Add(rbCard);
            grpPaymentMethod.Location = new Point(0, 33);
            grpPaymentMethod.Name = "grpPaymentMethod";
            grpPaymentMethod.Size = new Size(410, 82);
            grpPaymentMethod.TabIndex = 1;
            grpPaymentMethod.TabStop = false;
            grpPaymentMethod.Text = "Select Payment Method";
            // 
            // rbCash
            // 
            rbCash.Checked = true;
            rbCash.Location = new Point(10, 32);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(80, 20);
            rbCash.TabIndex = 0;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            // 
            // rbMobileMoney
            // 
            rbMobileMoney.Location = new Point(100, 34);
            rbMobileMoney.Name = "rbMobileMoney";
            rbMobileMoney.Size = new Size(100, 20);
            rbMobileMoney.TabIndex = 1;
            rbMobileMoney.Text = "Mobile Money";
            // 
            // rbCard
            // 
            rbCard.Location = new Point(210, 35);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(80, 20);
            rbCard.TabIndex = 2;
            rbCard.Text = "Card";
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaymentMethod.Location = new Point(10, 10);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(100, 20);
            lblPaymentMethod.TabIndex = 0;
            lblPaymentMethod.Text = "Payment Method";
            // 
            // pnlCartSummary
            // 
            pnlCartSummary.Controls.Add(lblSubtotal);
            pnlCartSummary.Controls.Add(lblDiscountAmount);
            pnlCartSummary.Controls.Add(lblTax);
            pnlCartSummary.Controls.Add(lblTotal);
            pnlCartSummary.Dock = DockStyle.Top;
            pnlCartSummary.Location = new Point(0, 286);
            pnlCartSummary.Name = "pnlCartSummary";
            pnlCartSummary.Size = new Size(384, 113);
            pnlCartSummary.TabIndex = 2;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(10, 10);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(200, 20);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal: ₵0.00";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.ForeColor = Color.Red;
            lblDiscountAmount.Location = new Point(10, 30);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(200, 20);
            lblDiscountAmount.TabIndex = 1;
            lblDiscountAmount.Text = "Discount (-): ₵0.00";
            // 
            // lblTax
            // 
            lblTax.Location = new Point(10, 50);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(200, 20);
            lblTax.TabIndex = 2;
            lblTax.Text = "Tax: ₵0.00";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.Blue;
            lblTotal.Location = new Point(10, 70);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(200, 35);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL: ₵0.00";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ColumnHeadersHeight = 29;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartProduct, colCartPrice, colCartQty, colCartSubtotal, colCartRemove });
            dgvCart.Dock = DockStyle.Top;
            dgvCart.Location = new Point(0, 40);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(384, 246);
            dgvCart.TabIndex = 1;
            // 
            // colCartProduct
            // 
            colCartProduct.HeaderText = "Product";
            colCartProduct.MinimumWidth = 6;
            colCartProduct.Name = "colCartProduct";
            colCartProduct.ReadOnly = true;
            colCartProduct.Width = 150;
            // 
            // colCartPrice
            // 
            colCartPrice.HeaderText = "Unit Price";
            colCartPrice.MinimumWidth = 6;
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            colCartPrice.Width = 80;
            // 
            // colCartQty
            // 
            colCartQty.HeaderText = "Qty";
            colCartQty.MinimumWidth = 6;
            colCartQty.Name = "colCartQty";
            colCartQty.ReadOnly = true;
            colCartQty.Width = 60;
            // 
            // colCartSubtotal
            // 
            colCartSubtotal.HeaderText = "Subtotal";
            colCartSubtotal.MinimumWidth = 6;
            colCartSubtotal.Name = "colCartSubtotal";
            colCartSubtotal.ReadOnly = true;
            colCartSubtotal.Width = 80;
            // 
            // colCartRemove
            // 
            colCartRemove.HeaderText = "Remove";
            colCartRemove.MinimumWidth = 6;
            colCartRemove.Name = "colCartRemove";
            colCartRemove.ReadOnly = true;
            colCartRemove.Width = 60;
            // 
            // pnlCartHeader
            // 
            pnlCartHeader.Controls.Add(lblCartTitle);
            pnlCartHeader.Controls.Add(lblItemCount);
            pnlCartHeader.Controls.Add(btnClearCart);
            pnlCartHeader.Dock = DockStyle.Top;
            pnlCartHeader.Location = new Point(0, 0);
            pnlCartHeader.Name = "pnlCartHeader";
            pnlCartHeader.Size = new Size(384, 40);
            pnlCartHeader.TabIndex = 0;
            // 
            // lblCartTitle
            // 
            lblCartTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCartTitle.Location = new Point(10, 10);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(100, 20);
            lblCartTitle.TabIndex = 0;
            lblCartTitle.Text = "Shopping Cart";
            // 
            // lblItemCount
            // 
            lblItemCount.Location = new Point(120, 10);
            lblItemCount.Name = "lblItemCount";
            lblItemCount.Size = new Size(80, 20);
            lblItemCount.TabIndex = 1;
            lblItemCount.Text = "0 items";
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(450, 8);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(80, 25);
            btnClearCart.TabIndex = 2;
            btnClearCart.Text = "Clear Cart";
            // 
            // pnlRightNav
            // 
            pnlRightNav.Controls.Add(btnRightNavDown);
            pnlRightNav.Controls.Add(btnRightNavUp);
            pnlRightNav.Dock = DockStyle.Top;
            pnlRightNav.Location = new Point(0, 0);
            pnlRightNav.Name = "pnlRightNav";
            pnlRightNav.Padding = new Padding(6);
            pnlRightNav.Size = new Size(405, 36);
            pnlRightNav.TabIndex = 1;
            // 
            // btnRightNavDown
            // 
            btnRightNavDown.Dock = DockStyle.Left;
            btnRightNavDown.Location = new Point(86, 6);
            btnRightNavDown.Name = "btnRightNavDown";
            btnRightNavDown.Size = new Size(80, 24);
            btnRightNavDown.TabIndex = 0;
            btnRightNavDown.Text = "▼ Down";
            // 
            // btnRightNavUp
            // 
            btnRightNavUp.Dock = DockStyle.Left;
            btnRightNavUp.Location = new Point(6, 6);
            btnRightNavUp.Name = "btnRightNavUp";
            btnRightNavUp.Size = new Size(80, 24);
            btnRightNavUp.TabIndex = 1;
            btnRightNavUp.Text = "▲ Up";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(10, 10);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(200, 20);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 1;
            progressBar.Visible = false;
            // 
            // frmPOS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1870, 800);
            Controls.Add(splitContainerMain);
            Controls.Add(progressBar);
            Name = "frmPOS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Point of Sale";
            WindowState = FormWindowState.Maximized;
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlProducts.ResumeLayout(false);
            pnlCardPayment.ResumeLayout(false);
            pnlCardPayment.PerformLayout();
            grpDisplayMode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductTiles).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpSearchMode.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlRecentlySold.ResumeLayout(false);
            pnlPagination.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRightScroll.ResumeLayout(false);
            pnlRightScroll.PerformLayout();
            pnlRightContent.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlCashPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numAmountReceived).EndInit();
            pnlPayment.ResumeLayout(false);
            pnlMoMoPayment.ResumeLayout(false);
            pnlMoMoPayment.PerformLayout();
            grpPaymentMethod.ResumeLayout(false);
            pnlCartSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartHeader.ResumeLayout(false);
            pnlRightNav.ResumeLayout(false);
            ResumeLayout(false);
        }

        // Controls
        private SplitContainer splitContainerMain;
        private Panel pnlLeft;
        private Panel pnlSearch;
        private TextBox txtBarcodeSearch;
        private Button btnSearch;
        private Button btnScanBarcode;
        private Button btnClearSearch;
        private GroupBox grpSearchMode;
        private RadioButton rbName;
        private RadioButton rbBarcode;
        private RadioButton rbCode;
        private Panel pnlFilters;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Button btnApplyFilters;
        private Button btnResetFilters;
        private Panel pnlProducts;
        private Label lblProducts;
        private GroupBox grpDisplayMode;
        private RadioButton rbTileView;
        private RadioButton rbListView;
        private DataGridView dgvProductTiles;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colCategory;
        private Panel pnlPagination;
        private Button btnPrevPage;
        private Label lblPage;
        private Button btnNextPage;
        private Panel pnlRecentlySold;
        private Label lblRecentlySold;
        private ListBox lstRecentlySold;
        private Label lblStockAlert;
        private Panel pnlRight;
        private Panel pnlCartHeader;
        private Label lblCartTitle;
        private Label lblItemCount;
        private Button btnClearCart;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colCartProduct;
        private DataGridViewTextBoxColumn colCartPrice;
        private DataGridViewTextBoxColumn colCartQty;
        private DataGridViewTextBoxColumn colCartSubtotal;
        private DataGridViewButtonColumn colCartRemove;
        private Panel pnlCartSummary;
        private Label lblSubtotal;
        private Label lblDiscountAmount;
        private Label lblTax;
        private Label lblTotal;
        private Panel pnlPayment;
        private Label lblPaymentMethod;
        private GroupBox grpPaymentMethod;
        private RadioButton rbCash;
        private RadioButton rbMobileMoney;
        private RadioButton rbCard;
        private Panel pnlCashPayment;
        private Label lblAmountReceived;
        private NumericUpDown numAmountReceived;
        private Label lblChange;
        private Button btnQuick20;
        private Button btnQuick50;
        private Button btnQuick100;
        private Panel pnlMoMoPayment;
        private Label lblMoMoReference;
        private TextBox txtMoMoReference;
        private Label lblMoMoProvider;
        private ComboBox cmbMoMoProvider;
        private Button btnVerifyMoMo;
        private Panel pnlCardPayment;
        private Label lblCardReference;
        private TextBox txtCardReference;
        private Label lblCardLastFour;
        private TextBox txtCardLastFour;
        private Panel pnlActions;
        private Button btnSuspendSale;
        private Button btnQuickAdd;
        private Button btnSuspendedSales;
        private Button btnRefund;
        private Button btnProcessSale;
        private ProgressBar progressBar;
        private System.Windows.Forms.Timer timer;
        private Panel pnlRightNav;
        private Button btnRightNavUp;
        private Button btnRightNavDown;
        private Panel pnlRightScroll;
        private Panel pnlRightContent;
    }
}
