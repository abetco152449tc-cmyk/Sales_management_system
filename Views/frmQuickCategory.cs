using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>Tiny dialog to add a product category on the spot (from the product editor).</summary>
    public partial class frmQuickCategory : Form
    {
        private readonly IInventoryService _inventory;
        /// <summary>The new category's id once saved.</summary>
        public int CreatedCategoryId { get; private set; }

        public frmQuickCategory(IInventoryService inventory)
        {
            _inventory = inventory;
            InitializeComponent();
            _btnSave.Click += async (s, e) => await SaveAsync();

            ModernTheme.Apply(this);
            BackColor = Color.White;
            _lblError.ForeColor = ModernTheme.ErrorRed;
            lblName.ForeColor = lblDescription.ForeColor = ModernTheme.TextSecondary;
            _btnSave.BackColor = ModernTheme.PrimaryButton;
            _btnSave.ForeColor = Color.White;
            _btnSave.FlatAppearance.BorderSize = 0;
        }

        private async Task SaveAsync()
        {
            var name = _txtName.Text.Trim();
            if (name.Length < 2) { _lblError.Text = "Enter the category name."; return; }

            _btnSave.Enabled = false;
            try
            {
                var existing = await _inventory.GetAllCategoriesAsync(includeInactive: true);
                var dup = existing.FirstOrDefault(c => string.Equals(c.CategoryName.Trim(), name, StringComparison.OrdinalIgnoreCase));
                if (dup != null)
                {
                    _lblError.Text = $"\"{dup.CategoryName}\" already exists — pick it from the list.";
                    return;
                }
                CreatedCategoryId = await _inventory.CreateCategoryAsync(name, _txtDescription.Text.Trim(), true);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = $"Could not add: {ex.Message}";
            }
            finally
            {
                _btnSave.Enabled = true;
            }
        }
    }
}
