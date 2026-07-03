namespace InventoryAndSalesManagementSystem
{
    partial class frmSuppliers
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
            this.dgvSuppliers = new DataGridView();
            this.pnlTop = new Panel();
            this.txtSupplierName = new TextBox();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)this.dgvSuppliers).BeginInit();
            this.SuspendLayout();

            this.dgvSuppliers.Dock = DockStyle.Fill;
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.AllowUserToDeleteRows = false;
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Fill the grid width so the Supplier Name column uses the space instead of leaving the
            // right half of the grid blank.
            this.dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.Columns.Add("SupplierID", "ID");
            this.dgvSuppliers.Columns.Add("SupplierName", "Supplier Name");
            this.dgvSuppliers.Columns["SupplierID"].FillWeight = 20;
            this.dgvSuppliers.Columns["SupplierName"].FillWeight = 180;

            // Top panel
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 44;
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.txtSupplierName);

            this.txtSupplierName.Location = new Point(10, 10);
            this.txtSupplierName.Size = new Size(260, 23);
            this.txtSupplierName.PlaceholderText = "Supplier name";
            this.btnAdd.Location = new Point(280, 8);
            this.btnAdd.Size = new Size(70, 28);
            this.btnAdd.Text = "Add";
            this.btnEdit.Location = new Point(356, 8);
            this.btnEdit.Size = new Size(70, 28);
            this.btnEdit.Text = "Edit";
            this.btnDelete.Location = new Point(432, 8);
            this.btnDelete.Size = new Size(70, 28);
            this.btnDelete.Text = "Delete";

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 400);
            this.Controls.Add(this.dgvSuppliers);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmSuppliers";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Suppliers";

            ((System.ComponentModel.ISupportInitialize)this.dgvSuppliers).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvSuppliers;
        private Panel pnlTop;
        private TextBox txtSupplierName;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}


