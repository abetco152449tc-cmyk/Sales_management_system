using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters
{
    public class InventoryPresenter : IInventoryPresenter
    {
        private IInventoryView? _view;
        private readonly IInventoryService _inventoryService;
        private readonly ICurrentUserSession _session;

        public InventoryPresenter(IInventoryService inventoryService, ICurrentUserSession session)
        {
            _inventoryService = inventoryService;
            _session = session;
        }

        public void SetView(IInventoryView view)
        {
            _view = view;
            _view.FormLoaded += OnFormLoaded;
            _view.SearchRequested += OnSearchRequested;
            _view.AddProductClicked += OnAddProductClicked;
            _view.EditProductClicked += OnEditProductClicked;
            _view.DeleteProductClicked += OnDeleteProductClicked;
            _view.RefreshRequested += OnRefreshRequested;
        }

        private async void OnFormLoaded(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            if (_view == null) return;
            
            _view.SetLoading(true);
            try
            {
                var products = await _inventoryService.GetAllProductsAsync();
                var categories = await _inventoryService.GetAllCategoriesAsync();
                
                _view.DisplayProducts(products);
                _view.DisplayCategories(categories);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error loading data: {ex.Message}", MessageType.Error);
            }
            finally
            {
                _view.SetLoading(false);
            }
        }

        private async void OnSearchRequested(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private void OnAddProductClicked(object? sender, EventArgs e)
        {
            MessageBox.Show("Add Product dialog coming next!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnEditProductClicked(object? sender, int productId)
        {
            MessageBox.Show($"Edit Product {productId} coming next!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void OnDeleteProductClicked(object? sender, int productId)
        {
            var result = MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _inventoryService.DeleteProductAsync(productId, _session.UserId);
                    await LoadDataAsync();
                    _view?.ShowMessage("Product deleted successfully", MessageType.Success);
                }
                catch (Exception ex)
                {
                    _view?.ShowMessage($"Error deleting product: {ex.Message}", MessageType.Error);
                }
            }
        }

        private async void OnRefreshRequested(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }
    }
}
