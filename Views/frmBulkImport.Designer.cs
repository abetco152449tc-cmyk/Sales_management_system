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
            this.btnSelectFile = new Button();
            this.lblSelectedFile = new Label();
            this.lblFileInfo = new Label();
            this.btnDownloadTemplate = new Button();
            this.lblTemplateInfo = new Label();
            this.progressBar = new ProgressBar();
            this.lblStatus = new Label();
            this.btnImport = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form setup
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 500);
            this.Text = "Bulk Import Products";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(560, 30);
            this.lblTitle.Text = "Bulk Import Products";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Instructions
            this.lblInstructions.Location = new Point(20, 60);
            this.lblInstructions.Size = new Size(560, 60);
            this.lblInstructions.Text = "Select an Excel (.xlsx) or CSV (.csv) file containing product data.\n" +
                "The file should have columns for Product Name, Product Code, Category, Supplier, etc.\n" +
                "Download the template below for the correct format.";
            this.lblInstructions.Font = new Font("Segoe UI", 9F);

            // File Selection
            this.btnSelectFile.Location = new Point(20, 140);
            this.btnSelectFile.Size = new Size(120, 35);
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.BackColor = Color.Blue;
            this.btnSelectFile.ForeColor = Color.White;
            this.btnSelectFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblSelectedFile.Location = new Point(160, 145);
            this.lblSelectedFile.Size = new Size(400, 20);
            this.lblSelectedFile.Text = "No file selected";
            this.lblSelectedFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblFileInfo.Location = new Point(160, 165);
            this.lblFileInfo.Size = new Size(400, 20);
            this.lblFileInfo.Text = "";
            this.lblFileInfo.Font = new Font("Segoe UI", 8F);
            this.lblFileInfo.ForeColor = Color.Gray;

            // Template Download
            this.btnDownloadTemplate.Location = new Point(20, 200);
            this.btnDownloadTemplate.Size = new Size(150, 30);
            this.btnDownloadTemplate.Text = "Download Template";
            this.btnDownloadTemplate.BackColor = Color.Green;
            this.btnDownloadTemplate.ForeColor = Color.White;
            this.btnDownloadTemplate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblTemplateInfo.Location = new Point(180, 205);
            this.lblTemplateInfo.Size = new Size(380, 20);
            this.lblTemplateInfo.Text = "Download Excel template with sample data and correct column headers";
            this.lblTemplateInfo.Font = new Font("Segoe UI", 8F);
            this.lblTemplateInfo.ForeColor = Color.Gray;

            // Progress
            this.progressBar.Location = new Point(20, 250);
            this.progressBar.Size = new Size(560, 20);
            this.progressBar.Style = ProgressBarStyle.Marquee;
            this.progressBar.Visible = false;

            this.lblStatus.Location = new Point(20, 280);
            this.lblStatus.Size = new Size(560, 20);
            this.lblStatus.Text = "";
            this.lblStatus.Font = new Font("Segoe UI", 9F);
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // Buttons
            this.btnImport.Location = new Point(400, 450);
            this.btnImport.Size = new Size(100, 35);
            this.btnImport.Text = "Import";
            this.btnImport.BackColor = Color.Green;
            this.btnImport.ForeColor = Color.White;
            this.btnImport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnImport.Enabled = false;

            this.btnCancel.Location = new Point(510, 450);
            this.btnCancel.Size = new Size(80, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.lblSelectedFile);
            this.Controls.Add(this.lblFileInfo);
            this.Controls.Add(this.btnDownloadTemplate);
            this.Controls.Add(this.lblTemplateInfo);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
        }

        // Controls
        private Label lblTitle;
        private Label lblInstructions;
        private Button btnSelectFile;
        private Label lblSelectedFile;
        private Label lblFileInfo;
        private Button btnDownloadTemplate;
        private Label lblTemplateInfo;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Button btnImport;
        private Button btnCancel;
    }
}
