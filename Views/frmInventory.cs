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
        public event EventHandler<int>? DeleteProductClicked;
        public event EventHandler? RefreshRequested;

        public void DisplayProducts(List<Product> products)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DisplayProducts(products)));
                return;
            }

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
            DisableUnimplementedControls();

            // Trigger form loaded event
            this.Load += (s, e) => FormLoaded?.Invoke(this, EventArgs.Empty);
        }

        // Phase 6 (honesty pass): gracefully disable the buttons that have no working
        // implementation yet so they don't read as broken when clicked. These are wired to
        // real features in later phases (product editor = Phase 7; export/print/pagination
        // later). Left enabled: Search, Import, Refresh, Delete-selected, Cancel — all functional.
        private void DisableUnimplementedControls()
        {
            // Toolbar actions with no implementation
            btnAdvancedSearch.Enabled = false;
            btnExport.Enabled = false;
            btnPrintBarcodes.Enabled = false;

            // Pagination is not implemented (the list shows a single page)
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            numPageSize.Enabled = false;

            // Product-editor footer buttons belong to the Phase 7 editor
            btnSave.Enabled = false;
            btnSaveAndNew.Enabled = false;
            btnReset.Enabled = false;
            btnDelete.Enabled = false;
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

            // Footer action events
            btnSave.Click += BtnSave_Click;
            btnSaveAndNew.Click += BtnSaveAndNew_Click;
            btnReset.Click += BtnReset_Click;
            btnCancel.Click += BtnCancel_Click;
            btnDelete.Click += BtnDelete_Click;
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

            // Set column widths
            dgvProducts.Columns[0].Width = 100;
            dgvProducts.Columns[1].Width = 200;
            dgvProducts.Columns[2].Width = 150;
            dgvProducts.Columns[3].Width = 80;
            dgvProducts.Columns[4].Width = 100;
            dgvProducts.Columns[5].Width = 80;

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
        }

        #endregion

        #region Event Handlers

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnAdvancedSearch_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Advanced search dialog coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Export dialog coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnPrintBarcodes_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Print barcodes dialog coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnPrevPage_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Previous page functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnNextPage_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Next page functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void NumPageSize_ValueChanged(object? sender, EventArgs e)
        {
            MessageBox.Show("Page size change functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Save functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSaveAndNew_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Save and New functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Reset functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Delete functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDuplicate_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Duplicate functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Phase 6: these sidebar items open modules that aren't built yet. Report that honestly and do NOT
        // highlight the sidebar button, which would imply you had navigated to a screen you can't actually see.
        private void BtnSidebarBatches_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Batch Management");
        }

        private void BtnSidebarReports_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Reports");
        }

        private void BtnSidebarSettings_Click(object? sender, EventArgs e)
        {
            ShowComingSoon("Settings");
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

        #endregion
    }
}
