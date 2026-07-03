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
                var categories = await _inventoryService.GetAllCategoriesAsync();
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

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text)) return;
            try
            {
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
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting category: {ex.Message}");
                }
            }
        }
    }
}


