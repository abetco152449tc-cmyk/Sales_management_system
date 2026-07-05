using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;
using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmInventory : Form, IInventoryView
    {
        private readonly IInventoryPresenter _presenter;

        // Cache of the products currently shown in the grid, so selecting a row can populate the
        // read-only detail card without another DB round-trip.
        private List<Product> _currentProducts = new();

        // Read-only "Product Details" card (replaces the old empty six-tab placeholder panel).
        private Label _lblDetailHint = null!;
        private Panel _detailValuesPanel = null!;
        private Label _dvCode = null!, _dvName = null!, _dvCategory = null!, _dvSupplier = null!;
        private Label _dvSelling = null!, _dvCost = null!, _dvMargin = null!, _dvStatus = null!;
        private Label _dvStock = null!, _dvReorder = null!, _dvUnit = null!, _dvBarcode = null!;

        public frmInventory(IInventoryPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetView(this);
            InitializeForm();
        }

        #region IInventoryView Implementation

        public event EventHandler? FormLoaded;
        public event EventHandler? SearchRequested;
        public event EventHandler? AddProductClicked;
        public event EventHandler<int>? EditProductClicked;
        public event EventHandler<int>? DuplicateProductClicked;
        public event EventHandler<int>? DeleteProductClicked;
        public event EventHandler? RefreshRequested;

        public void DisplayProducts(List<Product> products)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DisplayProducts(products)));
                return;
            }

            _currentProducts = products;
            dgvProducts.Rows.Clear();

            foreach (var product in products)
            {
                var row = dgvProducts.Rows.Add(
                    product.ProductCode,
                    product.ProductName,
                    product.CategoryName,
                    product.CurrentStock,
                    CurrencyFormatter.Format(product.SellingPrice),
                    product.IsActive ? "Active" : "Inactive"
                );

                // Color coding based on stock status
                var rowObj = dgvProducts.Rows[row];
                if (product.CurrentStock <= 0)
                {
                    rowObj.DefaultCellStyle.ForeColor = Color.Red;
                }
                else if (product.CurrentStock <= product.ReorderLevel)
                {
                    rowObj.DefaultCellStyle.ForeColor = Color.Orange;
                }
                else if (product.IsFlaggedForReview)
                {
                    rowObj.DefaultCellStyle.BackColor = Color.LightBlue;
                }

                // Store ProductID in Tag for later reference
                rowObj.Tag = product.ProductID;
            }

            // Reflect the real row count. Pagination isn't implemented yet (single page),
            // so this stays "Page 1 of 1" but no longer hardcodes "(0 items)".
            lblPageInfo.Text = $"Page 1 of 1 ({products.Count} items)";
        }

        public void DisplayCategories(List<Category> categories)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DisplayCategories(categories)));
                return;
            }

            cmbCategory.Items.Clear();
            // Category has no ToString() override, so without a DisplayMember the combo would
            // render each Category object as its fully-qualified type name
            // ("InventoryAndSalesManagementSystem.Models.Category"). Bind to CategoryName so the
            // real names show; the "All Categories" string falls back to its own text.
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.Items.Add("All Categories");
            cmbCategory.SelectedIndex = 0;

            foreach (var category in categories)
            {
                cmbCategory.Items.Add(category);
            }

            // Initialize supplier dropdown (placeholder for now)
            cmbSupplier.Items.Clear();
            cmbSupplier.Items.Add("All Suppliers");
            cmbSupplier.SelectedIndex = 0;

            // Initialize status dropdown
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All");
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Inactive");
            cmbStatus.SelectedIndex = 0;
        }

        public void ShowMessage(string message, MessageType type)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowMessage(message, type)));
                return;
            }

            lblMessage.Text = message;
            pnlMessage.Visible = true;

            Bitmap iconBitmap = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(iconBitmap))
            {
                g.Clear(Color.Transparent);
                using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                {
                    string icon = type switch
                    {
                        MessageType.Error => "⚠",
                        MessageType.Success => "✓",
                        MessageType.Info => "ℹ",
                        _ => "ℹ"
                    };
                    g.DrawString(icon, iconFont, Brushes.Black, new PointF(0, 0));
                }
            }
            picMessageIcon.Image = iconBitmap;

            switch (type)
            {
                case MessageType.Error:
                    pnlMessage.BackColor = AppConstants.Colors.ErrorBackground;
                    lblMessage.ForeColor = AppConstants.Colors.ErrorText;
                    break;

                case MessageType.Success:
                    pnlMessage.BackColor = AppConstants.Colors.SuccessBackground;
                    lblMessage.ForeColor = AppConstants.Colors.SuccessText;
                    break;

                case MessageType.Info:
                    pnlMessage.BackColor = AppConstants.Colors.InfoBackground;
                    lblMessage.ForeColor = AppConstants.Colors.InfoText;
                    break;
            }
        }

        public void ClearForm()
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            dgvProducts.Rows.Clear();
            HideMessage();
        }

        public void SetLoading(bool isLoading)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetLoading(isLoading)));
                return;
            }

            progressBar.Visible = isLoading;
            btnSearch.Enabled = !isLoading;
            btnAddProduct.Enabled = !isLoading;
            btnRefresh.Enabled = !isLoading;
        }

        #endregion

        #region Initialization

        private void InitializeForm()
        {
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Inventory and Sales Management System";

            WireUpEventHandlers();
            InitializeDataGridView();
            BuildProductDetailCard();
            DisableUnimplementedControls();

            // Trigger form loaded event
            this.Load += (s, e) => FormLoaded?.Invoke(this, EventArgs.Empty);
        }

        // Phase 6 (honesty pass): gracefully disable the buttons that have no working
        // implementation yet so they don't read as broken when clicked. Product editor was wired in
        // Phase 7; Export was implemented in Phase 9 (CSV). Left disabled here are the genuinely
        // unbuilt items (advanced search, barcode printing, pagination) — see ROADMAP future scope.
        // Left enabled: Search, Import, Refresh, Delete-selected, Export, Cancel — all functional.
        private void DisableUnimplementedControls()
        {
            // Toolbar actions with no implementation
            btnAdvancedSearch.Enabled = false;
            btnPrintBarcodes.Enabled = false;

            // Pagination is not implemented (the list shows a single page)
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            numPageSize.Enabled = false;

            // btnDuplicate opens the editor in Duplicate mode; it starts disabled and is enabled
            // only when a product row is selected (see DgvProducts_SelectionChanged). The old
            // Save/Save&New/Reset/Delete footer buttons (an inline editor that was never built) have
            // been removed entirely, so the footer now shows only working actions.
            btnDuplicate.Enabled = false;
        }

        private void WireUpEventHandlers()
        {
            // Menu events (Phase 6: Tools/Reports menus and File>Export were removed as inert; no wiring remains for them)
            this.menuFileNewProduct.Click += (s, e) => BtnAddProduct_Click(s, e);
            this.menuFileImport.Click += (s, e) => BtnBulkImport_Click(s, e);
            this.menuFileExit.Click += (s, e) => this.Close();
            this.menuEditFind.Click += (s, e) => txtSearch.Focus();
            this.menuEditDelete.Click += (s, e) => BtnDeleteProduct_Click(s, e);
            this.menuViewRefresh.Click += (s, e) => BtnRefresh_Click(s, e);
            this.menuViewFullScreen.Click += MenuViewFullScreen_Click;
            this.menuHelpAbout.Click += (s, e) => MessageBox.Show("Inventory and Sales Management System v1.0", "About");

            // Sidebar events
            this.btnSidebarProducts.Click += BtnSidebarProducts_Click;
            this.btnSidebarCategories.Click += BtnSidebarCategories_Click;
            this.btnSidebarSuppliers.Click += BtnSidebarSuppliers_Click;
            this.btnSidebarBatches.Click += BtnSidebarBatches_Click;
            this.btnSidebarReports.Click += BtnSidebarReports_Click;
            this.btnSidebarSettings.Click += BtnSidebarSettings_Click;

            // Search and filter events
            btnSearch.Click += BtnSearch_Click;
            btnAdvancedSearch.Click += BtnAdvancedSearch_Click;
            btnApplyFilters.Click += BtnApplyFilters_Click;
            btnClearFilters.Click += BtnClearFilters_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Product management events
            btnAddProduct.Click += BtnAddProduct_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnEditProduct.Click += BtnEditProduct_Click;
            btnDeleteProduct.Click += BtnDeleteProduct_Click;
            btnBulkImport.Click += BtnBulkImport_Click;
            btnExport.Click += BtnExport_Click;
            btnPrintBarcodes.Click += BtnPrintBarcodes_Click;

            // Pagination events
            btnPrevPage.Click += BtnPrevPage_Click;
            btnNextPage.Click += BtnNextPage_Click;
            numPageSize.ValueChanged += NumPageSize_ValueChanged;

            // Footer action events (the footer was streamlined to just Duplicate + Close; the old
            // Save/Save&New/Reset/Delete belonged to a never-built inline editor and were removed).
            btnCancel.Click += BtnCancel_Click;
            btnDuplicate.Click += BtnDuplicate_Click;

            // DataGridView events
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;

            // Form events
            this.FormClosing += FrmInventory_FormClosing;
        }

        private void InitializeDataGridView()
        {
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add("ProductCode", "Code");
            dgvProducts.Columns.Add("ProductName", "Name");
            dgvProducts.Columns.Add("Category", "Category");
            dgvProducts.Columns.Add("CurrentStock", "Stock");
            dgvProducts.Columns.Add("SellingPrice", "Price");
            dgvProducts.Columns.Add("Status", "Status");

            // Fill the full grid width. The old fixed pixel widths (610px total) left ~40% of the
            // grid as empty white space on the right; Fill mode distributes the width by weight and
            // adapts as the window resizes.
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Columns["ProductCode"].FillWeight = 90;
            dgvProducts.Columns["ProductName"].FillWeight = 210;
            dgvProducts.Columns["Category"].FillWeight = 130;
            dgvProducts.Columns["CurrentStock"].FillWeight = 65;
            dgvProducts.Columns["SellingPrice"].FillWeight = 80;
            dgvProducts.Columns["Status"].FillWeight = 70;

            // Numeric columns read better right-aligned.
            dgvProducts.Columns["CurrentStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns["SellingPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
        }

        #endregion

        #region Event Handlers

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        // These controls stay disabled (see DisableUnimplementedControls) — advanced search, barcode
        // printing and pagination are documented future scope. The handlers are kept honest (not the
        // old bare "coming soon!" boxes) in case a control is ever re-enabled.
        private void BtnAdvancedSearch_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Advanced Search");
        }

        private void BtnApplyFilters_Click(object? sender, EventArgs e)
        {
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnClearFilters_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbSupplier.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            chkLowStock.Checked = false;
            chkExpiringSoon.Checked = false;
            chkFlaggedForReview.Checked = false;
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            HideMessage();
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            AddProductClicked?.Invoke(this, EventArgs.Empty);
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnBulkImport_Click(object? sender, EventArgs e)
        {
            try
            {
                var bulkImportForm = new frmBulkImport(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IBulkOperationsService>(Program.ServiceProvider!),
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<ICurrentUserSession>(Program.ServiceProvider!)
                );
                
                if (bulkImportForm.ShowDialog() == DialogResult.OK)
                {
                    ShowMessage("Products imported successfully!", MessageType.Success);
                    // Refresh the product list
                    // TODO: Refresh product list
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error opening bulk import: {ex.Message}", MessageType.Error);
            }
        }

        // Phase 9: real CSV export of the products currently shown in the grid (was a coming-soon
        // stub). Exports exactly what the user sees, using the shared CsvExporter helper.
        private void BtnExport_Click(object? sender, EventArgs e)
        {
            var dataRows = dgvProducts.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            if (dataRows.Count == 0)
            {
                ShowMessage("There are no products to export.", MessageType.Info);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"inventory-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var headers = dgvProducts.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
                var rows = dataRows.Select(r =>
                    r.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? string.Empty));

                var csv = CsvExporter.BuildCsv(headers, rows);
                File.WriteAllText(dialog.FileName, csv);

                ShowMessage($"Exported {dataRows.Count} product(s) to {dialog.FileName}", MessageType.Success);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error exporting to CSV: {ex.Message}", MessageType.Error);
            }
        }

        private void BtnPrintBarcodes_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Barcode Printing");
        }

        private void BtnPrevPage_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Pagination");
        }

        private void BtnNextPage_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Pagination");
        }

        private void NumPageSize_ValueChanged(object? sender, EventArgs e)
        {
            ShowComingSoon("Pagination");
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnDuplicate_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var productId = (int)(dgvProducts.SelectedRows[0].Tag ?? 0);
                if (productId > 0)
                {
                    DuplicateProductClicked?.Invoke(this, productId);
                }
            }
            else
            {
                ShowMessage("Please select a product to duplicate", MessageType.Info);
            }
        }

        private void MenuViewFullScreen_Click(object? sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
        }

        private void BtnSidebarProducts_Click(object? sender, EventArgs e)
        {
            UpdateSidebarSelection(btnSidebarProducts);
        }

        private void BtnSidebarCategories_Click(object? sender, EventArgs e)
        {
            try
            {
                var form = new frmCategories(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!)
                );
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error opening categories: {ex.Message}", MessageType.Error);
            }
            UpdateSidebarSelection(btnSidebarCategories);
        }

        private void BtnSidebarSuppliers_Click(object? sender, EventArgs e)
        {
            try
            {
                var form = new frmSuppliers(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!)
                );
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error opening suppliers: {ex.Message}", MessageType.Error);
            }
            UpdateSidebarSelection(btnSidebarSuppliers);
        }

        // Phase 6/9: Batch Management is genuine future scope (no batch/expiry tracking is built), so
        // it stays an honest coming-soon and does NOT highlight the sidebar button — that would imply
        // navigation to a screen that can't be shown. Reports and Settings became real in Phase 9.
        private void BtnSidebarBatches_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Batch Management");
        }

        private void BtnSidebarReports_Click(object? sender, EventArgs e)
        {
            // Phase 9: opens the real Sales report / completed-sale history.
            OpenModule<frmReports>();
            UpdateSidebarSelection(btnSidebarReports);
        }

        private void BtnSidebarSettings_Click(object? sender, EventArgs e)
        {
            // Phase 9: opens the real Settings / store-profile screen.
            OpenModule<frmSettings>();
            UpdateSidebarSelection(btnSidebarSettings);
        }

        // Resolves a module form from the DI container and shows it modally.
        private void OpenModule<TForm>() where TForm : Form
        {
            try
            {
                if (Program.ServiceProvider?.GetService(typeof(TForm)) is TForm form)
                    form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ShowMessage($"Unable to open this screen: {ex.Message}", MessageType.Error);
            }
        }

        // Phase 6: honest, consistent message for actions whose backing module isn't built yet.
        private void ShowComingSoon(string moduleName)
        {
            MessageBox.Show(
                $"The {moduleName} module isn't available in this version yet — it's planned for a later phase.",
                "Not Yet Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateSidebarSelection(Button selectedButton)
        {
            // Reset all buttons
            btnSidebarProducts.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarProducts.Font = new Font("Segoe UI", 10F);
            btnSidebarCategories.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarCategories.Font = new Font("Segoe UI", 10F);
            btnSidebarSuppliers.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSuppliers.Font = new Font("Segoe UI", 10F);
            btnSidebarBatches.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarBatches.Font = new Font("Segoe UI", 10F);
            btnSidebarReports.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarReports.Font = new Font("Segoe UI", 10F);
            btnSidebarSettings.BackColor = Color.FromArgb(45, 45, 48);
            btnSidebarSettings.Font = new Font("Segoe UI", 10F);

            // Highlight selected
            selectedButton.BackColor = Color.FromArgb(0, 120, 212);
            selectedButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void BtnEditProduct_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var productId = (int)(dgvProducts.SelectedRows[0].Tag ?? 0);
                if (productId > 0)
                {
                    EditProductClicked?.Invoke(this, productId);
                }
            }
            else
            {
                ShowMessage("Please select a product to edit", MessageType.Info);
            }
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var productId = (int)(dgvProducts.SelectedRows[0].Tag ?? 0);
                if (productId > 0)
                {
                    DeleteProductClicked?.Invoke(this, productId);
                }
            }
            else
            {
                ShowMessage("Please select a product to delete", MessageType.Info);
            }
        }

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = dgvProducts.SelectedRows.Count > 0;
            btnEditProduct.Enabled = hasSelection;
            btnDeleteProduct.Enabled = hasSelection;
            btnDuplicate.Enabled = hasSelection;

            Product? selected = null;
            if (hasSelection && dgvProducts.SelectedRows[0].Tag is int productId)
                selected = _currentProducts.FirstOrDefault(p => p.ProductID == productId);
            UpdateProductDetailCard(selected);
        }

        private void DgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var productId = (int)(dgvProducts.Rows[e.RowIndex].Tag ?? 0);
                if (productId > 0)
                {
                    EditProductClicked?.Invoke(this, productId);
                }
            }
        }

        private void FrmInventory_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Add any cleanup logic here if needed
        }

        #endregion

        #region Helper Methods

        private void HideMessage()
        {
            pnlMessage.Visible = false;
        }

        // Builds the read-only "Product Details" card shown in pnlProductDetails. This replaces the
        // former six empty placeholder tabs (General/Pricing/Barcode/Batch/History/Bulk) that
        // rendered as one large blank box — the single worst visual on this screen.
        private void BuildProductDetailCard()
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var header = new Label
            {
                Text = "📋 Product Details",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 212),
                AutoSize = true,
                Location = new Point(16, 10)
            };

            _lblDetailHint = new Label
            {
                Text = "Select a product above to view its full details.",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(108, 117, 125),
                AutoSize = true,
                Location = new Point(20, 48)
            };

            _detailValuesPanel = new Panel
            {
                Location = new Point(16, 44),
                Size = new Size(1080, 140),
                Visible = false
            };

            // Three columns of "Caption: value" pairs.
            const int col1L = 0, col1V = 120;
            const int col2L = 380, col2V = 500;
            const int col3L = 760, col3V = 880;
            int[] rowY = { 0, 30, 60, 90 };

            _dvCode     = AddDetailRow("Code:",          col1L, col1V, rowY[0]);
            _dvName     = AddDetailRow("Name:",          col1L, col1V, rowY[1]);
            _dvCategory = AddDetailRow("Category:",      col1L, col1V, rowY[2]);
            _dvSupplier = AddDetailRow("Supplier:",      col1L, col1V, rowY[3]);

            _dvSelling  = AddDetailRow("Selling Price:", col2L, col2V, rowY[0]);
            _dvCost     = AddDetailRow("Cost Price:",    col2L, col2V, rowY[1]);
            _dvMargin   = AddDetailRow("Gross Margin:",  col2L, col2V, rowY[2]);
            _dvStatus   = AddDetailRow("Status:",        col2L, col2V, rowY[3]);

            _dvStock    = AddDetailRow("Current Stock:", col3L, col3V, rowY[0]);
            _dvReorder  = AddDetailRow("Reorder Level:", col3L, col3V, rowY[1]);
            _dvUnit     = AddDetailRow("Unit:",          col3L, col3V, rowY[2]);
            _dvBarcode  = AddDetailRow("Barcode:",       col3L, col3V, rowY[3]);

            card.Controls.Add(_detailValuesPanel);
            card.Controls.Add(_lblDetailHint);
            card.Controls.Add(header);
            pnlProductDetails.Controls.Add(card);
        }

        private Label AddDetailRow(string caption, int labelX, int valueX, int y)
        {
            var lbl = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 90, 90),
                AutoSize = true,
                Location = new Point(labelX, y + 2)
            };
            var val = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = true,
                MaximumSize = new Size(250, 0),
                Location = new Point(valueX, y + 2)
            };
            _detailValuesPanel.Controls.Add(lbl);
            _detailValuesPanel.Controls.Add(val);
            return val;
        }

        private void UpdateProductDetailCard(Product? p)
        {
            if (p == null)
            {
                _detailValuesPanel.Visible = false;
                _lblDetailHint.Visible = true;
                return;
            }

            _lblDetailHint.Visible = false;
            _detailValuesPanel.Visible = true;

            _dvCode.Text = p.ProductCode;
            _dvName.Text = p.ProductName;
            _dvCategory.Text = string.IsNullOrWhiteSpace(p.CategoryName) ? "—" : p.CategoryName;
            _dvSupplier.Text = string.IsNullOrWhiteSpace(p.SupplierName) ? "(none)" : p.SupplierName;
            _dvSelling.Text = CurrencyFormatter.Format(p.SellingPrice);
            _dvCost.Text = CurrencyFormatter.Format(p.CostPrice);
            _dvMargin.Text = $"{p.GrossMargin:0.0}%";
            _dvStatus.Text = p.IsActive ? "Active" : "Inactive";
            _dvStock.Text = $"{p.CurrentStock}  ({p.StockStatus})";
            _dvReorder.Text = p.ReorderLevel.ToString();
            _dvUnit.Text = string.IsNullOrWhiteSpace(p.UnitOfMeasure) ? "—" : p.UnitOfMeasure;
            _dvBarcode.Text = string.IsNullOrWhiteSpace(p.Barcode) ? "—" : p.Barcode;

            // Colour the stock figure by health so the card reads at a glance.
            _dvStock.ForeColor = p.CurrentStock <= 0 ? Color.FromArgb(220, 53, 69)
                : p.CurrentStock <= p.ReorderLevel ? Color.FromArgb(255, 140, 0)
                : Color.FromArgb(30, 30, 30);
        }

        #endregion
    }
}
