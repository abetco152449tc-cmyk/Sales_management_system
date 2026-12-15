using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters
{
    public class POSPresenter : IPOSPresenter
    {
        private readonly IPOSService _posService;
        private readonly IDataAccessService _dataService;
        private readonly ICurrentUserSession _session;
        private IPOSView? _view;
        private List<Product> _products = new();
        private List<CartItem> _cart = new();
        private decimal _discountAmount = 0; // recomputed from the Senior/PWD selection on every cart change
        private decimal _taxRate = 0.15m; // 15% VAT
        private bool _busy; // a sale or suspend is being written; ignore repeat clicks / F9

        public POSPresenter(IPOSService posService, IDataAccessService dataService, ICurrentUserSession session)
        {
            _posService = posService;
            _dataService = dataService;
            _session = session;
        }

        public void SetView(IPOSView view)
        {
            _view = view;
            WireUpEventHandlers();
        }

        private void WireUpEventHandlers()
        {
            if (_view == null) return;

            _view.FormLoaded += OnFormLoaded;
            _view.SearchRequested += OnSearchRequested;
            _view.ProductSelected += OnProductSelected;
            _view.ProductQuantityChanged += OnProductQuantityChanged;
            _view.ProductRemoved += OnProductRemoved;
            _view.ScanSubmitted += OnScanSubmitted;
            _view.ProductQuantityAdjusted += OnProductQuantityAdjusted;
            _view.ClearCartRequested += OnClearCartRequested;
            _view.ProcessSaleRequested += OnProcessSaleRequested;
            _view.SuspendSaleRequested += OnSuspendSaleRequested;
            _view.QuickAddRequested += OnQuickAddRequested;
            _view.ViewSuspendedSalesRequested += OnViewSuspendedSalesRequested;
            _view.RefundRequested += OnRefundRequested;
            _view.DiscountChanged += (s, e) => UpdateCartDisplay();
        }

        private async void OnFormLoaded(object? sender, EventArgs e)
        {
            _view?.UpdateCartSummary(0, 0, 0, 0);
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                _view?.SetLoading(true);
                
                // Load recently sold products
                var recentlySold = await _posService.GetRecentlySoldProductsAsync(10);
                _view?.DisplayRecentlySold(recentlySold);

                // Load all products initially
                var products = await _posService.GetProductsByCategoryAsync(null);
                _view?.DisplayProducts(products);
                _products = products;
                _view?.ReapplyFilters();
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error loading data: {ex.Message}", true);
            }
            finally
            {
                _view?.SetLoading(false);
            }
        }

        private async void OnSearchRequested(object? sender, string searchTerm)
        {
            await SearchProductsAsync(searchTerm, "Name");
        }

        public async Task SearchProductsAsync(string searchTerm, string searchMode)
        {
            try
            {
                _view?.SetLoading(true);
                var products = await _posService.SearchProductsAsync(searchTerm, searchMode);
                _view?.DisplayProducts(products);
                _products = products;
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error searching products: {ex.Message}", true);
            }
            finally
            {
                _view?.SetLoading(false);
            }
        }

        private async void OnProductSelected(object? sender, int productId)
        {
            await AddProductToCartAsync(productId, 1);
        }

        public async Task AddProductToCartAsync(int productId, int quantity)
        {
            var product = _products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
            {
                // Added since the list was loaded (e.g. Quick Add): refresh once and look again.
                _products = await _posService.GetProductsByCategoryAsync(null);
                product = _products.FirstOrDefault(p => p.ProductID == productId);
            }
            if (product == null)
            {
                _view?.ShowMessage("Product not found", true);
                return;
            }
            await AddProductAsync(product, quantity);
        }

        /// <summary>Adds <paramref name="quantity"/> of a product, checking stock against what is already in the cart.</summary>
        private async Task<bool> AddProductAsync(Product product, int quantity)
        {
            try
            {
                var existingItem = _cart.FirstOrDefault(item => item.ProductID == product.ProductID);
                int wanted = (existingItem?.Quantity ?? 0) + quantity;

                if (!await _posService.CheckStockAsync(product.ProductID, wanted))
                {
                    _view?.ShowToast(existingItem == null
                        ? $"Insufficient stock for {product.ProductName}"
                        : $"Insufficient stock for {product.ProductName} ({existingItem.Quantity} already in cart)", true);
                    return false;
                }

                if (existingItem != null)
                {
                    existingItem.Quantity = wanted;
                }
                else
                {
                    _cart.Add(new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        ProductCode = product.ProductCode,
                        UnitPrice = product.SellingPrice,
                        Quantity = quantity,
                        AvailableStock = product.CurrentStock,
                        CategoryName = product.CategoryName,
                        Barcode = product.Barcode
                    });
                }

                UpdateCartDisplay();
                return true;
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error adding product to cart: {ex.Message}", true);
                return false;
            }
        }

        /// <summary>Scan / type + Enter: finds the product by barcode, code or name and adds it.</summary>
        private async void OnScanSubmitted(object? sender, string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return;
            try
            {
                if (!ScanInput.TryParse(raw, out int quantity, out string term))
                {
                    _view?.ShowToast("Type a code or name, or quantity*code (e.g. 5*6001234567890)", true);
                    return;
                }

                Product? match = null;
                int ambiguous = 0;
                foreach (var mode in new[] { "Barcode", "Code", "Name" })
                {
                    var found = await _posService.SearchProductsAsync(term, mode);
                    match = ScanInput.Resolve(found, term);
                    if (match != null) break;
                    ambiguous = Math.Max(ambiguous, found.Count);
                }

                if (match == null)
                {
                    _view?.ShowToast(ambiguous > 1
                        ? $"{ambiguous} products match \"{term}\" - type more, or pick one from the list"
                        : $"No product found for \"{term}\"", true);
                    return;
                }

                if (await AddProductAsync(match, quantity))
                    _view?.ShowToast($"Added {quantity} x {match.ProductName}");
            }
            catch (Exception ex)
            {
                _view?.ShowToast($"Error adding product: {ex.Message}", true);
            }
            finally
            {
                _view?.SetFocusToSearch();
            }
        }

        private async void OnProductQuantityAdjusted(object? sender, (int ProductId, int Delta) e)
        {
            var item = _cart.FirstOrDefault(i => i.ProductID == e.ProductId);
            if (item != null) await UpdateCartItemQuantityAsync(e.ProductId, item.Quantity + e.Delta);
        }

        private async void OnProductQuantityChanged(object? sender, int productId)
        {
            var item = _cart.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                await UpdateCartItemQuantityAsync(productId, item.Quantity);
            }
        }

        public async Task UpdateCartItemQuantityAsync(int productId, int quantity)
        {
            try
            {
                if (quantity <= 0)
                {
                    await RemoveProductFromCartAsync(productId);
                    return;
                }

                // Check stock availability
                var hasStock = await _posService.CheckStockAsync(productId, quantity);
                if (!hasStock)
                {
                    _view?.ShowToast("Insufficient stock for this quantity", true);
                    return;
                }

                var item = _cart.FirstOrDefault(i => i.ProductID == productId);
                if (item != null)
                {
                    item.Quantity = quantity;
                    UpdateCartDisplay();
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error updating cart item: {ex.Message}", true);
            }
        }

        private async void OnProductRemoved(object? sender, int productId)
        {
            await RemoveProductFromCartAsync(productId);
        }

        public Task RemoveProductFromCartAsync(int productId)
        {
            try
            {
                var item = _cart.FirstOrDefault(i => i.ProductID == productId);
                if (item != null)
                {
                    _cart.Remove(item);
                    UpdateCartDisplay();
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error removing product from cart: {ex.Message}", true);
            }
            return Task.CompletedTask;
        }

        private void OnClearCartRequested(object? sender, EventArgs e)
        {
            _cart.Clear();
            _view?.ResetDiscount();
            _view?.ClearPaymentFields();
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            _view?.DisplayCart(_cart);

            var subtotal = _cart.Sum(item => item.Subtotal);
            _discountAmount = StatutoryDiscount.Compute(_view?.DiscountType, subtotal);
            var tax = SaleCalculator.ComputeTax(subtotal, _taxRate);
            var total = SaleCalculator.ComputeTotal(subtotal, _discountAmount, tax);

            _view?.UpdateCartSummary(subtotal, _discountAmount, tax, total);
        }

        private async void OnProcessSaleRequested(object? sender, EventArgs e)
        {
            await ProcessSaleAsync();
        }

        public async Task ProcessSaleAsync()
        {
            try
            {
                var view = _view;
                if (view == null || _busy) return;

                if (!_cart.Any())
                {
                    view.ShowMessage("Cart is empty", true);
                    return;
                }

                // Senior Citizen / PWD discount needs the customer's ID number.
                var discountType = StatutoryDiscount.IsStatutory(view.DiscountType) ? view.DiscountType : string.Empty;
                var idError = StatutoryDiscount.ValidateIdNumber(discountType, view.DiscountIdNumber);
                if (idError != null)
                {
                    view.ShowMessage(idError, true);
                    return;
                }

                // Read what the UI actually shows, instead of hardcoding it.
                var subtotal = _cart.Sum(item => item.Subtotal);
                _discountAmount = StatutoryDiscount.Compute(discountType, subtotal);
                var tax = SaleCalculator.ComputeTax(subtotal, _taxRate);
                var total = SaleCalculator.ComputeTotal(subtotal, _discountAmount, tax);
                var paymentMethod = view.SelectedPaymentMethod;

                // Cash is tendered and gets change back; electronic payments settle for the exact total.
                decimal amountReceived;
                decimal change;
                if (paymentMethod == "Cash")
                {
                    amountReceived = view.AmountReceived;
                    if (amountReceived < total)
                    {
                        view.ShowMessage(
                            $"Amount received ({CurrencyFormatter.Format(amountReceived)}) is less than the total " +
                            $"({CurrencyFormatter.Format(total)}).", true);
                        return;
                    }
                    change = SaleCalculator.ComputeChange(amountReceived, total);
                }
                else
                {
                    amountReceived = total;
                    change = 0m;
                }

                var transaction = new Transaction
                {
                    TransactionNumber = $"TXN-{DateTime.Now:yyyyMMdd-HHmmssfff}",
                    TransactionDate = DateTime.Now,
                    CashierID = _session.UserId,
                    CashierName = _session.FullName,
                    Subtotal = subtotal,
                    DiscountAmount = _discountAmount,
                    TaxAmount = tax,
                    TotalAmount = total,
                    PaymentMethod = paymentMethod,
                    PaymentReference = view.PaymentReference,
                    AmountReceived = amountReceived,
                    ChangeGiven = change,
                    Status = "Completed",
                    Items = _cart.ToList(),
                    Notes = "",
                    DiscountType = discountType,
                    DiscountIdNumber = discountType.Length > 0 ? view.DiscountIdNumber.Trim() : string.Empty
                };

                _busy = true;
                bool success;
                try { success = await _posService.ProcessTransactionAsync(transaction); }
                finally { _busy = false; }

                if (success)
                {
                    view.ShowChangeAmount(change);
                    _cart.Clear();
                    view.ResetDiscount();
                    UpdateCartDisplay();
                    view.ClearPaymentFields();
                    // Show the receipt (with View / Print) instead of a bare "success" message.
                    view.ShowReceipt(transaction);
                    await LoadDataAsync(); // stock levels and recently-sold have changed
                    view.SetFocusToSearch();
                }
                else
                {
                    view.ShowMessage("Error processing sale", true);
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error processing sale: {ex.Message}", true);
            }
        }

        private async void OnSuspendSaleRequested(object? sender, EventArgs e)
        {
            await SuspendSaleAsync();
        }

        public async Task SuspendSaleAsync()
        {
            try
            {
                if (_busy) return;
                if (!_cart.Any())
                {
                    _view?.ShowMessage("Cart is empty", true);
                    return;
                }

                // A held sale is stored without discount; it is chosen again when the sale is resumed.
                var subtotal = _cart.Sum(item => item.Subtotal);
                var tax = SaleCalculator.ComputeTax(subtotal, _taxRate);
                var transaction = new Transaction
                {
                    TransactionNumber = $"SUSP-{DateTime.Now:yyyyMMdd-HHmmssfff}",
                    TransactionDate = DateTime.Now,
                    CashierID = _session.UserId,
                    CashierName = _session.FullName,
                    Subtotal = subtotal,
                    TaxAmount = tax,
                    TotalAmount = SaleCalculator.ComputeTotal(subtotal, 0m, tax),
                    // A suspended sale isn't paid yet, but Sales.PaymentMethod is NOT NULL with a
                    // CHECK constraint, so record the currently-selected tender as a placeholder.
                    PaymentMethod = _view?.SelectedPaymentMethod ?? "Cash",
                    Status = "Suspended",
                    Items = _cart.ToList(),
                    Notes = "Suspended sale"
                };

                _busy = true;
                bool success;
                try { success = await _posService.SuspendTransactionAsync(transaction); }
                finally { _busy = false; }

                if (success)
                {
                    _cart.Clear();
                    _view?.ResetDiscount();
                    _view?.ClearPaymentFields();
                    UpdateCartDisplay();
                    _view?.ShowToast("Sale suspended");
                }
                else
                {
                    _view?.ShowMessage("Error suspending sale", true);
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error suspending sale: {ex.Message}", true);
            }
        }

        private async void OnQuickAddRequested(object? sender, EventArgs e)
        {
            await ShowQuickAddDialogAsync();
        }

        public async Task ShowQuickAddDialogAsync()
        {
            try
            {
                using var quickAddForm = new frmQuickAdd(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!),
                    _posService,
                    _session
                );

                if (quickAddForm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening Quick Add dialog: {ex.Message}", true);
            }
        }

        private async void OnViewSuspendedSalesRequested(object? sender, EventArgs e)
        {
            await ShowSuspendedSalesDialogAsync();
        }

        public Task ShowSuspendedSalesDialogAsync()
        {
            try
            {
                // Resuming replaces the cart and consumes the held sale, so don't silently drop items.
                if (_cart.Count > 0 && _view?.Confirm("Resuming a held sale replaces the items now in the cart. Continue?") == false)
                    return Task.CompletedTask;

                using var suspendedSalesForm = new frmSuspendedSales(_posService, _session);
                if (suspendedSalesForm.ShowDialog() == DialogResult.OK
                    && suspendedSalesForm.ResumedTransaction != null)
                {
                    // Load the held sale's items back into the live cart. Replace rather than merge
                    // so the resumed sale reappears exactly as it was suspended.
                    _cart = suspendedSalesForm.ResumedTransaction.Items;
                    UpdateCartDisplay();
                    _view?.ShowToast($"Resumed held sale - {_cart.Count} item(s) in the cart");
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening Suspended Sales dialog: {ex.Message}", true);
            }
            return Task.CompletedTask;
        }

        private async void OnRefundRequested(object? sender, EventArgs e)
        {
            await ShowRefundDialogAsync();
        }

        public async Task ShowRefundDialogAsync()
        {
            try
            {
                using var refundForm = new frmRefundRequest(_posService, _session);
                if (refundForm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening Refund Request dialog: {ex.Message}", true);
            }
        }
    }
}

