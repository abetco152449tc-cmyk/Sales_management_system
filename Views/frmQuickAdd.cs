using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmQuickAdd : Form
    {
        private readonly IInventoryService _inventoryService;
        private readonly IPOSService _posService;
        private readonly ICurrentUserSession _session;
        private Product? _selectedProduct;

        public frmQuickAdd(IInventoryService inventoryService, IPOSService posService, ICurrentUserSession session)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakePrimary(btnAddAndSell);
            _inventoryService = inventoryService;
            _posService = posService;
            _session = session;
            WireUpEventHandlers();
        }

        private void WireUpEventHandlers()
        {
            this.Load += FrmQuickAdd_Load;
            txtProductName.TextChanged += TxtProductName_TextChanged;
            btnAddAndSell.Click += BtnAddAndSell_Click;
            btnCancel.Click += BtnCancel_Click;
            btnViewSimilar.Click += BtnViewSimilar_Click;
        }

        private void FrmQuickAdd_Load(object? sender, EventArgs e)
        {
            LoadCategories();
            txtProductName.Focus();
        }

        private async void TxtProductName_TextChanged(object? sender, EventArgs e)
        {
            if (txtProductName.Text.Length >= 3)
            {
                await SearchSimilarProducts();
            }
            else
            {
                lblDuplicateWarning.Visible = false;
                btnViewSimilar.Visible = false;
            }
        }

        private async Task SearchSimilarProducts()
        {
            try
            {
                var products = await _inventoryService.GetAllProductsAsync();
                var similarProducts = products.Where(p => 
                    p.ProductName.Contains(txtProductName.Text, StringComparison.OrdinalIgnoreCase))
                    .Take(3).ToList();

                if (similarProducts.Any())
                {
                    var firstSimilar = similarProducts.First();
                    lblDuplicateWarning.Text = $"⚠ Similar product exists: {firstSimilar.ProductName}";
                    lblDuplicateWarning.Visible = true;
                    btnViewSimilar.Visible = true;
                    _selectedProduct = firstSimilar;
                }
                else
                {
                    lblDuplicateWarning.Visible = false;
                    btnViewSimilar.Visible = false;
                    _selectedProduct = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching for similar products: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAddAndSell_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    var product = new Product
                    {
                        ProductName = txtProductName.Text.Trim(),
                        ProductCode = GenerateProductCode(),
                        SellingPrice = numPrice.Value,
                        CategoryID = (int?)cmbCategory.SelectedValue,
                        CurrentStock = 0, // Will be updated when stock is received
                        IsActive = true,
                        IsFlaggedForReview = true, // Flag for admin review
                        CreatedDate = DateTime.Now,
                        CreatedBy = _session.UserId,
                        UnitOfMeasure = cmbUnit.Text
                    };

                    var success = await _inventoryService.CreateProductAsync(product, _session.UserId);
                    if (success)
                    {
                        MessageBox.Show("Product added successfully and flagged for review!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add product", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding product: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnViewSimilar_Click(object? sender, EventArgs e)
        {
            if (_selectedProduct != null)
            {
                MessageBox.Show($"Product Details:\n\nName: {_selectedProduct.ProductName}\n" +
                    $"Code: {_selectedProduct.ProductCode}\nPrice: {CurrencyFormatter.Format(_selectedProduct.SellingPrice)}\n" +
                    $"Category: {_selectedProduct.CategoryName}", "Similar Product Found", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void LoadCategories()
        {
            try
            {
                var categories = await _inventoryService.GetAllCategoriesAsync();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateProductCode()
        {
            return $"QA-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (ProductValidator.IsPlaceholderName(txtProductName.Text))
            {
                MessageBox.Show("Please enter the real product name (e.g. \"Paracetamol 500mg\"), not a placeholder.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbUnit.Text))
            {
                MessageBox.Show("Please select a unit of measure.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUnit.Focus();
                return false;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Price must be greater than 0", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPrice.Focus();
                return false;
            }

            return true;
        }
    }
}
