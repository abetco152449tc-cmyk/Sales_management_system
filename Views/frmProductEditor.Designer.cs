namespace InventoryAndSalesManagementSystem
{
    partial class frmProductEditor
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
            this.lblMessage = new Label();

            this.grpDetails = new GroupBox();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblCodeHint = new Label();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblCat = new Label();
            this.cmbCategory = new ComboBox();
            this.lblSup = new Label();
            this.cmbSupplier = new ComboBox();
            this.lblUnit = new Label();
            this.cmbUnit = new ComboBox();
            this.chkActive = new CheckBox();
            this.lblBarcode = new Label();
            this.txtBarcode = new TextBox();

            this.grpPricing = new GroupBox();
            this.lblCost = new Label();
            this.numCost = new NumericUpDown();
            this.lblSelling = new Label();
            this.numSelling = new NumericUpDown();
            this.lblMarginCaption = new Label();
            this.lblMargin = new Label();

            this.grpStock = new GroupBox();
            this.lblCurrentStock = new Label();
            this.numCurrentStock = new NumericUpDown();
            this.lblStockHint = new Label();
            this.lblReorder = new Label();
            this.numReorderLevel = new NumericUpDown();
            this.lblMaxStock = new Label();
            this.numMaxStock = new NumericUpDown();

            this.btnSave = new Button();
            this.btnSaveAndNew = new Button();
            this.btnReset = new Button();
            this.btnCancel = new Button();

            this.grpDetails.SuspendLayout();
            this.grpPricing.SuspendLayout();
            this.grpStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSelling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurrentStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStock)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(580, 636);
            this.Text = "Product Editor";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Size = new Size(540, 28);
            this.lblTitle.Text = "Add New Product";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // Inline message / validation banner
            this.lblMessage.Location = new Point(20, 48);
            this.lblMessage.Size = new Size(540, 24);
            this.lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            this.lblMessage.Padding = new Padding(6, 0, 0, 0);
            this.lblMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblMessage.Visible = false;

            // ===== Details group =====
            this.grpDetails.Location = new Point(20, 76);
            this.grpDetails.Size = new Size(540, 250);
            this.grpDetails.Text = "Product Details";
            this.grpDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblCode.Location = new Point(18, 30);
            this.lblCode.Size = new Size(120, 20);
            this.lblCode.Text = "Product Code:";
            this.lblCode.Font = new Font("Segoe UI", 9F);

            this.txtCode.Location = new Point(145, 27);
            this.txtCode.Size = new Size(220, 25);
            this.txtCode.Font = new Font("Segoe UI", 9F);

            this.lblCodeHint.Location = new Point(375, 28);
            this.lblCodeHint.Size = new Size(150, 34);
            this.lblCodeHint.Text = "Leave blank to auto-generate";
            this.lblCodeHint.ForeColor = Color.Gray;
            this.lblCodeHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);

            this.lblName.Location = new Point(18, 66);
            this.lblName.Size = new Size(120, 20);
            this.lblName.Text = "Product Name: *";
            this.lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtName.Location = new Point(145, 63);
            this.txtName.Size = new Size(375, 25);
            this.txtName.Font = new Font("Segoe UI", 9F);

            this.lblCat.Location = new Point(18, 102);
            this.lblCat.Size = new Size(120, 20);
            this.lblCat.Text = "Category: *";
            this.lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.cmbCategory.Location = new Point(145, 99);
            this.cmbCategory.Size = new Size(175, 25);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new Font("Segoe UI", 9F);

            this.lblSup.Location = new Point(18, 138);
            this.lblSup.Size = new Size(120, 20);
            this.lblSup.Text = "Supplier:";
            this.lblSup.Font = new Font("Segoe UI", 9F);

            this.cmbSupplier.Location = new Point(145, 135);
            this.cmbSupplier.Size = new Size(240, 25);
            this.cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSupplier.Font = new Font("Segoe UI", 9F);

            this.lblUnit.Location = new Point(18, 174);
            this.lblUnit.Size = new Size(120, 20);
            this.lblUnit.Text = "Unit of Measure:";
            this.lblUnit.Font = new Font("Segoe UI", 9F);

            this.cmbUnit.Location = new Point(145, 171);
            this.cmbUnit.Size = new Size(150, 25);
            this.cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbUnit.Font = new Font("Segoe UI", 9F);
            this.cmbUnit.Items.AddRange(new object[] { "Bottle", "Sachet", "Tablet", "Capsule", "Piece", "Box", "Pack", "Strip", "Tube", "Vial", "Unit" });

            this.chkActive.Location = new Point(320, 172);
            this.chkActive.Size = new Size(120, 24);
            this.chkActive.Text = "Active";
            this.chkActive.Checked = true;
            this.chkActive.Font = new Font("Segoe UI", 9F);

            this.lblBarcode.Location = new Point(18, 210);
            this.lblBarcode.Size = new Size(120, 20);
            this.lblBarcode.Text = "Barcode:";
            this.lblBarcode.Font = new Font("Segoe UI", 9F);

            this.txtBarcode.Location = new Point(145, 207);
            this.txtBarcode.Size = new Size(240, 25);
            this.txtBarcode.Font = new Font("Segoe UI", 9F);

            this.grpDetails.Controls.Add(this.lblCode);
            this.grpDetails.Controls.Add(this.txtCode);
            this.grpDetails.Controls.Add(this.lblCodeHint);
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblCat);
            this.grpDetails.Controls.Add(this.cmbCategory);
            this.grpDetails.Controls.Add(this.lblSup);
            this.grpDetails.Controls.Add(this.cmbSupplier);
            this.grpDetails.Controls.Add(this.lblUnit);
            this.grpDetails.Controls.Add(this.cmbUnit);
            this.grpDetails.Controls.Add(this.chkActive);
            this.grpDetails.Controls.Add(this.lblBarcode);
            this.grpDetails.Controls.Add(this.txtBarcode);

            // ===== Pricing group =====
            this.grpPricing.Location = new Point(20, 336);
            this.grpPricing.Size = new Size(540, 110);
            this.grpPricing.Text = "Pricing";
            this.grpPricing.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblCost.Location = new Point(18, 30);
            this.lblCost.Size = new Size(120, 20);
            this.lblCost.Text = "Cost Price (₱):";
            this.lblCost.Font = new Font("Segoe UI", 9F);

            this.numCost.Location = new Point(145, 27);
            this.numCost.Size = new Size(130, 25);
            this.numCost.DecimalPlaces = 2;
            this.numCost.Minimum = 0;
            this.numCost.Maximum = 1000000;
            this.numCost.Font = new Font("Segoe UI", 9F);

            this.lblSelling.Location = new Point(18, 66);
            this.lblSelling.Size = new Size(120, 20);
            this.lblSelling.Text = "Selling Price (₱): *";
            this.lblSelling.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.numSelling.Location = new Point(145, 63);
            this.numSelling.Size = new Size(130, 25);
            this.numSelling.DecimalPlaces = 2;
            this.numSelling.Minimum = 0;
            this.numSelling.Maximum = 1000000;
            this.numSelling.Font = new Font("Segoe UI", 9F);

            this.lblMarginCaption.Location = new Point(300, 30);
            this.lblMarginCaption.Size = new Size(120, 20);
            this.lblMarginCaption.Text = "Gross Margin:";
            this.lblMarginCaption.Font = new Font("Segoe UI", 9F);

            this.lblMargin.Location = new Point(300, 52);
            this.lblMargin.Size = new Size(210, 30);
            this.lblMargin.Text = "0.0%";
            this.lblMargin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblMargin.ForeColor = Color.FromArgb(15, 118, 110);

            this.grpPricing.Controls.Add(this.lblCost);
            this.grpPricing.Controls.Add(this.numCost);
            this.grpPricing.Controls.Add(this.lblSelling);
            this.grpPricing.Controls.Add(this.numSelling);
            this.grpPricing.Controls.Add(this.lblMarginCaption);
            this.grpPricing.Controls.Add(this.lblMargin);

            // ===== Stock group =====
            this.grpStock.Location = new Point(20, 456);
            this.grpStock.Size = new Size(540, 110);
            this.grpStock.Text = "Stock Levels";
            this.grpStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblCurrentStock.Location = new Point(18, 30);
            this.lblCurrentStock.Size = new Size(120, 20);
            this.lblCurrentStock.Text = "Current Stock:";
            this.lblCurrentStock.Font = new Font("Segoe UI", 9F);

            this.numCurrentStock.Location = new Point(145, 27);
            this.numCurrentStock.Size = new Size(130, 25);
            this.numCurrentStock.DecimalPlaces = 0;
            this.numCurrentStock.Minimum = 0;
            this.numCurrentStock.Maximum = 1000000;
            this.numCurrentStock.Font = new Font("Segoe UI", 9F);

            this.lblStockHint.Location = new Point(285, 24);
            this.lblStockHint.Size = new Size(240, 34);
            this.lblStockHint.Text = "Adjusted via Stock-In, not here.";
            this.lblStockHint.ForeColor = Color.Gray;
            this.lblStockHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblStockHint.Visible = false;

            this.lblReorder.Location = new Point(18, 66);
            this.lblReorder.Size = new Size(120, 20);
            this.lblReorder.Text = "Reorder Level:";
            this.lblReorder.Font = new Font("Segoe UI", 9F);

            this.numReorderLevel.Location = new Point(145, 63);
            this.numReorderLevel.Size = new Size(130, 25);
            this.numReorderLevel.DecimalPlaces = 0;
            this.numReorderLevel.Minimum = 0;
            this.numReorderLevel.Maximum = 1000000;
            this.numReorderLevel.Font = new Font("Segoe UI", 9F);

            this.lblMaxStock.Location = new Point(300, 66);
            this.lblMaxStock.Size = new Size(90, 20);
            this.lblMaxStock.Text = "Max Level:";
            this.lblMaxStock.Font = new Font("Segoe UI", 9F);

            this.numMaxStock.Location = new Point(395, 63);
            this.numMaxStock.Size = new Size(110, 25);
            this.numMaxStock.DecimalPlaces = 0;
            this.numMaxStock.Minimum = 0;
            this.numMaxStock.Maximum = 1000000;
            this.numMaxStock.Font = new Font("Segoe UI", 9F);

            this.grpStock.Controls.Add(this.lblCurrentStock);
            this.grpStock.Controls.Add(this.numCurrentStock);
            this.grpStock.Controls.Add(this.lblStockHint);
            this.grpStock.Controls.Add(this.lblReorder);
            this.grpStock.Controls.Add(this.numReorderLevel);
            this.grpStock.Controls.Add(this.lblMaxStock);
            this.grpStock.Controls.Add(this.numMaxStock);

            // ===== Buttons =====
            this.btnSave.Location = new Point(20, 580);
            this.btnSave.Size = new Size(120, 38);
            this.btnSave.Text = "Save";
            this.btnSave.BackColor = Color.FromArgb(21, 128, 61);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnSaveAndNew.Location = new Point(150, 580);
            this.btnSaveAndNew.Size = new Size(130, 38);
            this.btnSaveAndNew.Text = "Save && New";
            this.btnSaveAndNew.BackColor = Color.FromArgb(15, 118, 110);
            this.btnSaveAndNew.ForeColor = Color.White;
            this.btnSaveAndNew.FlatStyle = FlatStyle.Flat;
            this.btnSaveAndNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnReset.Location = new Point(290, 580);
            this.btnReset.Size = new Size(100, 38);
            this.btnReset.Text = "Reset";
            this.btnReset.BackColor = Color.FromArgb(75, 85, 99);
            this.btnReset.ForeColor = Color.White;
            this.btnReset.FlatStyle = FlatStyle.Flat;
            this.btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnCancel.Location = new Point(460, 580);
            this.btnCancel.Size = new Size(100, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 9F);

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpPricing);
            this.Controls.Add(this.grpStock);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSaveAndNew);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCancel);

            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.grpPricing.ResumeLayout(false);
            this.grpPricing.PerformLayout();
            this.grpStock.ResumeLayout(false);
            this.grpStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSelling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurrentStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblMessage;

        private GroupBox grpDetails;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblCodeHint;
        private Label lblName;
        private TextBox txtName;
        private Label lblCat;
        private ComboBox cmbCategory;
        private Label lblSup;
        private ComboBox cmbSupplier;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private CheckBox chkActive;
        private Label lblBarcode;
        private TextBox txtBarcode;

        private GroupBox grpPricing;
        private Label lblCost;
        private NumericUpDown numCost;
        private Label lblSelling;
        private NumericUpDown numSelling;
        private Label lblMarginCaption;
        private Label lblMargin;

        private GroupBox grpStock;
        private Label lblCurrentStock;
        private NumericUpDown numCurrentStock;
        private Label lblStockHint;
        private Label lblReorder;
        private NumericUpDown numReorderLevel;
        private Label lblMaxStock;
        private NumericUpDown numMaxStock;

        private Button btnSave;
        private Button btnSaveAndNew;
        private Button btnReset;
        private Button btnCancel;
    }
}
