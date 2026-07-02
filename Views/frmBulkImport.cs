using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmBulkImport : Form
    {
        private readonly IBulkOperationsService _bulkService;
        private readonly ICurrentUserSession _session;
        private string _selectedFilePath = string.Empty;

        public frmBulkImport(IBulkOperationsService bulkService, ICurrentUserSession session)
        {
            InitializeComponent();
            _bulkService = bulkService;
            _session = session;
            WireUpEventHandlers();
        }

        private void WireUpEventHandlers()
        {
            this.Load += FrmBulkImport_Load;
            btnSelectFile.Click += BtnSelectFile_Click;
            btnImport.Click += BtnImport_Click;
            btnCancel.Click += BtnCancel_Click;
            btnDownloadTemplate.Click += BtnDownloadTemplate_Click;
        }

        private void FrmBulkImport_Load(object? sender, EventArgs e)
        {
            // Initialize form
            lblSelectedFile.Text = "No file selected";
            btnImport.Enabled = false;
        }

        private void BtnSelectFile_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|CSV Files (*.csv)|*.csv",
                Title = "Select Import File"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _selectedFilePath = openFileDialog.FileName;
                lblSelectedFile.Text = Path.GetFileName(_selectedFilePath);
                btnImport.Enabled = true;
                
                // Show file info
                var fileInfo = new FileInfo(_selectedFilePath);
                lblFileInfo.Text = $"Size: {fileInfo.Length / 1024} KB | Modified: {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm}";
            }
        }

        private async void BtnImport_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedFilePath))
            {
                MessageBox.Show("Please select a file to import.", "No File Selected", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnImport.Enabled = false;
                progressBar.Visible = true;
                lblStatus.Text = "Importing products...";

                var importedBy = string.IsNullOrWhiteSpace(_session.FullName) ? _session.Username : _session.FullName;
                var result = await _bulkService.ImportProductsFromFileAsync(_selectedFilePath, importedBy);

                progressBar.Visible = false;
                btnImport.Enabled = true;

                // Show results
                var message = $"Import completed!\n\n" +
                    $"Total Rows: {result.TotalRows}\n" +
                    $"Successful: {result.SuccessCount}\n" +
                    $"Failed: {result.FailedCount}\n" +
                    $"Status: {result.Status}";

                if (result.FailedCount > 0)
                {
                    message += $"\n\nErrors:\n{string.Join("\n", result.ErrorMessages.Take(5))}";
                    if (result.ErrorMessages.Count > 5)
                    {
                        message += $"\n... and {result.ErrorMessages.Count - 5} more errors.";
                    }
                }

                MessageBox.Show(message, "Import Results", MessageBoxButtons.OK, 
                    result.FailedCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                if (result.SuccessCount > 0)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                progressBar.Visible = false;
                btnImport.Enabled = true;
                MessageBox.Show($"Import failed: {ex.Message}", "Import Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnDownloadTemplate_Click(object? sender, EventArgs e)
        {
            try
            {
                // Create template data
                var templateProducts = new List<Product>
                {
                    new Product
                    {
                        ProductName = "Sample Product 1",
                        ProductCode = "SP001",
                        CategoryID = 1,
                        SupplierID = 1,
                        CostPrice = 10.00m,
                        SellingPrice = 15.00m,
                        CurrentStock = 100,
                        UnitOfMeasure = "Pieces",
                        Barcode = "1234567890123",
                        IsActive = true
                    },
                    new Product
                    {
                        ProductName = "Sample Product 2",
                        ProductCode = "SP002",
                        CategoryID = 1,
                        SupplierID = 1,
                        CostPrice = 20.00m,
                        SellingPrice = 30.00m,
                        CurrentStock = 50,
                        UnitOfMeasure = "Boxes",
                        Barcode = "1234567890124",
                        IsActive = true
                    }
                };

                // Export template
                var templateBytes = _bulkService.ExportProductsAsync("Excel", true, true, false).Result;
                
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = "Product_Import_Template.xlsx",
                    Title = "Save Template"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, templateBytes);
                    MessageBox.Show("Template downloaded successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading template: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
