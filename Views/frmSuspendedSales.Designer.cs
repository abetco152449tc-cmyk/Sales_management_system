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
            // Sized wide enough that both grids show their key columns (full Cashier names and
            // product names) without horizontal scrolling for typical data, and made resizable so
            // it can be enlarged further. Columns Fill-size (below) so they share the width instead
            // of every column defaulting to a narrow fixed width.
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1060, 580);
            this.MinimumSize = new Size(960, 520);
            this.Text = "Suspended Sales";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(1020, 32);
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblTitle.Text = "Resume Parked Transactions";
            this.lblTitle.Font = new Font("Segoe UI Semibold", 15F);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // Show Only Mine Checkbox
            this.chkShowOnlyMine.Location = new Point(23, 54);
            this.chkShowOnlyMine.Size = new Size(300, 24);
            this.chkShowOnlyMine.Text = "Show only my suspended sales";
            this.chkShowOnlyMine.Checked = true;

            // Suspended Sales Grid
            this.dgvSuspendedSales.Location = new Point(20, 86);
            this.dgvSuspendedSales.Size = new Size(590, 426);
            this.dgvSuspendedSales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.dgvSuspendedSales.AllowUserToAddRows = false;
            this.dgvSuspendedSales.AllowUserToDeleteRows = false;
            this.dgvSuspendedSales.RowHeadersVisible = false;
            this.dgvSuspendedSales.ReadOnly = true;
            this.dgvSuspendedSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedSales.MultiSelect = false;
            this.dgvSuspendedSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuspendedSales.Columns.AddRange(new DataGridViewColumn[] {
                this.colTransactionID, this.colStartedTime, this.colCartTotal, this.colItemsCount, this.colCashier
            });

            this.colTransactionID.HeaderText = "Transaction ID";
            this.colTransactionID.Name = "colTransactionID";
            this.colTransactionID.FillWeight = 190;
            this.colTransactionID.MinimumWidth = 150;

            this.colStartedTime.HeaderText = "Started Time";
            this.colStartedTime.Name = "colStartedTime";
            this.colStartedTime.FillWeight = 130;
            this.colStartedTime.MinimumWidth = 110;

            this.colCartTotal.HeaderText = "Cart Total";
            this.colCartTotal.Name = "colCartTotal";
            this.colCartTotal.FillWeight = 90;
            this.colCartTotal.MinimumWidth = 80;

            this.colItemsCount.HeaderText = "Items";
            this.colItemsCount.Name = "colItemsCount";
            this.colItemsCount.FillWeight = 55;
            this.colItemsCount.MinimumWidth = 50;

            this.colCashier.HeaderText = "Cashier";
            this.colCashier.Name = "colCashier";
            this.colCashier.FillWeight = 120;
            this.colCashier.MinimumWidth = 90;

            // Preview Label
            this.lblPreview.Location = new Point(627, 56);
            this.lblPreview.Size = new Size(300, 22);
            this.lblPreview.Text = "Transaction Details";
            this.lblPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Cart Preview Grid
            this.dgvSuspendedCartPreview.Location = new Point(630, 86);
            this.dgvSuspendedCartPreview.Size = new Size(410, 426);
            this.dgvSuspendedCartPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvSuspendedCartPreview.AllowUserToAddRows = false;
            this.dgvSuspendedCartPreview.AllowUserToDeleteRows = false;
            this.dgvSuspendedCartPreview.RowHeadersVisible = false;
            this.dgvSuspendedCartPreview.ReadOnly = true;
            this.dgvSuspendedCartPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedCartPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuspendedCartPreview.Columns.AddRange(new DataGridViewColumn[] {
                this.colPreviewProduct, this.colPreviewQty, this.colPreviewPrice, this.colPreviewSubtotal
            });

            this.colPreviewProduct.HeaderText = "Product";
            this.colPreviewProduct.Name = "colPreviewProduct";
            this.colPreviewProduct.FillWeight = 180;
            this.colPreviewProduct.MinimumWidth = 130;

            this.colPreviewQty.HeaderText = "Qty";
            this.colPreviewQty.Name = "colPreviewQty";
            this.colPreviewQty.FillWeight = 50;
            this.colPreviewQty.MinimumWidth = 45;

            this.colPreviewPrice.HeaderText = "Price";
            this.colPreviewPrice.Name = "colPreviewPrice";
            this.colPreviewPrice.FillWeight = 85;
            this.colPreviewPrice.MinimumWidth = 70;

            this.colPreviewSubtotal.HeaderText = "Subtotal";
            this.colPreviewSubtotal.Name = "colPreviewSubtotal";
            this.colPreviewSubtotal.FillWeight = 95;
            this.colPreviewSubtotal.MinimumWidth = 80;

            // Buttons
            this.btnResume.Location = new Point(20, 528);
            this.btnResume.Size = new Size(100, 35);
            this.btnResume.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnResume.Text = "Resume";

            this.btnDelete.Location = new Point(130, 528);
            this.btnDelete.Size = new Size(100, 35);
            this.btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnDelete.Text = "Delete";

            this.btnCancel.Location = new Point(940, 528);
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnCancel.Text = "Close";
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
            this.PerformLayout();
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
