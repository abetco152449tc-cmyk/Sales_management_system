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
        private readonly ComboBox _cmbDiscountType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _txtDiscountId = new() { PlaceholderText = "Senior / PWD ID number (required)", Enabled = false };
        private readonly Label _lblDiscount = new() { AutoSize = true };
        private readonly Label _lblDiscountHint = new() { AutoSize = true };
        private int S(int v) => (int)Math.Round(v * DeviceDpi / 96f);

        public frmPOS(IPOSPresenter presenter)
        {
            InitializeComponent();
            // frmPOS_Load both wires up the control event handlers and fires FormLoaded (which
            // triggers the presenter's initial product load). It was never attached to the Load
            // event, so no products appeared and search/filter controls were dead. Wire it here.
            this.Load += frmPOS_Load;
            _presenter = presenter;
            BuildDiscountUi();
            // Cart/payment pane keeps a fixed, comfortable width; the product list takes the rest.
            splitContainerMain.FixedPanel = FixedPanel.Panel2;
            splitContainerMain.Panel2MinSize = S(440);
            splitContainerMain.Panel1MinSize = S(360);
            lblCashierIdentity.AutoSize = false;
            lblCashierIdentity.Dock = DockStyle.Right;
            lblCashierIdentity.Width = S(460);
            lblCashierIdentity.TextAlign = ContentAlignment.MiddleRight;
            lblCashierIdentity.Padding = new Padding(0, 0, S(20), 0);
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MinimumSize = new Size(1200, 800);
            void FitSplit() { int d = splitContainerMain.Width - S(480); if (d > splitContainerMain.Panel1MinSize) splitContainerMain.SplitterDistance = d; }
            Load += (s, e) => FitSplit();
            splitContainerMain.SizeChanged += (s, e) => FitSplit();
            _presenter.SetView(this);
            ModernTheme.Apply(this);
            StylePosModern();
            ApplyReferenceLayout();
        }


        // Same look as the dashboard.
        private void StylePosModern()
        {
            pnlPosHeader.Height = 56;
            lblPosHeading.Text = "Point of Sale";
            lblPosHeading.Font = new Font("Segoe UI Semibold", 15F);
            lblPosHeading.Location = new Point(20, 13);
            ModernTheme.WhitenHeader(pnlPosHeader, lblPosHeading, lblCashierIdentity);
            lblCashierIdentity.Font = new Font("Segoe UI Semibold", 9.5F);
            BackColor = ModernTheme.PageBackground;
            foreach (var p in new Control[] { splitContainerMain.Panel1, splitContainerMain.Panel2, pnlLeft, pnlRight, pnlRightScroll, pnlRightContent,
                                              pnlSearch, pnlFilters, pnlProducts, pnlPayment, pnlActions, pnlCartSummary, pnlCartHeader, pnlRecentlySold })
                p.BackColor = ModernTheme.PageBackground;
            splitContainerMain.BackColor = ModernTheme.CardBorder;
            foreach (var b in new[] { btnSearch, btnApplyFilters, btnProcessSale }) ModernTheme.MakePrimary(b);
            btnProcessSale.Font = new Font("Segoe UI Semibold", 12F);
            foreach (var b in new[] { btnClearSearch, btnResetFilters, btnSuspendSale, btnQuickAdd, btnSuspendedSales, btnRefund, btnQuick20, btnQuick50, btnQuick100 })
                ModernTheme.MakeSecondary(b);
            ModernTheme.MakeDanger(btnClearCart);
            lblTotal.ForeColor = ModernTheme.AccentBlue;
            lblTotal.Font = new Font("Segoe UI Semibold", 15F);
            lblChange.ForeColor = ModernTheme.AccentBlue;
            grpSearchMode.Text = string.Empty;
        }

        #region Senior Citizen / PWD discount

        // Adds a "Discount" dropdown + ID number box at the top of the cart summary and pushes the
        // existing totals down to make room.
        private void BuildDiscountUi()
        {
            // Positions are assigned in ApplyReferenceLayout (frmPOS.Layout.cs).
            _lblDiscount.Text = "Discount";
            _lblDiscountHint.Text = "Select Senior Citizen or PWD to apply 20%";
            _cmbDiscountType.Items.AddRange(StatutoryDiscount.Types);
            _cmbDiscountType.SelectedIndex = 0;
            _txtDiscountId.Visible = false;
            pnlCartSummary.Controls.AddRange(new Control[] { _lblDiscount, _cmbDiscountType, _txtDiscountId, _lblDiscountHint });

            _cmbDiscountType.SelectedIndexChanged += (s, e) =>
            {
                bool statutory = StatutoryDiscount.IsStatutory(DiscountType);
                _txtDiscountId.Enabled = statutory;
                _txtDiscountId.Visible = statutory;
                _lblDiscountHint.Visible = !statutory;
                _txtDiscountId.PlaceholderText = statutory ? $"{DiscountType} ID number (required)" : string.Empty;
                if (!statutory) _txtDiscountId.Clear();
                DiscountChanged?.Invoke(this, EventArgs.Empty);
            };
        }

        public string DiscountType => StatutoryDiscount.IsStatutory(_cmbDiscountType.SelectedItem as string)
            ? (string)_cmbDiscountType.SelectedItem! : string.Empty;

        public string DiscountIdNumber => _txtDiscountId.Text.Trim();

        public void ResetDiscount()
        {
            if (InvokeRequired) { Invoke(new Action(ResetDiscount)); return; }
            _txtDiscountId.Clear();
            _cmbDiscountType.SelectedIndex = 0;
        }

        public void ShowReceipt(Transaction sale)
        {
            if (InvokeRequired) { Invoke(new Action<Transaction>(ShowReceipt), sale); return; }
            StoreProfile? store = null;
            try
            {
                var settings = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<ISettingsService>(Program.ServiceProvider!);
                // Run off the UI thread: blocking here on the UI context would deadlock the till.
                store = Task.Run(settings.GetStoreProfileAsync).GetAwaiter().GetResult();
            }
            catch { /* receipt still prints without the store header */ }
            using var receipt = new frmReceipt(sale, store);
            receipt.ShowDialog(this);
        }

        public event EventHandler? DiscountChanged;

        #endregion

        private void frmPOS_Load(object? sender, EventArgs e)
        {
            WireUpEventHandlers();
            ShowCashierIdentity();
            ApplyRolePermissions();
            FormClosing += FrmPOS_FormClosing;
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
                    const string reason = "Cashiers can't add products. Ask a manager.";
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
                    lblCashierIdentity.Text = $"{session.FullName}{role}";
                    UpdateAvatar(session.FullName);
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
                categories.Insert(0, new Category { CategoryID = 0, CategoryName = "All categories" });
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                var suppliers = await inventory.GetAllSuppliersAsync();
                suppliers.Insert(0, new Supplier { SupplierID = 0, SupplierName = "All suppliers" });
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

            // Keyboard-first checkout: scan/type + Enter, arrows to pick, +/- on the cart
            txtBarcodeSearch.KeyDown += TxtBarcodeSearch_KeyDown;
            dgvCart.KeyDown += DgvCart_KeyDown;
            dgvProductTiles.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter || dgvProductTiles.CurrentRow?.Tag is not Product p) return;
                e.Handled = e.SuppressKeyPress = true;
                ProductSelected?.Invoke(this, p.ProductID);
            };
            _searchDebounce.Tick += (s, e) => { _searchDebounce.Stop(); RunSearchFromBox(); };
            txtBarcodeSearch.PlaceholderText = "Scan or type, Enter to add  (5*code = qty)";

            // Filter events
            btnApplyFilters.Click += BtnApplyFilters_Click;
            btnResetFilters.Click += BtnResetFilters_Click;

            // Product grid events
            dgvProductTiles.CellClick += DgvProductTiles_CellClick;

            // Recently sold events
            lstRecentlySold.MouseClick += (s, e) => AddRecentlySold(lstRecentlySold.IndexFromPoint(e.Location));
            lstRecentlySold.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) AddRecentlySold(lstRecentlySold.SelectedIndex); };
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
        private readonly System.Windows.Forms.Timer _searchDebounce = new() { Interval = 250 };
        private bool _rowPicked;   // user moved the highlight with the arrow keys since the last keystroke
        private bool _filtered;    // product list currently shows search results

        private void TxtBarcodeSearch_TextChanged(object? sender, EventArgs e)
        {
            _rowPicked = false;
            _searchDebounce.Stop();
            if (txtBarcodeSearch.Text.Length >= 2) _searchDebounce.Start(); // wait for a pause so fast scanner input doesn't race
            else if (_filtered) { _filtered = false; _ = ExecuteAdvancedSearch(string.Empty, "Name"); }
        }

        private void RunSearchFromBox()
        {
            var text = txtBarcodeSearch.Text;
            if (text.Length < 2) return;
            // "5*soap" -> search for "soap"
            var term = ScanInput.TryParse(text, out _, out var t) ? t : text;
            var searchMode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
            _filtered = true;
            _ = ExecuteAdvancedSearch(term, searchMode);
        }

        private void TxtBarcodeSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.SuppressKeyPress = e.Handled = true;
                    _searchDebounce.Stop();
                    SubmitSearchBox();
                    break;
                case Keys.Down:
                case Keys.Up:
                    e.SuppressKeyPress = e.Handled = true;
                    MoveProductSelection(e.KeyCode == Keys.Down ? 1 : -1);
                    break;
                case Keys.Escape:
                    e.SuppressKeyPress = e.Handled = true;
                    ResetSearchBox();
                    break;
            }
        }

        private void SubmitSearchBox()
        {
            var text = txtBarcodeSearch.Text.Trim();
            // An arrow-picked row wins over the typed text ("soap" + Down + Enter adds the highlighted row).
            if (_rowPicked && dgvProductTiles.CurrentRow?.Tag is Product picked)
            {
                ResetSearchBox();
                ProductSelected?.Invoke(this, picked.ProductID);
                return;
            }
            if (text.Length == 0)
            {
                // Empty box + Enter: add the highlighted row, if any.
                if (dgvProductTiles.CurrentRow?.Tag is Product current) ProductSelected?.Invoke(this, current.ProductID);
                return;
            }
            ResetSearchBox();
            ScanSubmitted?.Invoke(this, text);
        }

        private void ResetSearchBox()
        {
            _searchDebounce.Stop();
            txtBarcodeSearch.Clear();
            _rowPicked = false;
            if (_filtered) { _filtered = false; _ = ExecuteAdvancedSearch(string.Empty, "Name"); }
            txtBarcodeSearch.Focus();
        }

        private void MoveProductSelection(int step)
        {
            if (dgvProductTiles.Rows.Count == 0) return;
            int current = dgvProductTiles.CurrentRow?.Index ?? (step > 0 ? -1 : dgvProductTiles.Rows.Count);
            int next = Math.Clamp(current + step, 0, dgvProductTiles.Rows.Count - 1);
            dgvProductTiles.ClearSelection();
            dgvProductTiles.Rows[next].Selected = true;
            dgvProductTiles.CurrentCell = dgvProductTiles.Rows[next].Cells[0];
            _rowPicked = true;
        }

        private void DgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (dgvCart.CurrentRow?.Tag is not CartItem item) return;
            switch (e.KeyCode)
            {
                case Keys.Add: case Keys.Oemplus:
                    e.Handled = true; ProductQuantityAdjusted?.Invoke(this, (item.ProductID, +1)); break;
                case Keys.Subtract: case Keys.OemMinus:
                    e.Handled = true; ProductQuantityAdjusted?.Invoke(this, (item.ProductID, -1)); break;
                case Keys.Delete:
                    e.Handled = true; ProductRemoved?.Invoke(this, item.ProductID); break;
            }
        }

        /// <summary>Checkout shortcuts: F2 = back to the search box, F9 = Process Sale.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2) { txtBarcodeSearch.Focus(); txtBarcodeSearch.SelectAll(); return true; }
            if (keyData == Keys.F9 && btnProcessSale.Enabled) { btnProcessSale.PerformClick(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBarcodeSearch.Text)) RunSearchFromBox();
        }

        private void BtnClearSearch_Click(object? sender, EventArgs e) => ClearSearch();

        private void RbSearchMode_CheckedChanged(object? sender, EventArgs e)
        {
            RunSearchFromBox();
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
                txtBarcodeSearch.Clear();
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
                if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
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
        #endregion

        #region Recently Sold Events
        private void AddRecentlySold(int index)
        {
            if (index >= 0 && index < lstRecentlySold.Items.Count && lstRecentlySold.Items[index] is RecentlySoldEntry entry)
                ProductSelected?.Invoke(this, entry.Product.ProductID);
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
                var nameRect = new Rectangle(e.Bounds.Left + S(16), e.Bounds.Top,
                    e.Bounds.Width - priceWidth - S(40), e.Bounds.Height);
                var priceRect = new Rectangle(e.Bounds.Right - priceWidth - S(20), e.Bounds.Top,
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
            if (_cart.Count == 0) return;
            if (Confirm("Remove all items from the cart?")) ClearCartRequested?.Invoke(this, EventArgs.Empty);
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCart.Rows[e.RowIndex].Tag is not CartItem item) return;
            if (e.ColumnIndex == colCartRemove.Index)
            {
                ProductRemoved?.Invoke(this, item.ProductID);
            }
            else if (e.ColumnIndex == colCartQty.Index)
            {
                int? quantity = PromptQuantity(item);
                if (quantity is int q && q != item.Quantity)
                    ProductQuantityAdjusted?.Invoke(this, (item.ProductID, q - item.Quantity));
            }
        }

        private int? PromptQuantity(CartItem item)
        {
            using var f = new Form
            {
                Text = "Change quantity", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false, BackColor = Color.White,
                ClientSize = new Size(S(320), S(150)), Font = new Font("Segoe UI", 9F)
            };
            var label = new Label { Text = item.ProductName, AutoEllipsis = true, Font = new Font("Segoe UI Semibold", 10F) };
            label.SetBounds(S(20), S(16), S(280), S(24));
            var number = new NumericUpDown { Minimum = 0, Maximum = ScanInput.MaxQuantity, Value = Math.Min(item.Quantity, ScanInput.MaxQuantity), Font = new Font("Segoe UI", 12F) };
            number.SetBounds(S(20), S(48), S(280), S(32));
            var ok = new Button { Text = "Update", DialogResult = DialogResult.OK };
            ok.SetBounds(S(112), S(102), S(90), S(34));
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            cancel.SetBounds(S(210), S(102), S(90), S(34));
            f.Controls.AddRange(new Control[] { label, number, ok, cancel });
            f.AcceptButton = ok; f.CancelButton = cancel;
            ModernTheme.MakePrimary(ok); ModernTheme.MakeSecondary(cancel);
            f.Shown += (s, e) => { number.Focus(); number.Select(0, number.Text.Length); };
            return f.ShowDialog(this) == DialogResult.OK ? (int)number.Value : null;
        }

        private void FrmPOS_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_cart.Count > 0 && e.CloseReason == CloseReason.UserClosing
                && !Confirm("The cart still has items that haven't been paid for or suspended. Discard them and leave?"))
                e.Cancel = true;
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
                if (product.CurrentStock <= product.ReorderLevel)
                {
                    var low = new Font(dgvProductTiles.DefaultCellStyle.Font ?? Font, FontStyle.Bold);
                    foreach (int i in new[] { 0, 1, 2 })
                    {
                        row.Cells[i].Style.ForeColor = ModernTheme.DangerText;
                        if (i != 1) row.Cells[i].Style.Font = low;
                    }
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

            _filtered = true; // force a reload even if nothing was typed
            ResetSearchBox();
        }

        public void ReapplyFilters()
        {
            bool filtering = txtBarcodeSearch.Text.Trim().Length >= 2
                             || (cmbCategory.SelectedValue is int c && c > 0)
                             || (cmbSupplier.SelectedValue is int s && s > 0);
            if (!filtering) return;
            var mode = rbName.Checked ? "Name" : rbBarcode.Checked ? "Barcode" : "Code";
            _ = ExecuteAdvancedSearch(txtBarcodeSearch.Text.Trim(), mode);
        }

        public void DisplayCart(List<CartItem> cartItems)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<CartItem>>(DisplayCart), cartItems);
                return;
            }

            // Keep the same line highlighted so +/- keeps working on it after the redraw.
            int? selectedId = (dgvCart.CurrentRow?.Tag as CartItem)?.ProductID;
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

                int index = dgvCart.Rows.Add(row);
                if (item.ProductID == selectedId) dgvCart.CurrentCell = dgvCart.Rows[index].Cells[0];
            }

            int units = cartItems.Sum(i => i.Quantity);
            lblItemCount.Text = units == 1 ? "1 item" : $"{units} items";
            pnlCartEmpty.Visible = cartItems.Count == 0;
        }

        public void UpdateCartSummary(decimal subtotal, decimal discount, decimal tax, decimal total)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<decimal, decimal, decimal, decimal>(UpdateCartSummary), subtotal, discount, tax, total);
                return;
            }

            _currentTotal = total;
            lblSubtotal.Text = CurrencyFormatter.Format(subtotal);
            lblDiscountAmount.Text = CurrencyFormatter.Format(discount);
            lblTax.Text = CurrencyFormatter.Format(tax);
            lblTotal.Text = CurrencyFormatter.Format(total);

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
            pnlCartEmpty.Visible = true;
            lblSubtotal.Text = CurrencyFormatter.Format(0m);
            lblDiscountAmount.Text = CurrencyFormatter.Format(0m);
            lblTax.Text = CurrencyFormatter.Format(0m);
            lblTotal.Text = CurrencyFormatter.Format(0m);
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

            // A negative "change" means the customer still owes money - say so instead of showing "-₱24.15".
            if (change < 0)
            {
                lblChange.Text = $"Balance due: {CurrencyFormatter.Format(-change)}";
                lblChange.ForeColor = ModernTheme.DangerText;
            }
            else
            {
                lblChange.Text = $"Change: {CurrencyFormatter.Format(change)}";
                lblChange.ForeColor = ModernTheme.SuccessGreen;
            }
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

        public bool Confirm(string question) =>
            MessageBox.Show(this, question, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private readonly Label _toast = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Visible = false, Font = new Font("Segoe UI Semibold", 10F) };
        private readonly System.Windows.Forms.Timer _toastTimer = new() { Interval = 2500 };

        public void ShowToast(string message, bool isError = false)
        {
            if (InvokeRequired) { Invoke(new Action<string, bool>(ShowToast), message, isError); return; }

            if (_toast.Parent == null)
            {
                pnlPosHeader.Controls.Add(_toast);
                _toast.Height = 34;
                _toastTimer.Tick += (s, e) => { _toastTimer.Stop(); _toast.Visible = false; };
                pnlPosHeader.SizeChanged += (s, e) => PlaceToast();
            }
            _toast.Text = message;
            _toast.BackColor = isError ? ModernTheme.DangerLight : ModernTheme.PrimaryLight;
            _toast.ForeColor = isError ? ModernTheme.DangerText : ModernTheme.PrimaryDark;
            PlaceToast();
            _toast.Visible = true;
            _toast.BringToFront();
            _toastTimer.Stop(); _toastTimer.Start();
            if (isError) System.Media.SystemSounds.Beep.Play();
        }

        private void PlaceToast()
        {
            int w = Math.Min(560, Math.Max(240, pnlPosHeader.Width / 3));
            _toast.Width = w;
            _toast.Location = new Point((pnlPosHeader.Width - w) / 2, (pnlPosHeader.Height - _toast.Height) / 2);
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
        public event EventHandler<string>? ScanSubmitted;
        public event EventHandler<(int ProductId, int Delta)>? ProductQuantityAdjusted;
        public event EventHandler? ClearCartRequested;
        public event EventHandler? ProcessSaleRequested;
        public event EventHandler? SuspendSaleRequested;
        public event EventHandler? QuickAddRequested;
        public event EventHandler? ViewSuspendedSalesRequested;
        public event EventHandler? RefundRequested;
        #endregion
    }
}
