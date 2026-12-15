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
            this.lblSupplierName = new Label();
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
            // Clean look: white empty area (not the default control-grey) and no row-header gutter.
            this.dgvSuppliers.BackgroundColor = Color.White;
            this.dgvSuppliers.BorderStyle = BorderStyle.None;
            this.dgvSuppliers.RowHeadersVisible = false;
            this.dgvSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // Fill the grid width so the Supplier Name column uses the space instead of leaving the
            // right half of the grid blank.
            this.dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.Columns.Add("SupplierID", "ID");
            this.dgvSuppliers.Columns.Add("SupplierName", "Supplier Name");
            this.dgvSuppliers.Columns["SupplierID"].FillWeight = 20;
            this.dgvSuppliers.Columns["SupplierName"].FillWeight = 180;

            // Top panel (input toolbar)
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 74;
            this.pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlTop.Padding = new Padding(12, 8, 12, 8);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.txtSupplierName);
            this.pnlTop.Controls.Add(this.lblSupplierName);

            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblSupplierName.Location = new Point(12, 10);
            this.lblSupplierName.Text = "Supplier Name:";

            this.txtSupplierName.Location = new Point(14, 34);
            this.txtSupplierName.Size = new Size(300, 27);
            this.txtSupplierName.Font = new Font("Segoe UI", 10F);
            this.txtSupplierName.PlaceholderText = "e.g. Ernest Chemists Ltd";

            this.btnAdd.Location = new Point(326, 33);
            this.btnAdd.Size = new Size(72, 29);
            this.btnAdd.Text = "Add";
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.BackColor = Color.FromArgb(21, 128, 61);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.UseVisualStyleBackColor = false;

            this.btnEdit.Location = new Point(404, 33);
            this.btnEdit.Size = new Size(72, 29);
            this.btnEdit.Text = "Edit";
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.BackColor = Color.FromArgb(15, 118, 110);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.UseVisualStyleBackColor = false;

            this.btnDelete.Location = new Point(482, 33);
            this.btnDelete.Size = new Size(72, 29);
            this.btnDelete.Text = "Delete";
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.BackColor = Color.FromArgb(185, 28, 28);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.UseVisualStyleBackColor = false;

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(620, 430);
            this.Controls.Add(this.dgvSuppliers);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmSuppliers";
            // A small CRUD dialog: fix the size so it never opens into a vast empty maximized
            // window with the controls stranded in the top-left corner.
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Suppliers";

            ((System.ComponentModel.ISupportInitialize)this.dgvSuppliers).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvSuppliers;
        private Panel pnlTop;
        private Label lblSupplierName;
        private TextBox txtSupplierName;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}


