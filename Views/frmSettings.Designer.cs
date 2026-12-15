namespace InventoryAndSalesManagementSystem
{
    partial class frmSettings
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
            this.lblStoreName = new Label();
            this.txtStoreName = new TextBox();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblCurrencyHeading = new Label();
            this.lblCurrency = new Label();
            this.btnSave = new Button();
            this.btnClose = new Button();
            this.lblStatus = new Label();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 18);
            this.lblTitle.Text = "Store Profile";

            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStoreName.Location = new Point(22, 60);
            this.lblStoreName.Text = "Store Name:";

            this.txtStoreName.Location = new Point(24, 82);
            this.txtStoreName.Size = new Size(410, 27);
            this.txtStoreName.Font = new Font("Segoe UI", 10F);
            this.txtStoreName.PlaceholderText = "e.g. Asante Market";

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAddress.Location = new Point(22, 120);
            this.lblAddress.Text = "Address:";

            this.txtAddress.Location = new Point(24, 142);
            this.txtAddress.Size = new Size(410, 27);
            this.txtAddress.Font = new Font("Segoe UI", 10F);
            this.txtAddress.PlaceholderText = "Optional";

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPhone.Location = new Point(22, 180);
            this.lblPhone.Text = "Phone:";

            this.txtPhone.Location = new Point(24, 202);
            this.txtPhone.Size = new Size(220, 27);
            this.txtPhone.Font = new Font("Segoe UI", 10F);
            this.txtPhone.PlaceholderText = "Optional";

            this.lblCurrencyHeading.AutoSize = true;
            this.lblCurrencyHeading.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCurrencyHeading.Location = new Point(22, 244);
            this.lblCurrencyHeading.Text = "Currency & Locale";
            this.lblCurrencyHeading.UseMnemonic = false;

            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new Font("Segoe UI", 9.5F);
            this.lblCurrency.ForeColor = Color.FromArgb(70, 70, 70);
            this.lblCurrency.Location = new Point(24, 268);
            this.lblCurrency.Text = ""; // set at runtime from CurrencyFormatter

            this.btnSave.Location = new Point(24, 306);
            this.btnSave.Size = new Size(110, 32);
            this.btnSave.Text = "Save";
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.BackColor = Color.FromArgb(21, 128, 61);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.UseVisualStyleBackColor = false;

            this.btnClose.Location = new Point(144, 306);
            this.btnClose.Size = new Size(110, 32);
            this.btnClose.Text = "Close";
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.BackColor = Color.FromArgb(75, 85, 99);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.UseVisualStyleBackColor = false;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblStatus.ForeColor = Color.FromArgb(21, 128, 61);
            this.lblStatus.Location = new Point(268, 314);
            this.lblStatus.Text = "";

            //
            // frmSettings
            //
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(460, 360);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.lblCurrencyHeading);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtStoreName);
            this.Controls.Add(this.lblStoreName);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmSettings";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblStoreName;
        private TextBox txtStoreName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblCurrencyHeading;
        private Label lblCurrency;
        private Button btnSave;
        private Button btnClose;
        private Label lblStatus;
    }
}
