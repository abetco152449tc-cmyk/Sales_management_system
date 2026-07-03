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
        private decimal _discountAmount = 0;
        private decimal _taxRate = 0.15m; // 15% VAT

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
            _view.ClearCartRequested += OnClearCartRequested;
            _view.ProcessSaleRequested += OnProcessSaleRequested;
            _view.SuspendSaleRequested += OnSuspendSaleRequested;
            _view.QuickAddRequested += OnQuickAddRequested;
            _view.ViewSuspendedSalesRequested += OnViewSuspendedSalesRequested;
            _view.RefundRequested += OnRefundRequested;
        }

        private async void OnFormLoaded(object? sender, EventArgs e)
        {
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
            try
            {
                // Check stock availability
                var hasStock = await _posService.CheckStockAsync(productId, quantity);
                if (!hasStock)
                {
                    _view?.ShowMessage("Insufficient stock for this product", true);
                    return;
                }

                var product = _products.FirstOrDefault(p => p.ProductID == productId);
                if (product == null)
                {
                    _view?.ShowMessage("Product not found", true);
                    return;
                }

                // Check if product already in cart
                var existingItem = _cart.FirstOrDefault(item => item.ProductID == productId);
                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        ProductCode = product.ProductCode,
                        UnitPrice = product.SellingPrice,
                        Quantity = quantity,
                        AvailableStock = product.CurrentStock,
                        CategoryName = product.CategoryName,
                        Barcode = product.Barcode
                    };
                    _cart.Add(cartItem);
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error adding product to cart: {ex.Message}", true);
            }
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
                    _view?.ShowMessage("Insufficient stock for this quantity", true);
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
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            _view?.DisplayCart(_cart);

            var subtotal = _cart.Sum(item => item.Subtotal);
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
                if (view == null) return;

                if (!_cart.Any())
                {
                    view.ShowMessage("Cart is empty", true);
                    return;
                }

                // Read what the UI actually shows, instead of hardcoding it.
                var subtotal = _cart.Sum(item => item.Subtotal);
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
                    TransactionNumber = $"TXN-{DateTime.Now:yyyyMMdd-HHmmss}",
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
                    Notes = ""
                };

                var success = await _posService.ProcessTransactionAsync(transaction);
                if (success)
                {
                    view.ShowMessage(
                        $"Sale processed successfully! Transaction: {transaction.TransactionNumber}\n" +
                        $"Change: {CurrencyFormatter.Format(change)}");
                    view.ShowChangeAmount(change);
                    _cart.Clear();
                    UpdateCartDisplay();
                    view.ClearPaymentFields();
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
                if (!_cart.Any())
                {
                    _view?.ShowMessage("Cart is empty", true);
                    return;
                }

                var transaction = new Transaction
                {
                    TransactionNumber = $"SUSP-{DateTime.Now:yyyyMMdd-HHmmss}",
                    TransactionDate = DateTime.Now,
                    CashierID = _session.UserId,
                    CashierName = _session.FullName,
                    Subtotal = _cart.Sum(item => item.Subtotal),
                    DiscountAmount = _discountAmount,
                    TaxAmount = SaleCalculator.ComputeTax(_cart.Sum(item => item.Subtotal), _taxRate),
                    TotalAmount = SaleCalculator.ComputeTotal(_cart.Sum(item => item.Subtotal), _discountAmount, SaleCalculator.ComputeTax(_cart.Sum(item => item.Subtotal), _taxRate)),
                    // A suspended sale isn't paid yet, but Sales.PaymentMethod is NOT NULL with a
                    // CHECK constraint, so record the currently-selected tender as a placeholder.
                    PaymentMethod = _view?.SelectedPaymentMethod ?? "Cash",
                    Status = "Suspended",
                    Items = _cart.ToList(),
                    Notes = "Suspended sale"
                };

                var success = await _posService.SuspendTransactionAsync(transaction);
                if (success)
                {
                    _view?.ShowMessage("Sale suspended successfully");
                    _cart.Clear();
                    UpdateCartDisplay();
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

        public Task ShowQuickAddDialogAsync()
        {
            try
            {
                var quickAddForm = new frmQuickAdd(
                    Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IInventoryService>(Program.ServiceProvider!),
                    _posService,
                    _session
                );
                
                if (quickAddForm.ShowDialog() == DialogResult.OK)
                {
                    _view?.ShowMessage("Product added successfully!");
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening Quick Add dialog: {ex.Message}", true);
            }
            return Task.CompletedTask;
        }

        private async void OnViewSuspendedSalesRequested(object? sender, EventArgs e)
        {
            await ShowSuspendedSalesDialogAsync();
        }

        public Task ShowSuspendedSalesDialogAsync()
        {
            try
            {
                var suspendedSalesForm = new frmSuspendedSales(_posService, _session);
                if (suspendedSalesForm.ShowDialog() == DialogResult.OK
                    && suspendedSalesForm.ResumedTransaction != null)
                {
                    // Load the held sale's items back into the live cart. Replace rather than merge
                    // so the resumed sale reappears exactly as it was suspended.
                    _cart = suspendedSalesForm.ResumedTransaction.Items;
                    UpdateCartDisplay();
                    _view?.ShowMessage(
                        $"Resumed sale {suspendedSalesForm.ResumedTransaction.TransactionNumber} — " +
                        $"{_cart.Count} item(s) restored to the cart.");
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

        public Task ShowRefundDialogAsync()
        {
            try
            {
                var refundForm = new frmRefundRequest(_posService, _session);
                refundForm.ShowDialog();
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening Refund Request dialog: {ex.Message}", true);
            }
            return Task.CompletedTask;
        }
    }
}
