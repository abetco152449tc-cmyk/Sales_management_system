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

        // Every product as last loaded; the grid shows the ones that pass the search box and filters,
        // and the detail card reads from here without another DB round-trip.
        private List<Product> _currentProducts = new();
        private bool _binding; // filter combos are being refilled; don't re-filter on each change
        private readonly System.Windows.Forms.Timer _messageTimer = new() { Interval = 5000 };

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
            AddStockButtonAndRoleAccess();
            ModernTheme.Apply(this);
            StyleInventoryModern();
        }


        // Same look as the dashboard: white header, navy sidebar with a teal pill, teal primary actions.
        private void StyleInventoryModern()
        {
            menuStrip.Visible = false;
            pnlHeader.Height = 72;
            lblPageTitle.Text = "Inventory";
            lblPageTitle.Font = new Font("Segoe UI Semibold", 15F);
            lblPageTitle.Location = new Point(24, 10);
            lblPageSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblPageSubtitle.Location = new Point(26, 42);
            ModernTheme.WhitenHeader(pnlHeader, lblPageTitle, lblPageSubtitle);
            lblPageSubtitle.ForeColor = ModernTheme.TextSecondary;

            pnlSidebar.Width = 230;
            pnlSidebar.Padding = new Padding(0, 14, 0, 0);
            var items = new (Button b, string glyph)[]
            {
                (btnSidebarProducts, ""), (btnSidebarCategories, ""), (btnSidebarSuppliers, ""),
                (btnSidebarBatches, ""), (btnSidebarReports, ""), (btnSidebarSettings, "")
            };
            foreach (var (b, glyph) in items) { ModernTheme.AttachSidebarItem(b, glyph); b.Height = 46; }

            pnlMainContent.BackColor = ModernTheme.PageBackground;
            foreach (var p in new Control[] { pnlSearch, pnlActions, pnlProductList, pnlProductDetails, pnlPagination })
                p.BackColor = ModernTheme.PageBackground;
            pnlFooter.BackColor = Color.White;

            foreach (var b in new[] { btnSearch, btnApplyFilters, btnAddProduct, _btnStock }) ModernTheme.MakePrimary(b);
            foreach (var b in new[] { btnAdvancedSearch, btnClearFilters, btnEditProduct, btnBulkImport, btnExport, btnPrintBarcodes,
                                      btnRefresh, btnPrevPage, btnNextPage, btnDuplicate }) ModernTheme.MakeSecondary(b);
            ModernTheme.MakeDanger(btnDeleteProduct); ModernTheme.MakeDanger(btnCancel);
            ApplyReferenceLayout();
        }

        private readonly Button _btnStock = new() { Text = "Stock In / Write-off", Size = new Size(230, 47) };

        // Stock In / Write-off lives next to Duplicate; the old "Batch Management" stub becomes the
        // real Audit Report; Settings is Administrator-only.
        private void AddStockButtonAndRoleAccess()
        {
            // Let the product table use all spare height instead of leaving a blank gap:
            // search on top, details + actions pinned to the bottom, table fills the middle.
            pnlProductDetails.Dock = DockStyle.Bottom;
            pnlProductDetails.Height = 150;
            pnlActions.Dock = DockStyle.Bottom;
            pnlProductList.Dock = DockStyle.Fill;
            pnlMainContent.Controls.SetChildIndex(pnlProductDetails, 0);
            pnlMainContent.Controls.SetChildIndex(pnlActions, 0);
            pnlMainContent.Controls.SetChildIndex(pnlProductList, 0);

            // Header: keep title and subtitle apart.
            pnlHeader.Height = 84;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 16F);
            lblPageTitle.Location = new Point(23, 10);
            lblPageSubtitle.Location = new Point(25, 50);

            _btnStock.Click += BtnStock_Click;

            btnSidebarBatches.Text = "Audit Report";
            menuToolsBatch.Text = "Audit Report";
            menuToolsBatch.Click += BtnSidebarBatches_Click;

            var session = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                .GetService<ICurrentUserSession>(Program.ServiceProvider!);
            if (session != null && !RolePolicy.CanAccessSettings(session.Role))
            {
                btnSidebarSettings.Visible = false;
                menuToolsSettings.Visible = false;
            }
        }

        private async void BtnStock_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 || (dgvProducts.SelectedRows[0].Tag as int? ?? 0) <= 0)
            {
                ShowMessage("Select a product first, then click Stock In / Write-off.", MessageType.Info);
                return;
            }
            try
            {
                int productId = (int)dgvProducts.SelectedRows[0].Tag!;
                var inventory = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!);
                var session = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<ICurrentUserSession>(Program.ServiceProvider!);
                var product = await inventory.GetProductByIdAsync(productId);
                if (product == null) { ShowMessage("Product not found.", MessageType.Error); return; }
                using var dlg = new frmStockAdjust(inventory, session, product);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshRequested?.Invoke(this, EventArgs.Empty);
                    ShowMessage("Stock updated and recorded in the Audit Report.", MessageType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating stock: {ex.Message}", MessageType.Error);
            }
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
            var suppliers = products.Select(p => p.SupplierName).Where(n => !string.IsNullOrWhiteSpace(n))
                                    .Distinct().OrderBy(n => n).Cast<object>().ToArray();
            Refill(cmbSupplier, "All Suppliers", suppliers);
            ApplyFilters();
        }

        public void DisplayCategories(List<Category> categories)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DisplayCategories(categories)));
                return;
            }

            // Category has no ToString() override, so bind to CategoryName to show real names.
            cmbCategory.DisplayMember = "CategoryName";
            Refill(cmbCategory, "All Categories", categories.Cast<object>().ToArray());
        }

        // Replaces a filter's choices while keeping whatever the user had selected.
        private void Refill(ComboBox combo, string all, object[] items)
        {
            var previous = combo.SelectedIndex > 0 ? combo.Text : null;
            _binding = true;
            combo.Items.Clear();
            combo.Items.Add(all);
            combo.Items.AddRange(items);
            int index = previous == null ? -1 : combo.FindStringExact(previous);
            combo.SelectedIndex = index > 0 ? index : 0;
            _binding = false;
        }

        private void ApplyFilters()
        {
            if (_binding) return;

            var term = txtSearch.Text.Trim();
            var category = cmbCategory.SelectedIndex > 0 ? cmbCategory.Text : null;
            var supplier = cmbSupplier.SelectedIndex > 0 ? cmbSupplier.Text : null;
            var status = cmbStatus.SelectedIndex > 0 ? cmbStatus.Text : null;
            bool Has(string? value) => value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;

            var shown = _currentProducts.Where(p =>
                    (term.Length == 0 || Has(p.ProductName) || Has(p.ProductCode) || Has(p.Barcode))
                    && (category == null || p.CategoryName == category)
                    && (supplier == null || p.SupplierName == supplier)
                    && (status == null || p.IsActive == (status == "Active"))
                    && (!chkLowStock.Checked || p.CurrentStock <= p.ReorderLevel)
                    && (!chkFlaggedForReview.Checked || p.IsFlaggedForReview))
                .ToList();

            int? selectedId = dgvProducts.SelectedRows.Count > 0 ? dgvProducts.SelectedRows[0].Tag as int? : null;
            dgvProducts.Rows.Clear();
            foreach (var product in shown)
            {
                var row = dgvProducts.Rows.Add(
                    product.ProductCode,
                    product.ProductName,
                    product.CategoryName,
                    product.CurrentStock,
                    CurrencyFormatter.Format(product.SellingPrice),
                    product.IsActive ? "Active" : "Inactive"
                );

                // Store ProductID in Tag for later reference
                dgvProducts.Rows[row].Tag = product.ProductID;
                if (product.ProductID == selectedId) dgvProducts.CurrentCell = dgvProducts.Rows[row].Cells[0];
            }
            if (selectedId == null) dgvProducts.ClearSelection();
            DgvProducts_SelectionChanged(this, EventArgs.Empty);

            lblPageInfo.Text = shown.Count == _currentProducts.Count
                ? $"{shown.Count} products"
                : $"Showing {shown.Count} of {_currentProducts.Count} products";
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
            pnlMessage.BringToFront();
            _messageTimer.Stop();
            _messageTimer.Start();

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
            this.Text = "Closewise - Inventory";

            WireUpEventHandlers();
            InitializeDataGridView();
            BuildProductDetailCard();

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "All", "Active", "Inactive" });
            cmbStatus.SelectedIndex = 1; // deactivated products stay out of the way until asked for
            _messageTimer.Tick += (s, e) => { _messageTimer.Stop(); HideMessage(); };

            // Trigger form loaded event
            this.Load += (s, e) => FormLoaded?.Invoke(this, EventArgs.Empty);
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
            this.menuHelpAbout.Click += (s, e) => MessageBox.Show("Sales Management System v1.0", "About");

            // Sidebar events
            this.btnSidebarProducts.Click += BtnSidebarProducts_Click;
            this.btnSidebarCategories.Click += BtnSidebarCategories_Click;
            this.btnSidebarSuppliers.Click += BtnSidebarSuppliers_Click;
            this.btnSidebarBatches.Click += BtnSidebarBatches_Click;
            this.btnSidebarReports.Click += BtnSidebarReports_Click;
            this.btnSidebarSettings.Click += BtnSidebarSettings_Click;

            // Search and filter events
            btnSearch.Click += BtnSearch_Click;
            btnClearFilters.Click += BtnClearFilters_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ApplyFilters(); } };
            foreach (var combo in new[] { cmbCategory, cmbSupplier, cmbStatus }) combo.SelectedIndexChanged += (s, e) => ApplyFilters();
            chkLowStock.CheckedChanged += (s, e) => ApplyFilters();
            chkFlaggedForReview.CheckedChanged += (s, e) => ApplyFilters();

            // Product management events
            btnAddProduct.Click += BtnAddProduct_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnEditProduct.Click += BtnEditProduct_Click;
            btnDeleteProduct.Click += BtnDeleteProduct_Click;
            btnBulkImport.Click += BtnBulkImport_Click;
            btnExport.Click += BtnExport_Click;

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

        private void BtnClearFilters_Click(object? sender, EventArgs e)
        {
            _binding = true;
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbSupplier.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 1;
            chkLowStock.Checked = false;
            chkFlaggedForReview.Checked = false;
            _binding = false;
            ApplyFilters();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            HideMessage();
            ApplyFilters();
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
                
                if (bulkImportForm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshRequested?.Invoke(this, EventArgs.Empty);
                    ShowMessage("Products imported successfully!", MessageType.Success);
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
                var headers = dgvProducts.Columns.Cast<DataGridViewColumn>().Select(c => System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(c.HeaderText.ToLower()));
                var rows = dataRows.Select(r =>
                    r.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? string.Empty));

                var csv = CsvExporter.BuildCsv(headers, rows);
                File.WriteAllText(dialog.FileName, csv, System.Text.Encoding.UTF8);

                ShowMessage($"Exported {dataRows.Count} product(s) to {dialog.FileName}", MessageType.Success);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error exporting to CSV: {ex.Message}", MessageType.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            // Opened from the dashboard this goes back there; an analyst is signing out.
            if (Application.OpenForms.OfType<frmAdminDashboard>().Any()
                || MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                form.ShowDialog(this);
                RefreshRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error opening categories: {ex.Message}", MessageType.Error);
            }
            UpdateSidebarSelection(btnSidebarProducts);
        }

        private void BtnSidebarSuppliers_Click(object? sender, EventArgs e)
        {
            try
            {
                var form = new frmSuppliers(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!)
                );
                form.ShowDialog(this);
                RefreshRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error opening suppliers: {ex.Message}", MessageType.Error);
            }
            UpdateSidebarSelection(btnSidebarProducts);
        }

        private void BtnSidebarBatches_Click(object? sender, EventArgs e)
        {
            // Stock history + activity log (replaces the old "Batch Management" coming-soon stub).
            OpenModule<frmAuditReport>();
            UpdateSidebarSelection(btnSidebarProducts);
        }

        private void BtnSidebarReports_Click(object? sender, EventArgs e)
        {
            // Phase 9: opens the real Sales report / completed-sale history.
            OpenModule<frmReports>();
            UpdateSidebarSelection(btnSidebarProducts);
        }

        private void BtnSidebarSettings_Click(object? sender, EventArgs e)
        {
            // Phase 9: opens the real Settings / store-profile screen.
            OpenModule<frmSettings>();
            UpdateSidebarSelection(btnSidebarProducts);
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

        private void UpdateSidebarSelection(Button selectedButton)
        {
            // Reset all buttons
            btnSidebarProducts.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarProducts.Font = new Font("Segoe UI", 10F);
            btnSidebarCategories.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarCategories.Font = new Font("Segoe UI", 10F);
            btnSidebarSuppliers.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarSuppliers.Font = new Font("Segoe UI", 10F);
            btnSidebarBatches.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarBatches.Font = new Font("Segoe UI", 10F);
            btnSidebarReports.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarReports.Font = new Font("Segoe UI", 10F);
            btnSidebarSettings.BackColor = InventoryAndSalesManagementSystem.Common.ModernTheme.SidebarBackground;
            btnSidebarSettings.Font = new Font("Segoe UI", 10F);

            // Highlight selected
            selectedButton.BackColor = Color.FromArgb(15, 118, 110);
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
                Text = "Product Details",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 118, 110),
                AutoSize = true,
                Location = new Point(16, 10)
            };

            _lblDetailHint = new Label
            {
                Text = "Select a product above to view its full details.",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(20, 48)
            };

            _detailValuesPanel = new Panel
            {
                Location = new Point(16, 44),
                Size = new Size(1080, 140),
                Visible = false
            };

            // Four columns of "Caption: value" pairs, three rows.
            int[] colL = { 0, S(300), S(600), S(880) };
            int[] rowY = { 0, S(22), S(44) };
            int Vx(int l) => l + S(100);

            _dvCode     = AddDetailRow("Code:",          colL[0], Vx(colL[0]), rowY[0]);
            _dvName     = AddDetailRow("Name:",          colL[0], Vx(colL[0]), rowY[1]);
            _dvCategory = AddDetailRow("Category:",      colL[0], Vx(colL[0]), rowY[2]);

            _dvSupplier = AddDetailRow("Supplier:",      colL[1], Vx(colL[1]), rowY[0]);
            _dvSelling  = AddDetailRow("Selling Price:", colL[1], Vx(colL[1]), rowY[1]);
            _dvCost     = AddDetailRow("Cost Price:",    colL[1], Vx(colL[1]), rowY[2]);

            _dvMargin   = AddDetailRow("Gross Margin:",  colL[2], Vx(colL[2]), rowY[0]);
            _dvStatus   = AddDetailRow("Status:",        colL[2], Vx(colL[2]), rowY[1]);
            _dvStock    = AddDetailRow("Current Stock:", colL[2], Vx(colL[2]), rowY[2]);

            _dvReorder  = AddDetailRow("Reorder Level:", colL[3], Vx(colL[3]), rowY[0]);
            _dvUnit     = AddDetailRow("Unit:",          colL[3], Vx(colL[3]), rowY[1]);
            _dvBarcode  = AddDetailRow("Barcode:",       colL[3], Vx(colL[3]), rowY[2]);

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
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(S(180), S(20)),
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
            _dvStock.ForeColor = p.CurrentStock <= 0 ? Color.FromArgb(185, 28, 28)
                : p.CurrentStock <= p.ReorderLevel ? Color.FromArgb(255, 140, 0)
                : Color.FromArgb(30, 30, 30);
        }

        #endregion
    }
}
