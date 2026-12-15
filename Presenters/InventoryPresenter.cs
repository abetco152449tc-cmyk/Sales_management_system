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
            _view.DuplicateProductClicked += OnDuplicateProductClicked;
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
                
                _view.DisplayCategories(categories);
                _view.DisplayProducts(products);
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

        private async void OnAddProductClicked(object? sender, EventArgs e)
        {
            using var editor = new frmProductEditor(_inventoryService, _session);
            editor.PrepareForAdd();
            if (editor.ShowDialog() == DialogResult.OK)
            {
                await LoadDataAsync();
                _view?.ShowMessage("Product saved successfully", MessageType.Success);
            }
        }

        private async void OnEditProductClicked(object? sender, int productId)
        {
            await OpenEditorForExistingAsync(productId, duplicate: false);
        }

        private async void OnDuplicateProductClicked(object? sender, int productId)
        {
            await OpenEditorForExistingAsync(productId, duplicate: true);
        }

        // Shared path for Edit and Duplicate: both need the full product record first, then open the
        // editor in the matching mode and refresh the grid if anything was saved.
        private async Task OpenEditorForExistingAsync(int productId, bool duplicate)
        {
            try
            {
                var product = await _inventoryService.GetProductByIdAsync(productId);
                if (product == null)
                {
                    _view?.ShowMessage("That product could no longer be found. It may have been removed.", MessageType.Error);
                    return;
                }

                using var editor = new frmProductEditor(_inventoryService, _session);
                if (duplicate)
                    editor.PrepareForDuplicate(product);
                else
                    editor.PrepareForEdit(product);

                if (editor.ShowDialog() == DialogResult.OK)
                {
                    await LoadDataAsync();
                    _view?.ShowMessage("Product saved successfully", MessageType.Success);
                }
            }
            catch (Exception ex)
            {
                _view?.ShowMessage($"Error opening product: {ex.Message}", MessageType.Error);
            }
        }

        private async void OnDeleteProductClicked(object? sender, int productId)
        {
            var result = MessageBox.Show("Deactivate this product?\n\nIt will no longer be sold. Its sales history is kept, and you can reactivate it by editing it.",
                "Deactivate product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _inventoryService.DeleteProductAsync(productId, _session.UserId);
                    await LoadDataAsync();
                    _view?.ShowMessage("Product deactivated", MessageType.Success);
                }
                catch (Exception ex)
                {
                    _view?.ShowMessage($"Error deactivating product: {ex.Message}", MessageType.Error);
                }
            }
        }

        private async void OnRefreshRequested(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }
    }
}
