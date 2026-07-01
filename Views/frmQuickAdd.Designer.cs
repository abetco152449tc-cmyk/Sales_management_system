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
            this.lblProductName = new Label();
            this.txtProductName = new TextBox();
            this.lblPrice = new Label();
            this.numPrice = new NumericUpDown();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblUnit = new Label();
            this.cmbUnit = new ComboBox();
            this.lblNotes = new Label();
            this.txtNotes = new TextBox();
            this.lblDuplicateWarning = new Label();
            this.btnViewSimilar = new Button();
            this.btnAddAndSell = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form setup
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(500, 400);
            this.Text = "Quick Add Product";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(460, 30);
            this.lblTitle.Text = "Add Missing Product";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Product Name
            this.lblProductName.Location = new Point(20, 70);
            this.lblProductName.Size = new Size(100, 20);
            this.lblProductName.Text = "Product Name*:";
            this.lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtProductName.Location = new Point(130, 67);
            this.txtProductName.Size = new Size(320, 25);
            this.txtProductName.PlaceholderText = "Enter product name";

            // Price
            this.lblPrice.Location = new Point(20, 110);
            this.lblPrice.Size = new Size(100, 20);
            this.lblPrice.Text = "Price (GHS)*:";
            this.lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.numPrice.Location = new Point(130, 107);
            this.numPrice.Size = new Size(120, 25);
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Maximum = 10000;

            // Category
            this.lblCategory.Location = new Point(20, 150);
            this.lblCategory.Size = new Size(100, 20);
            this.lblCategory.Text = "Category:";
            this.lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.cmbCategory.Location = new Point(130, 147);
            this.cmbCategory.Size = new Size(200, 25);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // Unit
            this.lblUnit.Location = new Point(20, 190);
            this.lblUnit.Size = new Size(100, 20);
            this.lblUnit.Text = "Unit:";
            this.lblUnit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.cmbUnit.Location = new Point(130, 187);
            this.cmbUnit.Size = new Size(120, 25);
            this.cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbUnit.Items.AddRange(new object[] { "Pieces", "Boxes", "Bottles", "Packets", "Tubes" });
            this.cmbUnit.SelectedIndex = 0;

            // Notes
            this.lblNotes.Location = new Point(20, 230);
            this.lblNotes.Size = new Size(100, 20);
            this.lblNotes.Text = "Notes:";
            this.lblNotes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtNotes.Location = new Point(130, 227);
            this.txtNotes.Size = new Size(320, 60);
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = ScrollBars.Vertical;
            this.txtNotes.PlaceholderText = "Why adding this product?";

            // Duplicate Warning
            this.lblDuplicateWarning.Location = new Point(20, 300);
            this.lblDuplicateWarning.Size = new Size(300, 20);
            this.lblDuplicateWarning.ForeColor = Color.Orange;
            this.lblDuplicateWarning.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDuplicateWarning.Visible = false;

            this.btnViewSimilar.Location = new Point(330, 297);
            this.btnViewSimilar.Size = new Size(80, 25);
            this.btnViewSimilar.Text = "View";
            this.btnViewSimilar.Visible = false;

            // Buttons
            this.btnAddAndSell.Location = new Point(200, 340);
            this.btnAddAndSell.Size = new Size(100, 35);
            this.btnAddAndSell.Text = "Add & Sell";
            this.btnAddAndSell.BackColor = Color.Green;
            this.btnAddAndSell.ForeColor = Color.White;
            this.btnAddAndSell.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnCancel.Location = new Point(310, 340);
            this.btnCancel.Size = new Size(80, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.cmbUnit);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblDuplicateWarning);
            this.Controls.Add(this.btnViewSimilar);
            this.Controls.Add(this.btnAddAndSell);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
        }

        // Controls
        private Label lblTitle;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private Label lblNotes;
        private TextBox txtNotes;
        private Label lblDuplicateWarning;
        private Button btnViewSimilar;
        private Button btnAddAndSell;
        private Button btnCancel;
    }
}
