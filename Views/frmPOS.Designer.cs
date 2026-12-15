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
            pnlPosHeader = new Panel();
            lblPosHeading = new Label();
            lblCashierIdentity = new Label();
            splitContainerMain = new SplitContainer();
            pnlLeft = new Panel();
            pnlProducts = new Panel();
            lblProducts = new Label();
            dgvProductTiles = new DataGridView();
            colProductName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            pnlSearch = new Panel();
            txtBarcodeSearch = new TextBox();
            btnSearch = new Button();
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
            pnlRight = new Panel();
            pnlRightScroll = new Panel();
            pnlRightContent = new Panel();
            pnlActions = new Panel();
            btnSuspendSale = new Button();
            btnQuickAdd = new Button();
            btnSuspendedSales = new Button();
            btnRefund = new Button();
            btnProcessSale = new Button();
            pnlPayment = new Panel();
            lblPaymentMethod = new Label();
            grpPaymentMethod = new GroupBox();
            rbCash = new RadioButton();
            rbMobileMoney = new RadioButton();
            rbCard = new RadioButton();
            pnlCashPayment = new Panel();
            lblAmountReceived = new Label();
            numAmountReceived = new NumericUpDown();
            lblChange = new Label();
            btnQuick20 = new Button();
            btnQuick50 = new Button();
            btnQuick100 = new Button();
            pnlMoMoPayment = new Panel();
            lblMoMoReference = new Label();
            txtMoMoReference = new TextBox();
            lblMoMoProvider = new Label();
            cmbMoMoProvider = new ComboBox();
            pnlCardPayment = new Panel();
            lblCardReference = new Label();
            txtCardReference = new TextBox();
            lblCardLastFour = new Label();
            txtCardLastFour = new TextBox();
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
            progressBar = new ProgressBar();
            timer = new System.Windows.Forms.Timer(components);
            pnlPosHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductTiles).BeginInit();
            pnlSearch.SuspendLayout();
            grpSearchMode.SuspendLayout();
            pnlFilters.SuspendLayout();
            pnlRecentlySold.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlRightScroll.SuspendLayout();
            pnlRightContent.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlPayment.SuspendLayout();
            grpPaymentMethod.SuspendLayout();
            pnlCashPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmountReceived).BeginInit();
            pnlMoMoPayment.SuspendLayout();
            pnlCardPayment.SuspendLayout();
            pnlCartSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlPosHeader
            //
            pnlPosHeader.BackColor = Color.FromArgb(15, 118, 110);
            pnlPosHeader.Controls.Add(lblPosHeading);
            pnlPosHeader.Controls.Add(lblCashierIdentity);
            pnlPosHeader.Dock = DockStyle.Top;
            pnlPosHeader.Location = new Point(0, 0);
            pnlPosHeader.Name = "pnlPosHeader";
            pnlPosHeader.Size = new Size(1870, 46);
            pnlPosHeader.TabIndex = 0;
            //
            // lblPosHeading
            //
            lblPosHeading.AutoSize = true;
            lblPosHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPosHeading.ForeColor = Color.White;
            lblPosHeading.Location = new Point(16, 9);
            lblPosHeading.Name = "lblPosHeading";
            lblPosHeading.Size = new Size(160, 30);
            lblPosHeading.TabIndex = 0;
            lblPosHeading.Text = "Point of Sale";
            //
            // lblCashierIdentity
            //
            lblCashierIdentity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCashierIdentity.Font = new Font("Segoe UI", 10F);
            lblCashierIdentity.ForeColor = Color.White;
            lblCashierIdentity.Location = new Point(1450, 12);
            lblCashierIdentity.Name = "lblCashierIdentity";
            lblCashierIdentity.Size = new Size(404, 24);
            lblCashierIdentity.TabIndex = 1;
            lblCashierIdentity.Text = "";
            lblCashierIdentity.TextAlign = ContentAlignment.MiddleRight;
            //
            // splitContainerMain
            //
            splitContainerMain.Dock = DockStyle.Fill;
            // Keep the cart/checkout column a fixed width so it never gets squeezed (the form is
            // designed at 1870 wide but runs maximized — e.g. 1536 on this machine — and a
            // proportional splitter would crush the right panel and clip "Process Sale").
            splitContainerMain.FixedPanel = FixedPanel.Panel2;
            splitContainerMain.Location = new Point(0, 46);
            splitContainerMain.Name = "splitContainerMain";
            splitContainerMain.Panel1MinSize = 300;
            splitContainerMain.Panel2MinSize = 400;
            //
            // splitContainerMain.Panel1
            //
            splitContainerMain.Panel1.Controls.Add(pnlLeft);
            //
            // splitContainerMain.Panel2
            //
            splitContainerMain.Panel2.Controls.Add(pnlRight);
            splitContainerMain.Size = new Size(1870, 754);
            splitContainerMain.SplitterDistance = 1457;
            splitContainerMain.SplitterWidth = 8;
            splitContainerMain.TabIndex = 1;
            //
            // pnlLeft
            //
            pnlLeft.Controls.Add(pnlProducts);
            pnlLeft.Controls.Add(pnlSearch);
            pnlLeft.Controls.Add(pnlFilters);
            pnlLeft.Controls.Add(lblStockAlert);
            pnlLeft.Controls.Add(pnlRecentlySold);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(1457, 754);
            pnlLeft.TabIndex = 0;
            //
            // pnlProducts
            //
            pnlProducts.Controls.Add(dgvProductTiles);
            pnlProducts.Controls.Add(lblProducts);
            pnlProducts.Dock = DockStyle.Fill;
            pnlProducts.Location = new Point(0, 154);
            pnlProducts.Name = "pnlProducts";
            pnlProducts.Padding = new Padding(10, 30, 10, 6);
            pnlProducts.Size = new Size(1457, 480);
            pnlProducts.TabIndex = 2;
            //
            // lblProducts
            //
            lblProducts.Dock = DockStyle.Top;
            lblProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProducts.Location = new Point(10, 6);
            lblProducts.Name = "lblProducts";
            lblProducts.Padding = new Padding(4, 2, 0, 0);
            lblProducts.Size = new Size(1437, 24);
            lblProducts.TabIndex = 0;
            lblProducts.Text = "Products";
            //
            // dgvProductTiles
            //
            dgvProductTiles.AllowUserToAddRows = false;
            dgvProductTiles.AllowUserToDeleteRows = false;
            dgvProductTiles.BackgroundColor = Color.White;
            dgvProductTiles.ColumnHeadersHeight = 29;
            dgvProductTiles.Columns.AddRange(new DataGridViewColumn[] { colProductName, colPrice, colStock, colCategory });
            dgvProductTiles.Dock = DockStyle.Fill;
            dgvProductTiles.Location = new Point(10, 30);
            dgvProductTiles.MultiSelect = false;
            dgvProductTiles.Name = "dgvProductTiles";
            dgvProductTiles.ReadOnly = true;
            dgvProductTiles.RowHeadersWidth = 51;
            dgvProductTiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductTiles.Size = new Size(1437, 444);
            dgvProductTiles.TabIndex = 1;
            //
            // colProductName
            //
            colProductName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 200;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            //
            // colPrice
            //
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 120;
            //
            // colStock
            //
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            colStock.Width = 120;
            //
            // colCategory
            //
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 180;
            //
            // pnlSearch
            //
            pnlSearch.Controls.Add(txtBarcodeSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnClearSearch);
            pnlSearch.Controls.Add(grpSearchMode);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 64);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1457, 90);
            pnlSearch.TabIndex = 1;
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
            btnSearch.Location = new Point(320, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 27);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            //
            // btnClearSearch
            //
            btnClearSearch.Location = new Point(408, 10);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(80, 27);
            btnClearSearch.TabIndex = 2;
            btnClearSearch.Text = "Clear";
            //
            // grpSearchMode
            //
            grpSearchMode.Controls.Add(rbName);
            grpSearchMode.Controls.Add(rbBarcode);
            grpSearchMode.Controls.Add(rbCode);
            grpSearchMode.Location = new Point(10, 44);
            grpSearchMode.Name = "grpSearchMode";
            grpSearchMode.Size = new Size(478, 40);
            grpSearchMode.TabIndex = 3;
            grpSearchMode.TabStop = false;
            grpSearchMode.Text = "Search Mode";
            //
            // rbName
            //
            rbName.Checked = true;
            rbName.Location = new Point(14, 15);
            rbName.Name = "rbName";
            rbName.Size = new Size(90, 20);
            rbName.TabIndex = 0;
            rbName.TabStop = true;
            rbName.Text = "Name";
            //
            // rbBarcode
            //
            rbBarcode.Location = new Point(150, 15);
            rbBarcode.Name = "rbBarcode";
            rbBarcode.Size = new Size(110, 20);
            rbBarcode.TabIndex = 1;
            rbBarcode.Text = "Barcode";
            //
            // rbCode
            //
            rbCode.Location = new Point(300, 15);
            rbCode.Name = "rbCode";
            rbCode.Size = new Size(90, 20);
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
            pnlFilters.TabIndex = 0;
            //
            // lblCategory
            //
            lblCategory.Location = new Point(10, 10);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(70, 22);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Category:";
            //
            // cmbCategory
            //
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(86, 7);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(160, 28);
            cmbCategory.TabIndex = 1;
            //
            // lblSupplier
            //
            lblSupplier.Location = new Point(260, 10);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(66, 22);
            lblSupplier.TabIndex = 2;
            lblSupplier.Text = "Supplier:";
            //
            // cmbSupplier
            //
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Location = new Point(330, 7);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(160, 28);
            cmbSupplier.TabIndex = 3;
            //
            // btnApplyFilters
            //
            btnApplyFilters.Location = new Point(506, 7);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(90, 27);
            btnApplyFilters.TabIndex = 4;
            btnApplyFilters.Text = "Apply";
            //
            // btnResetFilters
            //
            btnResetFilters.Location = new Point(602, 7);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(90, 27);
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
            pnlRecentlySold.Controls.Add(lstRecentlySold);
            pnlRecentlySold.Controls.Add(lblRecentlySold);
            pnlRecentlySold.Dock = DockStyle.Bottom;
            pnlRecentlySold.Location = new Point(0, 634);
            pnlRecentlySold.Name = "pnlRecentlySold";
            pnlRecentlySold.Padding = new Padding(10, 4, 10, 6);
            pnlRecentlySold.Size = new Size(1457, 120);
            pnlRecentlySold.TabIndex = 4;
            //
            // lblRecentlySold
            //
            lblRecentlySold.Dock = DockStyle.Top;
            lblRecentlySold.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecentlySold.Location = new Point(10, 4);
            lblRecentlySold.Name = "lblRecentlySold";
            lblRecentlySold.Size = new Size(1437, 20);
            lblRecentlySold.TabIndex = 0;
            lblRecentlySold.Text = "Recently Sold";
            //
            // lstRecentlySold
            //
            lstRecentlySold.Dock = DockStyle.Fill;
            lstRecentlySold.DrawMode = DrawMode.OwnerDrawFixed;
            lstRecentlySold.ItemHeight = 22;
            lstRecentlySold.Location = new Point(10, 24);
            lstRecentlySold.Name = "lstRecentlySold";
            lstRecentlySold.Size = new Size(1437, 90);
            lstRecentlySold.TabIndex = 1;
            //
            // pnlRight
            //
            pnlRight.Controls.Add(pnlRightScroll);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(0, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(405, 754);
            pnlRight.TabIndex = 0;
            //
            // pnlRightScroll
            //
            pnlRightScroll.AutoScroll = false;
            pnlRightScroll.Controls.Add(pnlRightContent);
            pnlRightScroll.Dock = DockStyle.Fill;
            pnlRightScroll.Location = new Point(0, 0);
            pnlRightScroll.Name = "pnlRightScroll";
            pnlRightScroll.Size = new Size(405, 754);
            pnlRightScroll.TabIndex = 0;
            //
            // pnlRightContent
            //
            // Add order matters: Fill (dgvCart) is added first so it claims the space left over after
            // the header docks Top and the summary/payment/actions dock Bottom. This lets the cart
            // grid grow to fill the column instead of a fixed 306px with dead space beneath it.
            pnlRightContent.Controls.Add(dgvCart);
            pnlRightContent.Controls.Add(pnlCartSummary);
            pnlRightContent.Controls.Add(pnlPayment);
            pnlRightContent.Controls.Add(pnlActions);
            pnlRightContent.Controls.Add(pnlCartHeader);
            pnlRightContent.Dock = DockStyle.Fill;
            pnlRightContent.Location = new Point(0, 0);
            pnlRightContent.Name = "pnlRightContent";
            pnlRightContent.Size = new Size(405, 754);
            pnlRightContent.TabIndex = 0;
            //
            // pnlActions
            //
            pnlActions.Controls.Add(btnSuspendSale);
            pnlActions.Controls.Add(btnQuickAdd);
            pnlActions.Controls.Add(btnSuspendedSales);
            pnlActions.Controls.Add(btnRefund);
            pnlActions.Controls.Add(btnProcessSale);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(0, 655);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(405, 108);
            pnlActions.TabIndex = 4;
            //
            // btnSuspendSale
            //
            btnSuspendSale.Location = new Point(12, 10);
            btnSuspendSale.Name = "btnSuspendSale";
            btnSuspendSale.Size = new Size(84, 32);
            btnSuspendSale.TabIndex = 0;
            btnSuspendSale.Text = "Suspend";
            //
            // btnQuickAdd
            //
            btnQuickAdd.Location = new Point(102, 10);
            btnQuickAdd.Name = "btnQuickAdd";
            btnQuickAdd.Size = new Size(92, 32);
            btnQuickAdd.TabIndex = 1;
            btnQuickAdd.Text = "Quick Add";
            //
            // btnSuspendedSales
            //
            btnSuspendedSales.Location = new Point(200, 10);
            btnSuspendedSales.Name = "btnSuspendedSales";
            btnSuspendedSales.Size = new Size(104, 32);
            btnSuspendedSales.TabIndex = 2;
            btnSuspendedSales.Text = "Suspended";
            //
            // btnRefund
            //
            btnRefund.Location = new Point(310, 10);
            btnRefund.Name = "btnRefund";
            btnRefund.Size = new Size(64, 32);
            btnRefund.TabIndex = 3;
            btnRefund.Text = "Refund";
            //
            // btnProcessSale
            //
            btnProcessSale.BackColor = Color.FromArgb(21, 128, 61);
            btnProcessSale.FlatStyle = FlatStyle.Flat;
            btnProcessSale.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnProcessSale.ForeColor = Color.White;
            btnProcessSale.Location = new Point(12, 50);
            btnProcessSale.Name = "btnProcessSale";
            btnProcessSale.Size = new Size(362, 46);
            btnProcessSale.TabIndex = 4;
            btnProcessSale.Text = "✔  Process Sale";
            btnProcessSale.UseVisualStyleBackColor = false;
            //
            // pnlPayment
            //
            pnlPayment.Controls.Add(lblPaymentMethod);
            pnlPayment.Controls.Add(grpPaymentMethod);
            pnlPayment.Controls.Add(pnlCashPayment);
            pnlPayment.Controls.Add(pnlMoMoPayment);
            pnlPayment.Controls.Add(pnlCardPayment);
            pnlPayment.Dock = DockStyle.Bottom;
            pnlPayment.Location = new Point(0, 459);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(405, 196);
            pnlPayment.TabIndex = 3;
            //
            // lblPaymentMethod
            //
            lblPaymentMethod.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaymentMethod.Location = new Point(12, 8);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(200, 20);
            lblPaymentMethod.TabIndex = 0;
            lblPaymentMethod.Text = "Payment Method";
            //
            // grpPaymentMethod
            //
            grpPaymentMethod.Controls.Add(rbCash);
            grpPaymentMethod.Controls.Add(rbMobileMoney);
            grpPaymentMethod.Controls.Add(rbCard);
            grpPaymentMethod.Location = new Point(12, 32);
            grpPaymentMethod.Name = "grpPaymentMethod";
            grpPaymentMethod.Size = new Size(364, 54);
            grpPaymentMethod.TabIndex = 1;
            grpPaymentMethod.TabStop = false;
            grpPaymentMethod.Text = "Select Payment Method";
            //
            // rbCash
            //
            rbCash.Checked = true;
            rbCash.Location = new Point(12, 22);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(70, 22);
            rbCash.TabIndex = 0;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            //
            // rbMobileMoney
            //
            rbMobileMoney.Location = new Point(90, 22);
            rbMobileMoney.Name = "rbMobileMoney";
            rbMobileMoney.Size = new Size(120, 22);
            rbMobileMoney.TabIndex = 1;
            rbMobileMoney.Text = "Mobile Money";
            //
            // rbCard
            //
            rbCard.Location = new Point(216, 22);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(70, 22);
            rbCard.TabIndex = 2;
            rbCard.Text = "Card";
            //
            // pnlCashPayment
            //
            pnlCashPayment.Controls.Add(lblAmountReceived);
            pnlCashPayment.Controls.Add(numAmountReceived);
            pnlCashPayment.Controls.Add(lblChange);
            pnlCashPayment.Controls.Add(btnQuick20);
            pnlCashPayment.Controls.Add(btnQuick50);
            pnlCashPayment.Controls.Add(btnQuick100);
            pnlCashPayment.Location = new Point(12, 94);
            pnlCashPayment.Name = "pnlCashPayment";
            pnlCashPayment.Size = new Size(364, 92);
            pnlCashPayment.TabIndex = 2;
            //
            // lblAmountReceived
            //
            // AutoSize so the full "Amount Received:" caption is never clipped (it was, at higher
            // font/DPI scaling).
            lblAmountReceived.AutoSize = true;
            lblAmountReceived.Location = new Point(6, 12);
            lblAmountReceived.Name = "lblAmountReceived";
            lblAmountReceived.TabIndex = 0;
            lblAmountReceived.Text = "Amount Received:";
            //
            // numAmountReceived
            //
            numAmountReceived.DecimalPlaces = 2;
            numAmountReceived.Location = new Point(120, 9);
            numAmountReceived.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numAmountReceived.Name = "numAmountReceived";
            numAmountReceived.Size = new Size(90, 27);
            numAmountReceived.TabIndex = 1;
            //
            // lblChange
            //
            // AutoSize is the actual fix for "change not displaying": the amount handler always set
            // the correct text (e.g. "Change: ₱29.20"), but the old fixed 118px label truncated the
            // value on screen — worse at higher DPI, where it clipped down to just "Change:". Letting
            // the label grow to fit its text (and giving it room by shrinking the amount box) keeps
            // the whole value visible at any scaling.
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(21, 128, 61);
            lblChange.Location = new Point(216, 12);
            lblChange.Name = "lblChange";
            lblChange.TabIndex = 2;
            lblChange.Text = "Change: ₱0.00";
            //
            // btnQuick20
            //
            btnQuick20.Location = new Point(6, 48);
            btnQuick20.Name = "btnQuick20";
            btnQuick20.Size = new Size(56, 30);
            btnQuick20.TabIndex = 3;
            btnQuick20.Text = "₱20";
            //
            // btnQuick50
            //
            btnQuick50.Location = new Point(66, 48);
            btnQuick50.Name = "btnQuick50";
            btnQuick50.Size = new Size(56, 30);
            btnQuick50.TabIndex = 4;
            btnQuick50.Text = "₱50";
            //
            // btnQuick100
            //
            btnQuick100.Location = new Point(126, 48);
            btnQuick100.Name = "btnQuick100";
            btnQuick100.Size = new Size(60, 30);
            btnQuick100.TabIndex = 5;
            btnQuick100.Text = "₱100";
            //
            // pnlMoMoPayment
            //
            pnlMoMoPayment.Controls.Add(lblMoMoReference);
            pnlMoMoPayment.Controls.Add(txtMoMoReference);
            pnlMoMoPayment.Controls.Add(lblMoMoProvider);
            pnlMoMoPayment.Controls.Add(cmbMoMoProvider);
            pnlMoMoPayment.Location = new Point(12, 94);
            pnlMoMoPayment.Name = "pnlMoMoPayment";
            pnlMoMoPayment.Size = new Size(364, 92);
            pnlMoMoPayment.TabIndex = 3;
            pnlMoMoPayment.Visible = false;
            //
            // lblMoMoReference
            //
            lblMoMoReference.Location = new Point(6, 12);
            lblMoMoReference.Name = "lblMoMoReference";
            lblMoMoReference.Size = new Size(120, 20);
            lblMoMoReference.TabIndex = 0;
            lblMoMoReference.Text = "MoMo Reference:";
            //
            // txtMoMoReference
            //
            txtMoMoReference.Location = new Point(130, 9);
            txtMoMoReference.Name = "txtMoMoReference";
            txtMoMoReference.PlaceholderText = "Transaction ID";
            txtMoMoReference.Size = new Size(224, 27);
            txtMoMoReference.TabIndex = 1;
            //
            // lblMoMoProvider
            //
            lblMoMoProvider.Location = new Point(6, 50);
            lblMoMoProvider.Name = "lblMoMoProvider";
            lblMoMoProvider.Size = new Size(70, 20);
            lblMoMoProvider.TabIndex = 2;
            lblMoMoProvider.Text = "Provider:";
            //
            // cmbMoMoProvider
            //
            cmbMoMoProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoMoProvider.Items.AddRange(new object[] { "MTN", "Telecel", "AirtelTigo" });
            cmbMoMoProvider.Location = new Point(80, 47);
            cmbMoMoProvider.Name = "cmbMoMoProvider";
            cmbMoMoProvider.Size = new Size(150, 28);
            cmbMoMoProvider.TabIndex = 3;
            //
            // pnlCardPayment
            //
            pnlCardPayment.Controls.Add(lblCardReference);
            pnlCardPayment.Controls.Add(txtCardReference);
            pnlCardPayment.Controls.Add(lblCardLastFour);
            pnlCardPayment.Controls.Add(txtCardLastFour);
            pnlCardPayment.Location = new Point(12, 94);
            pnlCardPayment.Name = "pnlCardPayment";
            pnlCardPayment.Size = new Size(364, 92);
            pnlCardPayment.TabIndex = 4;
            pnlCardPayment.Visible = false;
            //
            // lblCardReference
            //
            lblCardReference.Location = new Point(6, 12);
            lblCardReference.Name = "lblCardReference";
            lblCardReference.Size = new Size(110, 20);
            lblCardReference.TabIndex = 0;
            lblCardReference.Text = "Card Reference:";
            //
            // txtCardReference
            //
            txtCardReference.Location = new Point(120, 9);
            txtCardReference.Name = "txtCardReference";
            txtCardReference.PlaceholderText = "Authorization code";
            txtCardReference.Size = new Size(234, 27);
            txtCardReference.TabIndex = 1;
            //
            // lblCardLastFour
            //
            lblCardLastFour.Location = new Point(6, 50);
            lblCardLastFour.Name = "lblCardLastFour";
            lblCardLastFour.Size = new Size(108, 20);
            lblCardLastFour.TabIndex = 2;
            lblCardLastFour.Text = "Last 4 Digits:";
            //
            // txtCardLastFour
            //
            txtCardLastFour.Location = new Point(120, 47);
            txtCardLastFour.MaxLength = 4;
            txtCardLastFour.Name = "txtCardLastFour";
            txtCardLastFour.Size = new Size(100, 27);
            txtCardLastFour.TabIndex = 3;
            //
            // pnlCartSummary
            //
            pnlCartSummary.Controls.Add(lblSubtotal);
            pnlCartSummary.Controls.Add(lblDiscountAmount);
            pnlCartSummary.Controls.Add(lblTax);
            pnlCartSummary.Controls.Add(lblTotal);
            pnlCartSummary.Dock = DockStyle.Bottom;
            pnlCartSummary.Location = new Point(0, 346);
            pnlCartSummary.Name = "pnlCartSummary";
            pnlCartSummary.Size = new Size(405, 113);
            pnlCartSummary.TabIndex = 2;
            //
            // lblSubtotal
            //
            lblSubtotal.Location = new Point(12, 8);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(250, 20);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal: ₱0.00";
            //
            // lblDiscountAmount
            //
            lblDiscountAmount.ForeColor = Color.Red;
            lblDiscountAmount.Location = new Point(12, 32);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(250, 20);
            lblDiscountAmount.TabIndex = 1;
            lblDiscountAmount.Text = "Discount (-): ₱0.00";
            //
            // lblTax
            //
            lblTax.Location = new Point(12, 56);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(250, 20);
            lblTax.TabIndex = 2;
            lblTax.Text = "Tax: ₱0.00";
            //
            // lblTotal
            //
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(15, 118, 110);
            lblTotal.Location = new Point(12, 78);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(320, 30);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL: ₱0.00";
            //
            // dgvCart
            //
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeight = 29;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartProduct, colCartPrice, colCartQty, colCartSubtotal, colCartRemove });
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(0, 40);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(405, 306);
            dgvCart.TabIndex = 1;
            //
            // colCartProduct
            //
            colCartProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCartProduct.HeaderText = "Product";
            colCartProduct.MinimumWidth = 110;
            colCartProduct.Name = "colCartProduct";
            colCartProduct.ReadOnly = true;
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
            colCartQty.Width = 50;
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
            colCartRemove.HeaderText = "";
            colCartRemove.MinimumWidth = 6;
            colCartRemove.Name = "colCartRemove";
            colCartRemove.ReadOnly = true;
            colCartRemove.Text = "✕";
            colCartRemove.UseColumnTextForButtonValue = true;
            colCartRemove.Width = 44;
            //
            // pnlCartHeader
            //
            pnlCartHeader.Controls.Add(lblCartTitle);
            pnlCartHeader.Controls.Add(lblItemCount);
            pnlCartHeader.Controls.Add(btnClearCart);
            pnlCartHeader.Dock = DockStyle.Top;
            pnlCartHeader.Location = new Point(0, 0);
            pnlCartHeader.Name = "pnlCartHeader";
            pnlCartHeader.Size = new Size(388, 40);
            pnlCartHeader.TabIndex = 0;
            //
            // lblCartTitle
            //
            lblCartTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCartTitle.Location = new Point(12, 10);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(120, 22);
            lblCartTitle.TabIndex = 0;
            lblCartTitle.Text = "Shopping Cart";
            //
            // lblItemCount
            //
            lblItemCount.Location = new Point(138, 12);
            lblItemCount.Name = "lblItemCount";
            lblItemCount.Size = new Size(90, 20);
            lblItemCount.TabIndex = 1;
            lblItemCount.Text = "0 items";
            //
            // btnClearCart
            //
            btnClearCart.Location = new Point(280, 8);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(96, 26);
            btnClearCart.TabIndex = 2;
            btnClearCart.Text = "Clear Cart";
            //
            // progressBar
            //
            progressBar.Location = new Point(16, 54);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(220, 18);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 2;
            progressBar.Visible = false;
            //
            // frmPOS
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1870, 800);
            Controls.Add(splitContainerMain);
            Controls.Add(progressBar);
            Controls.Add(pnlPosHeader);
            Name = "frmPOS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Closewise - Point of Sale";
            WindowState = FormWindowState.Maximized;
            pnlPosHeader.ResumeLayout(false);
            pnlPosHeader.PerformLayout();
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductTiles).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpSearchMode.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlRecentlySold.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRightScroll.ResumeLayout(false);
            pnlRightContent.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlPayment.ResumeLayout(false);
            grpPaymentMethod.ResumeLayout(false);
            pnlCashPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numAmountReceived).EndInit();
            pnlMoMoPayment.ResumeLayout(false);
            pnlMoMoPayment.PerformLayout();
            pnlCardPayment.ResumeLayout(false);
            pnlCardPayment.PerformLayout();
            pnlCartSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        // Controls
        private Panel pnlPosHeader;
        private Label lblPosHeading;
        private Label lblCashierIdentity;
        private SplitContainer splitContainerMain;
        private Panel pnlLeft;
        private Panel pnlSearch;
        private TextBox txtBarcodeSearch;
        private Button btnSearch;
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
        private DataGridView dgvProductTiles;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colCategory;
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
        private Panel pnlRightScroll;
        private Panel pnlRightContent;
    }
}
