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
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 640);
            this.MinimumSize = new Size(1000, 560);
            this.Text = "Suspended Sales";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(1160, 30);
            this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblTitle.Text = "Resume Parked Transactions";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Show Only Mine Checkbox
            this.chkShowOnlyMine.Location = new Point(20, 60);
            this.chkShowOnlyMine.Size = new Size(220, 20);
            this.chkShowOnlyMine.Text = "Show only my suspended sales";
            this.chkShowOnlyMine.Checked = true;

            // Suspended Sales Grid
            this.dgvSuspendedSales.Location = new Point(20, 90);
            this.dgvSuspendedSales.Size = new Size(620, 480);
            this.dgvSuspendedSales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.dgvSuspendedSales.AllowUserToAddRows = false;
            this.dgvSuspendedSales.AllowUserToDeleteRows = false;
            this.dgvSuspendedSales.ReadOnly = true;
            this.dgvSuspendedSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedSales.MultiSelect = false;
            this.dgvSuspendedSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuspendedSales.Columns.AddRange(new DataGridViewColumn[] {
                this.colTransactionID, this.colStartedTime, this.colCartTotal, this.colItemsCount, this.colCashier
            });

            this.colTransactionID.HeaderText = "Transaction ID";
            this.colTransactionID.Name = "colTransactionID";
            this.colTransactionID.FillWeight = 150;
            this.colTransactionID.MinimumWidth = 140;

            this.colStartedTime.HeaderText = "Started Time";
            this.colStartedTime.Name = "colStartedTime";
            this.colStartedTime.FillWeight = 120;
            this.colStartedTime.MinimumWidth = 120;

            this.colCartTotal.HeaderText = "Cart Total";
            this.colCartTotal.Name = "colCartTotal";
            this.colCartTotal.FillWeight = 70;
            this.colCartTotal.MinimumWidth = 70;

            this.colItemsCount.HeaderText = "Items";
            this.colItemsCount.Name = "colItemsCount";
            this.colItemsCount.FillWeight = 50;
            this.colItemsCount.MinimumWidth = 50;

            this.colCashier.HeaderText = "Cashier";
            this.colCashier.Name = "colCashier";
            this.colCashier.FillWeight = 150;
            this.colCashier.MinimumWidth = 130;

            // Preview Label
            this.lblPreview.Location = new Point(660, 90);
            this.lblPreview.Size = new Size(300, 20);
            this.lblPreview.Text = "Transaction Details";
            this.lblPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Cart Preview Grid
            this.dgvSuspendedCartPreview.Location = new Point(660, 120);
            this.dgvSuspendedCartPreview.Size = new Size(500, 450);
            this.dgvSuspendedCartPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvSuspendedCartPreview.AllowUserToAddRows = false;
            this.dgvSuspendedCartPreview.AllowUserToDeleteRows = false;
            this.dgvSuspendedCartPreview.ReadOnly = true;
            this.dgvSuspendedCartPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuspendedCartPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuspendedCartPreview.Columns.AddRange(new DataGridViewColumn[] {
                this.colPreviewProduct, this.colPreviewQty, this.colPreviewPrice, this.colPreviewSubtotal
            });

            this.colPreviewProduct.HeaderText = "Product";
            this.colPreviewProduct.Name = "colPreviewProduct";
            this.colPreviewProduct.FillWeight = 220;
            this.colPreviewProduct.MinimumWidth = 200;

            this.colPreviewQty.HeaderText = "Qty";
            this.colPreviewQty.Name = "colPreviewQty";
            this.colPreviewQty.FillWeight = 50;
            this.colPreviewQty.MinimumWidth = 50;

            this.colPreviewPrice.HeaderText = "Price";
            this.colPreviewPrice.Name = "colPreviewPrice";
            this.colPreviewPrice.FillWeight = 70;
            this.colPreviewPrice.MinimumWidth = 70;

            this.colPreviewSubtotal.HeaderText = "Subtotal";
            this.colPreviewSubtotal.Name = "colPreviewSubtotal";
            this.colPreviewSubtotal.FillWeight = 80;
            this.colPreviewSubtotal.MinimumWidth = 80;

            // Buttons
            this.btnResume.Location = new Point(20, 585);
            this.btnResume.Size = new Size(100, 35);
            this.btnResume.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnResume.Text = "Resume";
            this.btnResume.BackColor = Color.Green;
            this.btnResume.ForeColor = Color.White;
            this.btnResume.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnDelete.Location = new Point(130, 585);
            this.btnDelete.Size = new Size(100, 35);
            this.btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor = Color.Red;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnCancel.Location = new Point(1080, 585);
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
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
