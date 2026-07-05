using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmPOS : Form, IPOSView
    {
        private readonly IPOSPresenter _presenter;
        private List<Product> _products = new();
        private List<CartItem> _cart = new();
        private decimal _currentTotal = 0m; // latest cart total (incl. tax/discount) for live change display
        private readonly ToolTip _roleToolTip = new ToolTip(); // explains role-gated (disabled) controls

        public frmPOS(IPOSPresenter presenter)
        {
            InitializeComponent();
            // frmPOS_Load both wires up the control event handlers and fires FormLoaded (which
            // triggers the presenter's initial product load). It was never attached to the Load
            // event, so no products appeared and search/filter controls were dead. Wire it here.
            this.Load += frmPOS_Load;
            _presenter = presenter;
            _presenter.SetView(this);
        }

        private void frmPOS_Load(object? sender, EventArgs e)
        {
            WireUpEventHandlers();
            ShowCashierIdentity();
            ApplyRolePermissions();
            FormLoaded?.Invoke(this, EventArgs.Empty);
            // Load recently sold via presenter already; additionally ensure focus and prompt
            SetFocusToSearch();
        }

        // Phase 8 (RBAC): a few POS actions carry real business risk if a cashier performs them
        // unsupervised. Creating a product (Quick Add) is an inventory-management task, so it is
        // restricted to administrators. The control is disabled (not hidden) so the layout is
        // preserved and a tooltip explains why. See RolePolicy for the single source of truth.
        private void ApplyRolePermissions()
        {
            try
            {
                var session = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<ICurrentUserSession>(Program.ServiceProvider!);
                if (!RolePolicy.CanCreateProduct(session.Role))
                {
                    btnQuickAdd.Enabled = false;
                    const string reason = "Adding products is restricted to administrators.";
                    _roleToolTip.SetToolTip(btnQuickAdd, reason);
                    // A disabled control never fires the mouse events SetToolTip relies on, so the
                    // tip above would never actually appear on hover. Attach the fallback that shows
                    // it manually by hit-testing on the parent. (Phase 9, Task 0.)
                    DisabledControlTooltip.Attach(_roleToolTip, btnQuickAdd, reason);
                }
            }
            catch
            {
                // If the session can't be read, leave controls in their default (enabled) state.
            }
        }

        // A cashier logs straight into POS with no dashboard, so surface who is signed in.
        // Reads the shared ICurrentUserSession populated at login (Phase 5a).
        private void ShowCashierIdentity()
        {
            try
            {
                var session = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<ICurrentUserSession>(Program.ServiceProvider!);
                if (session.IsAuthenticated)
                {
                    var role = string.IsNullOrWhiteSpace(session.Role) ? "" : $" ({session.Role})";
                    lblCashierIdentity.Text = $"👤 {session.FullName}{role}";
                }
                else
                {
                    lblCashierIdentity.Text = "";
                }
            }
            catch
            {
                lblCashierIdentity.Text = "";
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                var inventory = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!);
                var categories = await inventory.GetAllCategoriesAsync();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                var suppliers = await inventory.GetAllSuppliersAsync();
                cmbSupplier.DataSource = suppliers;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
            }
            catch { }
        }

        private void WireUpEventHandlers()
        {
            // Search events
            txtBarcodeSearch.TextChanged += TxtBarcodeSearch_TextChanged;
            btnSearch.Click += BtnSearch_Click;
            btnClearSearch.Click += BtnClearSearch_Click;
            rbName.CheckedChanged += RbSearchMode_CheckedChanged;
            rbBarcode.CheckedChanged += RbSearchMode_CheckedChanged;
            rbCode.CheckedChanged += RbSearchMode_CheckedChanged;

            // Filter events
            btnApplyFilters.Click += BtnApplyFilters_Click;
            btnResetFilters.Click += BtnResetFilters_Click;

            // Product grid events
            dgvProductTiles.CellClick += DgvProductTiles_CellClick;
            dgvProductTiles.CellDoubleClick += DgvProductTiles_CellDoubleClick;

            // Recently sold events
            lstRecentlySold.SelectedIndexChanged += LstRecentlySold_SelectedIndexChanged;
            lstRecentlySold.DrawItem += LstRecentlySold_DrawItem;

            // Cart events
            btnClearCart.Click += BtnClearCart_Click;
            dgvCart.CellClick += DgvCart_CellClick;

            // Payment events
            rbCash.CheckedChanged += RbPaymentMethod_CheckedChanged;
            rbMobileMoney.CheckedChanged += RbPaymentMethod_CheckedChanged;
            rbCard.CheckedChanged += RbPaymentMethod_CheckedChanged;
            numAmountReceived.ValueChanged += NumAmountReceived_ValueChanged;
            numAmountReceived.TextChanged += NumAmountReceived_TextChanged;

            // Quick amount buttons
            btnQuick20.Click += BtnQuickAmount_Click;
            btnQuick50.Click += BtnQuick50_Click;
            btnQuick100.Click += BtnQuick100_Click;

            // Action buttons
            btnProcessSale.Click += BtnProcessSale_Click;
            btnSuspendSale.Click += BtnSuspendSale_Click;
            btnQuickAdd.Click += BtnQuickAdd_Click;
            btnSuspendedSales.Click += BtnSuspendedSales_Click;
            btnRefund.Click += BtnRefund_Click;
        }

        #region Search Events
        private void TxtBarcodeSearch_TextChanged(object? sender, EventArgs e)
        {
            if (txtBarcodeSearch.Text.Length >= 2)
            {
                var searchMode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
                _ = ExecuteAdvancedSearch(txtBarcodeSearch.Text, searchMode);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBarcodeSearch.Text))
            {
                var searchMode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
                _ = ExecuteAdvancedSearch(txtBarcodeSearch.Text, searchMode);
            }
        }

        private void BtnClearSearch_Click(object? sender, EventArgs e)
        {
            txtBarcodeSearch.Clear();
            ClearSearch();
        }

        private void RbSearchMode_CheckedChanged(object? sender, EventArgs e)
        {
            if (txtBarcodeSearch.Text.Length >= 2)
            {
                var searchMode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
                _ = ExecuteAdvancedSearch(txtBarcodeSearch.Text, searchMode);
            }
        }
        #endregion

        #region Filter Events
        private async void BtnApplyFilters_Click(object? sender, EventArgs e)
        {
            try
            {
                var posService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IPOSService>(Program.ServiceProvider!);
                int? categoryId = (cmbCategory.DataSource != null && cmbCategory.SelectedValue is int cid && cid > 0) ? cid : null;
                int? supplierId = (cmbSupplier.DataSource != null && cmbSupplier.SelectedValue is int sid && sid > 0) ? sid : null;
                var searchMode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
                var searchTerm = txtBarcodeSearch.Text.Trim();

                SetLoading(true);
                var products = await posService.SearchProductsAdvancedAsync(searchTerm, searchMode, categoryId, supplierId, null);
                DisplayProducts(products);
                SetLoading(false);
            }
            catch (Exception ex)
            {
                SetLoading(false);
                ShowMessage($"Error applying filters: {ex.Message}", true);
            }
        }

        private async void BtnResetFilters_Click(object? sender, EventArgs e)
        {
            try
            {
                cmbCategory.SelectedIndex = 0;
                cmbSupplier.SelectedIndex = 0;
                SetLoading(true);
                var posService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IPOSService>(Program.ServiceProvider!);
                var products = await posService.SearchProductsAdvancedAsync(string.Empty, "Name", null, null, null);
                DisplayProducts(products);
                SetLoading(false);
            }
            catch (Exception ex)
            {
                SetLoading(false);
                ShowMessage($"Error resetting filters: {ex.Message}", true);
            }
        }

        private async Task ExecuteAdvancedSearch(string term, string mode)
        {
            try
            {
                var posService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IPOSService>(Program.ServiceProvider!);
                int? categoryId = (cmbCategory.DataSource != null && cmbCategory.SelectedValue is int cid && cid > 0) ? cid : null;
                int? supplierId = (cmbSupplier.DataSource != null && cmbSupplier.SelectedValue is int sid && sid > 0) ? sid : null;
                SetLoading(true);
                var products = await posService.SearchProductsAdvancedAsync(term, mode, categoryId, supplierId, null);
                DisplayProducts(products);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error searching products: {ex.Message}", true);
            }
            finally
            {
                SetLoading(false);
            }
        }
        #endregion

        #region Product Grid Events
        private void DgvProductTiles_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductTiles.Rows[e.RowIndex].Tag is Product product)
            {
                ProductSelected?.Invoke(this, product.ProductID);
            }
        }

        private void DgvProductTiles_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductTiles.Rows[e.RowIndex].Tag is Product product)
            {
                // TODO: Show quantity dialog
                ProductSelected?.Invoke(this, product.ProductID);
            }
        }
        #endregion

        #region Recently Sold Events
        private void LstRecentlySold_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstRecentlySold.SelectedItem is RecentlySoldEntry entry)
            {
                ProductSelected?.Invoke(this, entry.Product.ProductID);
            }
        }

        // Owner-draw each entry so it spans the full width of the (wide) panel: product name on the
        // left, price aligned to the right edge. A plain ListBox left-aligned every short line,
        // leaving the rest of the row blank so the panel looked like a narrow column of text.
        private void LstRecentlySold_DrawItem(object? sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= lstRecentlySold.Items.Count) return;

            if (lstRecentlySold.Items[e.Index] is RecentlySoldEntry entry)
            {
                const int priceWidth = 120;
                var nameRect = new Rectangle(e.Bounds.Left + 6, e.Bounds.Top,
                    e.Bounds.Width - priceWidth - 12, e.Bounds.Height);
                var priceRect = new Rectangle(e.Bounds.Right - priceWidth - 6, e.Bounds.Top,
                    priceWidth, e.Bounds.Height);

                TextRenderer.DrawText(e.Graphics, entry.Product.ProductName, e.Font, nameRect, e.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, CurrencyFormatter.Format(entry.Product.SellingPrice), e.Font, priceRect, e.ForeColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
            e.DrawFocusRectangle();
        }
        #endregion

        #region Cart Events
        private void BtnClearCart_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear the cart?", "Clear Cart", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearCartRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Rows[e.RowIndex].Tag is CartItem item)
            {
                if (e.ColumnIndex == 4) // Remove button column
                {
                    ProductRemoved?.Invoke(this, item.ProductID);
                }
                else if (e.ColumnIndex == 2) // Quantity column
                {
                    // TODO: Show quantity edit dialog
                    ProductQuantityChanged?.Invoke(this, item.ProductID);
                }
            }
        }
        #endregion

        #region Payment Events
        private void RbPaymentMethod_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbCash.Checked)
            {
                SetPaymentMethod("Cash");
                pnlCashPayment.Visible = true;
                pnlMoMoPayment.Visible = false;
                pnlCardPayment.Visible = false;
            }
            else if (rbMobileMoney.Checked)
            {
                SetPaymentMethod("MobileMoney");
                pnlCashPayment.Visible = false;
                pnlMoMoPayment.Visible = true;
                pnlCardPayment.Visible = false;
            }
            else if (rbCard.Checked)
            {
                SetPaymentMethod("Card");
                pnlCashPayment.Visible = false;
                pnlMoMoPayment.Visible = false;
                pnlCardPayment.Visible = true;
            }
        }

        private void NumAmountReceived_ValueChanged(object? sender, EventArgs e)
        {
            // Change is against the real total (incl. tax/discount), matching what gets recorded.
            var change = SaleCalculator.ComputeChange(numAmountReceived.Value, _currentTotal);
            ShowChangeAmount(change);
        }

        private void NumAmountReceived_TextChanged(object? sender, EventArgs e)
        {
            // NumericUpDown.ValueChanged does NOT fire on raw keystrokes — Value is only committed
            // when the control validates (focus leaves / spinner / programmatic set), so the live
            // "Change:" label was stale while the cashier typed. Parse the in-progress text so the
            // change updates in real time as digits are entered.
            if (decimal.TryParse(numAmountReceived.Text, out var received))
            {
                ShowChangeAmount(SaleCalculator.ComputeChange(received, _currentTotal));
            }
        }
        #endregion

        #region Quick Amount Events
        private void BtnQuickAmount_Click(object? sender, EventArgs e)
        {
            numAmountReceived.Value = 20;
        }

        private void BtnQuick50_Click(object? sender, EventArgs e)
        {
            numAmountReceived.Value = 50;
        }

        private void BtnQuick100_Click(object? sender, EventArgs e)
        {
            numAmountReceived.Value = 100;
        }
        #endregion

        #region Action Button Events
        private void BtnProcessSale_Click(object? sender, EventArgs e)
        {
            ProcessSaleRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnSuspendSale_Click(object? sender, EventArgs e)
        {
            SuspendSaleRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnQuickAdd_Click(object? sender, EventArgs e)
        {
            QuickAddRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnSuspendedSales_Click(object? sender, EventArgs e)
        {
            ViewSuspendedSalesRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnRefund_Click(object? sender, EventArgs e)
        {
            RefundRequested?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region IPOSView Implementation
        public void DisplayProducts(List<Product> products)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<Product>>(DisplayProducts), products);
                return;
            }

            _products = products;
            dgvProductTiles.Rows.Clear();

            foreach (var product in products)
            {
                var row = new DataGridViewRow();
                row.Tag = product;
                row.CreateCells(dgvProductTiles, 
                    product.ProductName,
                    CurrencyFormatter.Format(product.SellingPrice),
                    $"{product.CurrentStock} units",
                    product.CategoryName);

                // Color coding for stock levels
                if (product.CurrentStock < 10)
                {
                    row.Cells[0].Style.ForeColor = Color.Red;
                }
                else if (product.CurrentStock < 20)
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                }

                dgvProductTiles.Rows.Add(row);
            }
        }

        public void DisplayRecentlySold(List<Product> products)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<Product>>(DisplayRecentlySold), products);
                return;
            }

            lstRecentlySold.Items.Clear();
            foreach (var product in products)
            {
                // Wrap each product so the ListBox renders a readable line instead of the
                // fully-qualified type name (the previous binding added raw Product objects,
                // which have no ToString override, so it showed
                // "InventoryAndSalesManagementSystem.Models.Product").
                lstRecentlySold.Items.Add(new RecentlySoldEntry(product));
            }
        }

        // Display projection for the Recently Sold list. Keeps the underlying Product so a
        // click can still re-add it to the cart, while ToString() controls what the user sees.
        private sealed class RecentlySoldEntry
        {
            public Product Product { get; }
            public RecentlySoldEntry(Product product) => Product = product;
            public override string ToString() =>
                $"{Product.ProductName}  —  {CurrencyFormatter.Format(Product.SellingPrice)}";
        }

        public void SetLoading(bool isLoading)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(SetLoading), isLoading);
                return;
            }

            progressBar.Visible = isLoading;
            dgvProductTiles.Enabled = !isLoading;
        }

        public void ShowStockAlert(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(ShowStockAlert), message);
                return;
            }

            lblStockAlert.Text = message;
            lblStockAlert.Visible = !string.IsNullOrEmpty(message);
        }

        public void ClearSearch()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearSearch));
                return;
            }

            txtBarcodeSearch.Clear();
            dgvProductTiles.Rows.Clear();
        }

        public void DisplayCart(List<CartItem> cartItems)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<CartItem>>(DisplayCart), cartItems);
                return;
            }

            _cart = cartItems;
            dgvCart.Rows.Clear();

            foreach (var item in cartItems)
            {
                var row = new DataGridViewRow();
                row.Tag = item;
                row.CreateCells(dgvCart,
                    item.ProductName,
                    CurrencyFormatter.Format(item.UnitPrice),
                    item.Quantity,
                    CurrencyFormatter.Format(item.Subtotal));

                dgvCart.Rows.Add(row);
            }

            lblItemCount.Text = $"{cartItems.Count} items";
        }

        public void UpdateCartSummary(decimal subtotal, decimal discount, decimal tax, decimal total)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<decimal, decimal, decimal, decimal>(UpdateCartSummary), subtotal, discount, tax, total);
                return;
            }

            _currentTotal = total;
            lblSubtotal.Text = $"Subtotal: {CurrencyFormatter.Format(subtotal)}";
            lblDiscountAmount.Text = $"Discount (-): {CurrencyFormatter.Format(discount)}";
            lblTax.Text = $"Tax: {CurrencyFormatter.Format(tax)}";
            lblTotal.Text = $"TOTAL: {CurrencyFormatter.Format(total)}";

            // Keep the live "Change:" display in sync when the cart (and thus the total) changes
            // after an amount has already been entered — otherwise the change stays stale until the
            // cashier re-touches the amount field.
            if (decimal.TryParse(numAmountReceived.Text, out var received))
            {
                ShowChangeAmount(SaleCalculator.ComputeChange(received, _currentTotal));
            }
        }

        public void ClearCart()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearCart));
                return;
            }

            dgvCart.Rows.Clear();
            lblItemCount.Text = "0 items";
            lblSubtotal.Text = $"Subtotal: {CurrencyFormatter.Format(0m)}";
            lblDiscountAmount.Text = $"Discount (-): {CurrencyFormatter.Format(0m)}";
            lblTax.Text = $"Tax: {CurrencyFormatter.Format(0m)}";
            lblTotal.Text = $"TOTAL: {CurrencyFormatter.Format(0m)}";
        }

        public void ShowCartMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(ShowCartMessage), message);
                return;
            }

            // TODO: Show cart message in UI
        }

        public void SetPaymentMethod(string method)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(SetPaymentMethod), method);
                return;
            }

            // Payment method is set via radio button events
        }

        public void ShowChangeAmount(decimal change)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<decimal>(ShowChangeAmount), change);
                return;
            }

            lblChange.Text = $"Change: {CurrencyFormatter.Format(change)}";
        }

        public void ClearPaymentFields()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearPaymentFields));
                return;
            }

            numAmountReceived.Value = 0;
            txtMoMoReference.Clear();
            txtCardReference.Clear();
            txtCardLastFour.Clear();
        }

        // Read the actual payment selection so the presenter records what the cashier chose,
        // rather than the old hardcoded Cash / 0 / 0 values. Values match the Sales.PaymentMethod
        // CHECK constraint ('Cash', 'MobileMoney', 'Card').
        public string SelectedPaymentMethod =>
            rbMobileMoney.Checked ? "MobileMoney" : rbCard.Checked ? "Card" : "Cash";

        public decimal AmountReceived => numAmountReceived.Value;

        public string PaymentReference =>
            rbMobileMoney.Checked ? txtMoMoReference.Text.Trim()
            : rbCard.Checked ? txtCardReference.Text.Trim()
            : string.Empty;

        public void ShowMessage(string message, bool isError = false)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, bool>(ShowMessage), message, isError);
                return;
            }

            MessageBox.Show(message, isError ? "Error" : "Information", 
                MessageBoxButtons.OK, isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void SetFocusToSearch()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(SetFocusToSearch));
                return;
            }

            txtBarcodeSearch.Focus();
        }

        // Events
        public event EventHandler? FormLoaded;
        public event EventHandler<string>? SearchRequested;
        public event EventHandler<int>? ProductSelected;
        public event EventHandler<int>? ProductQuantityChanged;
        public event EventHandler<int>? ProductRemoved;
        public event EventHandler? ClearCartRequested;
        public event EventHandler? ProcessSaleRequested;
        public event EventHandler? SuspendSaleRequested;
        public event EventHandler? QuickAddRequested;
        public event EventHandler? ViewSuspendedSalesRequested;
        public event EventHandler? RefundRequested;
        #endregion
    }
}
