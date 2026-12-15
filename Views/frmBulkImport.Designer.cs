namespace InventoryAndSalesManagementSystem
{
    partial class frmBulkImport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblInstructions = new Label();
            this.btnDownloadTemplate = new Button();
            this.btnSelectFile = new Button();
            this.lblSelectedFile = new Label();
            this.lblFileInfo = new Label();
            this.progressBar = new ProgressBar();
            this.lblStatus = new Label();
            this.btnImport = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Coordinates below are for 96 DPI; WinForms scales them to the actual display.
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(560, 358);
            this.Text = "Bulk Import Products";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.btnCancel;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Text = "Bulk Import Products";
            this.lblTitle.Font = new Font("Segoe UI Semibold", 15F);

            this.lblInstructions.Location = new Point(21, 52);
            this.lblInstructions.Size = new Size(518, 76);
            this.lblInstructions.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblInstructions.Text = "Import a CSV file with a header row. ProductName, Category and SellingPrice are required. " +
                "A row with an existing ProductCode updates that product; blank cells keep its current values. " +
                "New categories and suppliers are created automatically.";

            this.btnDownloadTemplate.Location = new Point(24, 136);
            this.btnDownloadTemplate.Size = new Size(164, 34);
            this.btnDownloadTemplate.Text = "Download template";

            this.btnSelectFile.Location = new Point(198, 136);
            this.btnSelectFile.Size = new Size(130, 34);
            this.btnSelectFile.Text = "Choose file...";

            this.lblSelectedFile.Location = new Point(21, 190);
            this.lblSelectedFile.Size = new Size(518, 22);
            this.lblSelectedFile.AutoEllipsis = true;
            this.lblSelectedFile.Font = new Font("Segoe UI Semibold", 9.5F);
            this.lblSelectedFile.Text = "No file selected";

            this.lblFileInfo.Location = new Point(21, 214);
            this.lblFileInfo.Size = new Size(518, 20);
            this.lblFileInfo.ForeColor = Color.FromArgb(107, 114, 128);

            this.progressBar.Location = new Point(24, 244);
            this.progressBar.Size = new Size(512, 10);
            this.progressBar.Style = ProgressBarStyle.Marquee;
            this.progressBar.Visible = false;

            this.lblStatus.Location = new Point(21, 262);
            this.lblStatus.Size = new Size(518, 22);

            this.btnCancel.Location = new Point(316, 306);
            this.btnCancel.Size = new Size(100, 34);
            this.btnCancel.Text = "Close";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.btnImport.Location = new Point(426, 306);
            this.btnImport.Size = new Size(110, 34);
            this.btnImport.Text = "Import";
            this.btnImport.Enabled = false;

            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblInstructions, this.btnDownloadTemplate, this.btnSelectFile,
                this.lblSelectedFile, this.lblFileInfo, this.progressBar, this.lblStatus,
                this.btnCancel, this.btnImport
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Controls
        private Label lblTitle;
        private Label lblInstructions;
        private Button btnDownloadTemplate;
        private Button btnSelectFile;
        private Label lblSelectedFile;
        private Label lblFileInfo;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Button btnImport;
        private Button btnCancel;
    }
}
