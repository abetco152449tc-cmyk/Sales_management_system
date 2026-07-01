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
        private IPOSView? _view;
        private List<Product> _products = new();
        private List<CartItem> _cart = new();
        private decimal _discountAmount = 0;
        private decimal _taxRate = 0.15m; // 15% VAT

        public POSPresenter(IPOSService posService, IDataAccessService dataService)
        {
            _posService = posService;
            _dataService = dataService;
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
            var tax = subtotal * _taxRate;
            var total = subtotal - _discountAmount + tax;
            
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
                if (!_cart.Any())
                {
                    _view?.ShowMessage("Cart is empty", true);
                    return;
                }

                // Create transaction
                var transaction = new Transaction
                {
                    TransactionNumber = $"TXN-{DateTime.Now:yyyyMMdd-HHmmss}",
                    TransactionDate = DateTime.Now,
                    CashierID = 1, // TODO: Get from current user
                    CashierName = "Current User", // TODO: Get from current user
                    Subtotal = _cart.Sum(item => item.Subtotal),
                    DiscountAmount = _discountAmount,
                    TaxAmount = _cart.Sum(item => item.Subtotal) * _taxRate,
                    TotalAmount = _cart.Sum(item => item.Subtotal) - _discountAmount + (_cart.Sum(item => item.Subtotal) * _taxRate),
                    PaymentMethod = "Cash", // TODO: Get from UI
                    PaymentReference = "",
                    AmountReceived = 0, // TODO: Get from UI
                    ChangeGiven = 0, // TODO: Calculate
                    Status = "Completed",
                    Items = _cart.ToList(),
                    Notes = ""
                };

                var success = await _posService.ProcessTransactionAsync(transaction);
                if (success)
                {
                    _view?.ShowMessage($"Sale processed successfully! Transaction: {transaction.TransactionNumber}");
                    _cart.Clear();
                    UpdateCartDisplay();
                }
                else
                {
                    _view?.ShowMessage("Error processing sale", true);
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
                    CashierID = 1, // TODO: Get from current user
                    CashierName = "Current User", // TODO: Get from current user
                    Subtotal = _cart.Sum(item => item.Subtotal),
                    DiscountAmount = _discountAmount,
                    TaxAmount = _cart.Sum(item => item.Subtotal) * _taxRate,
                    TotalAmount = _cart.Sum(item => item.Subtotal) - _discountAmount + (_cart.Sum(item => item.Subtotal) * _taxRate),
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
                    _posService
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
                var suspendedSalesForm = new frmSuspendedSales(_posService);
                suspendedSalesForm.ShowDialog();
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
                var refundForm = new frmRefundRequest(_posService);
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
