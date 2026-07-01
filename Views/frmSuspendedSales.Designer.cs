namespace InventoryAndSalesManagementSystem
{
    partial class frmSuspendedSales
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
            this.chkShowOnlyMine = new CheckBox();
            this.dgvSuspendedSales = new DataGridView();
            this.colTransactionID = new DataGridViewTextBoxColumn();
            this.colStartedTime = new DataGridViewTextBoxColumn();
            this.colCartTotal = new DataGridViewTextBoxColumn();
            this.colItemsCount = new DataGridViewTextBoxColumn();
            this.colCashier = new DataGridViewTextBoxColumn();
            this.lblPreview = new Label();
            this.dgvSuspendedCartPreview = new DataGridView();
            this.colPreviewProduct = new DataGridViewTextBoxColumn();
            this.colPreviewQty = new DataGridViewTextBoxColumn();
            this.colPreviewPrice = new DataGridViewTextBoxColumn();
            this.colPreviewSubtotal = new DataGridViewTextBoxColumn();
            this.btnResume = new Button();
            this.btnDelete = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form setup
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 600);
            this.Text = "Suspended Sales";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(860, 30);
            this.lblTitle.Text = "Resume Parked Transactions";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Show Only Mine Checkbox
            this.chkShowOnlyMine.Location = new Point(20, 60);
            this.chkShowOnlyMine.Size = new Size(200, 20);
            this.chkShowOnlyMine.Text = "Show only my suspended sales";
            this.chkShowOnlyMine.Checked = true;

            // Suspended Sales Grid
            this.dgvSuspendedSales.Location = new Point(20, 90);
            this.dgvSuspendedSales.Size = new Size(500, 400);
            this.dgvSuspendedSales.AllowUserToAddRows = false;
            this.dgvSuspendedSales.AllowUserToDeleteRows = false;
            this.dgvSuspendedSales.ReadOnly = true;
            this.dgvSuspendedSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedSales.MultiSelect = false;
            this.dgvSuspendedSales.Columns.AddRange(new DataGridViewColumn[] {
                this.colTransactionID, this.colStartedTime, this.colCartTotal, this.colItemsCount, this.colCashier
            });

            this.colTransactionID.HeaderText = "Transaction ID";
            this.colTransactionID.Name = "colTransactionID";
            this.colTransactionID.Width = 120;

            this.colStartedTime.HeaderText = "Started Time";
            this.colStartedTime.Name = "colStartedTime";
            this.colStartedTime.Width = 120;

            this.colCartTotal.HeaderText = "Cart Total";
            this.colCartTotal.Name = "colCartTotal";
            this.colCartTotal.Width = 80;

            this.colItemsCount.HeaderText = "Items";
            this.colItemsCount.Name = "colItemsCount";
            this.colItemsCount.Width = 60;

            this.colCashier.HeaderText = "Cashier";
            this.colCashier.Name = "colCashier";
            this.colCashier.Width = 100;

            // Preview Label
            this.lblPreview.Location = new Point(540, 90);
            this.lblPreview.Size = new Size(200, 20);
            this.lblPreview.Text = "Transaction Details";
            this.lblPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Cart Preview Grid
            this.dgvSuspendedCartPreview.Location = new Point(540, 120);
            this.dgvSuspendedCartPreview.Size = new Size(340, 370);
            this.dgvSuspendedCartPreview.AllowUserToAddRows = false;
            this.dgvSuspendedCartPreview.AllowUserToDeleteRows = false;
            this.dgvSuspendedCartPreview.ReadOnly = true;
            this.dgvSuspendedCartPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedCartPreview.Columns.AddRange(new DataGridViewColumn[] {
                this.colPreviewProduct, this.colPreviewQty, this.colPreviewPrice, this.colPreviewSubtotal
            });

            this.colPreviewProduct.HeaderText = "Product";
            this.colPreviewProduct.Name = "colPreviewProduct";
            this.colPreviewProduct.Width = 150;

            this.colPreviewQty.HeaderText = "Qty";
            this.colPreviewQty.Name = "colPreviewQty";
            this.colPreviewQty.Width = 50;

            this.colPreviewPrice.HeaderText = "Price";
            this.colPreviewPrice.Name = "colPreviewPrice";
            this.colPreviewPrice.Width = 70;

            this.colPreviewSubtotal.HeaderText = "Subtotal";
            this.colPreviewSubtotal.Name = "colPreviewSubtotal";
            this.colPreviewSubtotal.Width = 70;

            // Buttons
            this.btnResume.Location = new Point(20, 520);
            this.btnResume.Size = new Size(100, 35);
            this.btnResume.Text = "Resume";
            this.btnResume.BackColor = Color.Green;
            this.btnResume.ForeColor = Color.White;
            this.btnResume.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnDelete.Location = new Point(130, 520);
            this.btnDelete.Size = new Size(100, 35);
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor = Color.Red;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnCancel.Location = new Point(780, 520);
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.chkShowOnlyMine);
            this.Controls.Add(this.dgvSuspendedSales);
            this.Controls.Add(this.lblPreview);
            this.Controls.Add(this.dgvSuspendedCartPreview);
            this.Controls.Add(this.btnResume);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
        }

        // Controls
        private Label lblTitle;
        private CheckBox chkShowOnlyMine;
        private DataGridView dgvSuspendedSales;
        private DataGridViewTextBoxColumn colTransactionID;
        private DataGridViewTextBoxColumn colStartedTime;
        private DataGridViewTextBoxColumn colCartTotal;
        private DataGridViewTextBoxColumn colItemsCount;
        private DataGridViewTextBoxColumn colCashier;
        private Label lblPreview;
        private DataGridView dgvSuspendedCartPreview;
        private DataGridViewTextBoxColumn colPreviewProduct;
        private DataGridViewTextBoxColumn colPreviewQty;
        private DataGridViewTextBoxColumn colPreviewPrice;
        private DataGridViewTextBoxColumn colPreviewSubtotal;
        private Button btnResume;
        private Button btnDelete;
        private Button btnCancel;
    }
}
