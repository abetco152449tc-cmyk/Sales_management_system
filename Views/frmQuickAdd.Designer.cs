namespace InventoryAndSalesManagementSystem
{
    partial class frmQuickAdd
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
            this.lblHint = new Label();
            this.lblProductName = new Label();
            this.txtProductName = new TextBox();
            this.lblPrice = new Label();
            this.numPrice = new NumericUpDown();
            this.lblUnit = new Label();
            this.cmbUnit = new ComboBox();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblDuplicateWarning = new Label();
            this.btnViewSimilar = new Button();
            this.btnAddAndSell = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Coordinates below are for 96 DPI; WinForms scales them to the actual display.
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(480, 392);
            this.Text = "Quick Add Product";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnAddAndSell;
            this.CancelButton = this.btnCancel;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Text = "Add Missing Product";
            this.lblTitle.Font = new Font("Segoe UI Semibold", 15F);

            this.lblHint.Location = new Point(21, 50);
            this.lblHint.Size = new Size(440, 40);
            this.lblHint.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblHint.Text = "The product starts with no stock and is flagged for review. Receive stock in Inventory before selling it.";

            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new Point(21, 100);
            this.lblProductName.Text = "Product name *";

            this.txtProductName.Location = new Point(24, 122);
            this.txtProductName.Size = new Size(432, 25);
            this.txtProductName.MaxLength = 200;
            this.txtProductName.PlaceholderText = "e.g. Paracetamol 500mg";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(21, 160);
            this.lblPrice.Text = "Selling price (₱) *";

            this.numPrice.Location = new Point(24, 182);
            this.numPrice.Size = new Size(208, 25);
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.Maximum = 1000000;

            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new Point(245, 160);
            this.lblUnit.Text = "Unit of measure *";

            this.cmbUnit.Location = new Point(248, 182);
            this.cmbUnit.Size = new Size(208, 25);
            this.cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbUnit.Items.AddRange(new object[] { "Pieces", "Boxes", "Bottles", "Packets", "Tubes" });
            this.cmbUnit.SelectedIndex = 0;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(21, 220);
            this.lblCategory.Text = "Category";

            this.cmbCategory.Location = new Point(24, 242);
            this.cmbCategory.Size = new Size(432, 25);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblDuplicateWarning.Location = new Point(24, 282);
            this.lblDuplicateWarning.Size = new Size(344, 40);
            this.lblDuplicateWarning.AutoEllipsis = true;
            this.lblDuplicateWarning.ForeColor = Color.FromArgb(180, 83, 9);
            this.lblDuplicateWarning.Visible = false;

            this.btnViewSimilar.Location = new Point(376, 280);
            this.btnViewSimilar.Size = new Size(80, 30);
            this.btnViewSimilar.Text = "View";
            this.btnViewSimilar.Visible = false;

            this.btnCancel.Location = new Point(214, 340);
            this.btnCancel.Size = new Size(100, 34);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.btnAddAndSell.Location = new Point(324, 340);
            this.btnAddAndSell.Size = new Size(132, 34);
            this.btnAddAndSell.Text = "Add Product";

            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblHint, this.lblProductName, this.txtProductName, this.lblPrice, this.numPrice,
                this.lblUnit, this.cmbUnit, this.lblCategory, this.cmbCategory, this.lblDuplicateWarning,
                this.btnViewSimilar, this.btnCancel, this.btnAddAndSell
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Controls
        private Label lblTitle;
        private Label lblHint;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblDuplicateWarning;
        private Button btnViewSimilar;
        private Button btnAddAndSell;
        private Button btnCancel;
    }
}
