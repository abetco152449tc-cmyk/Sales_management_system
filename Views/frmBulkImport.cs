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
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakePrimary(btnImport);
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
                Filter = "CSV files (*.csv)|*.csv",
                Title = "Select Import File"
            };

            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                _selectedFilePath = openFileDialog.FileName;
                lblSelectedFile.Text = Path.GetFileName(_selectedFilePath);
                lblStatus.Text = string.Empty;
                btnImport.Enabled = true;

                // Show file info
                var fileInfo = new FileInfo(_selectedFilePath);
                lblFileInfo.Text = $"Size: {Math.Max(1, fileInfo.Length / 1024)} KB  |  Modified: {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm}";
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

                var result = await _bulkService.ImportProductsFromFileAsync(_selectedFilePath, _session.UserId);

                progressBar.Visible = false;
                btnImport.Enabled = true;

                lblStatus.Text = string.Empty;

                // Show results
                var message = (result.Status == "Failed" ? "Nothing was imported." : "Import finished.") +
                    Environment.NewLine + Environment.NewLine +
                    $"Rows in file: {result.TotalRows}" + Environment.NewLine +
                    $"Saved: {result.SuccessCount}" + Environment.NewLine +
                    $"Skipped: {result.FailedCount}";

                if (result.ErrorMessages.Count > 0)
                {
                    var shown = string.Join(Environment.NewLine, result.ErrorMessages.Take(8));
                    message += Environment.NewLine + Environment.NewLine + "Problems:" + Environment.NewLine + shown;
                    if (result.ErrorMessages.Count > 8)
                        message += Environment.NewLine + $"... and {result.ErrorMessages.Count - 8} more.";
                }

                MessageBox.Show(message, "Import Results", MessageBoxButtons.OK,
                    result.ErrorMessages.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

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
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = "Product_Import_Template.csv",
                    Title = "Save Template"
                };

                if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog.FileName, _bulkService.BuildTemplate(), System.Text.Encoding.UTF8);
                    lblStatus.Text = "Template saved.";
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
