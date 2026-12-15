using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmSuppliers : Form
    {
        private readonly IInventoryService _inventoryService;

        public frmSuppliers(IInventoryService inventoryService)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            ApplyReferenceLayout();
            _inventoryService = inventoryService;
            this.Load += FrmSuppliers_Load;
            this.btnAdd.Click += BtnAdd_Click;
            this.btnEdit.Click += BtnEdit_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.dgvSuppliers.SelectionChanged += DgvSuppliers_SelectionChanged;
        }

        // Selecting a row fills the name box so "Edit" updates the shown supplier rather than
        // requiring the name to be retyped.
        private void DgvSuppliers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            txtSupplierName.Text = dgvSuppliers.SelectedRows[0].Cells[1].Value?.ToString() ?? string.Empty;
        }

        private async void FrmSuppliers_Load(object? sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private async Task LoadSuppliersAsync()
        {
            try
            {
                var suppliers = await _inventoryService.GetAllSuppliersAsync();
                dgvSuppliers.Rows.Clear();
                foreach (var s in suppliers)
                {
                    var row = new DataGridViewRow();
                    row.Tag = s.SupplierID;
                    row.CreateCells(dgvSuppliers, s.SupplierID, s.SupplierName);
                    dgvSuppliers.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading suppliers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text)) return;
            try
            {
                await _inventoryService.CreateSupplierAsync(txtSupplierName.Text.Trim());
                txtSupplierName.Clear();
                await LoadSuppliersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding supplier: {ex.Message}");
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text)) return;
            if (dgvSuppliers.SelectedRows[0].Tag is not int id) return;
            try
            {
                await _inventoryService.UpdateSupplierAsync(id, txtSupplierName.Text.Trim());
                txtSupplierName.Clear();
                await LoadSuppliersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating supplier: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            if (dgvSuppliers.SelectedRows[0].Tag is not int id) return;
            if (MessageBox.Show("Delete this supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await _inventoryService.DeleteSupplierAsync(id);
                    await LoadSuppliersAsync();
                }
                catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("This supplier is linked to products, so it can't be deleted.\n\nChange those products' supplier first.",
                        "Supplier In Use", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting supplier: {ex.Message}");
                }
            }
        }
    }
}


