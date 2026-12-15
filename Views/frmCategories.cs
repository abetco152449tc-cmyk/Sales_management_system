using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmCategories : Form
    {
        private readonly IInventoryService _inventoryService;

        public frmCategories(IInventoryService inventoryService)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            ApplyReferenceLayout();
            _inventoryService = inventoryService;
            this.Load += FrmCategories_Load;
            this.btnAdd.Click += BtnAdd_Click;
            this.btnEdit.Click += BtnEdit_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
        }

        // Selecting a row fills the edit fields so "Edit" updates the visible values instead of
        // forcing the user to retype the name from scratch.
        private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            var row = dgvCategories.SelectedRows[0];
            txtCategoryName.Text = row.Cells[1].Value?.ToString() ?? string.Empty;
            txtDescription.Text = row.Cells[2].Value?.ToString() ?? string.Empty;
            chkActive.Checked = row.Cells[3].Value?.ToString() == "Active";
        }

        private async void FrmCategories_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _inventoryService.GetAllCategoriesAsync(includeInactive: true);
                dgvCategories.Rows.Clear();
                foreach (var c in categories)
                {
                    var row = new DataGridViewRow();
                    row.Tag = c.CategoryID;
                    row.CreateCells(dgvCategories, c.CategoryID, c.CategoryName, c.Description, c.IsActive ? "Active" : "Inactive");
                    dgvCategories.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool NameTaken(string name, int exceptId)
        {
            bool taken = dgvCategories.Rows.Cast<DataGridViewRow>().Any(r => r.Tag is int rowId && rowId != exceptId &&
                string.Equals(r.Cells[1].Value?.ToString()?.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (taken)
                MessageBox.Show($"A category called \"{name.Trim()}\" already exists.", "Category",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            return taken;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Enter a category name.", "Category", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (NameTaken(txtCategoryName.Text, exceptId: 0)) return;
                await _inventoryService.CreateCategoryAsync(txtCategoryName.Text.Trim(), txtDescription.Text.Trim(), chkActive.Checked);
                txtCategoryName.Clear();
                txtDescription.Clear();
                chkActive.Checked = true;
                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}");
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text)) return;
            if (dgvCategories.SelectedRows[0].Tag is not int id) return;
            try
            {
                if (NameTaken(txtCategoryName.Text, exceptId: id)) return;
                await _inventoryService.UpdateCategoryAsync(id, txtCategoryName.Text.Trim(), txtDescription.Text.Trim(), chkActive.Checked);
                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            if (dgvCategories.SelectedRows[0].Tag is not int id) return;
            if (MessageBox.Show("Delete this category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await _inventoryService.DeleteCategoryAsync(id);
                    await LoadCategoriesAsync();
                }
                catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("This category still has products, so it can't be deleted.\n\nMove the products to another category, or untick Active and choose Edit.",
                        "Category In Use", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting category: {ex.Message}");
                }
            }
        }
    }
}


