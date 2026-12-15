namespace InventoryAndSalesManagementSystem
{
    partial class frmCategories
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
            this.dgvCategories = new DataGridView();
            this.pnlTop = new Panel();
            this.lblCategoryName = new Label();
            this.lblDescription = new Label();
            this.txtCategoryName = new TextBox();
            this.txtDescription = new TextBox();
            this.chkActive = new CheckBox();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)this.dgvCategories).BeginInit();
            this.SuspendLayout();

            this.dgvCategories.Dock = DockStyle.Fill;
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Clean look: white empty area (not the default control-grey) and no row-header gutter.
            this.dgvCategories.BackgroundColor = Color.White;
            this.dgvCategories.BorderStyle = BorderStyle.None;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // Fill the grid width instead of leaving ~300px of empty space to the right of four
            // default-width columns; let the Description column absorb the slack.
            this.dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.Columns.Add("CategoryID", "ID");
            this.dgvCategories.Columns.Add("CategoryName", "Category Name");
            this.dgvCategories.Columns.Add("Description", "Description");
            this.dgvCategories.Columns.Add("Status", "Status");
            this.dgvCategories.Columns["CategoryID"].FillWeight = 40;
            this.dgvCategories.Columns["Status"].FillWeight = 60;
            this.dgvCategories.Columns["Description"].FillWeight = 200;

            // Top panel (input toolbar)
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 96;
            this.pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlTop.Padding = new Padding(12, 8, 12, 8);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.chkActive);
            this.pnlTop.Controls.Add(this.txtDescription);
            this.pnlTop.Controls.Add(this.txtCategoryName);
            this.pnlTop.Controls.Add(this.lblDescription);
            this.pnlTop.Controls.Add(this.lblCategoryName);

            this.lblCategoryName.AutoSize = true;
            this.lblCategoryName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCategoryName.Location = new Point(12, 10);
            this.lblCategoryName.Text = "Category Name:";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDescription.Location = new Point(224, 10);
            this.lblDescription.Text = "Description:";

            this.txtCategoryName.Location = new Point(14, 32);
            this.txtCategoryName.Size = new Size(200, 27);
            this.txtCategoryName.Font = new Font("Segoe UI", 10F);
            this.txtCategoryName.PlaceholderText = "e.g. Antibiotics";
            this.txtDescription.Location = new Point(226, 32);
            this.txtDescription.Size = new Size(300, 27);
            this.txtDescription.Font = new Font("Segoe UI", 10F);
            this.txtDescription.PlaceholderText = "Optional";
            this.chkActive.Location = new Point(540, 35);
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.Text = "Active";

            this.btnAdd.Location = new Point(14, 64);
            this.btnAdd.Size = new Size(72, 28);
            this.btnAdd.Text = "Add";
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.BackColor = Color.FromArgb(21, 128, 61);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.UseVisualStyleBackColor = false;

            this.btnEdit.Location = new Point(92, 64);
            this.btnEdit.Size = new Size(72, 28);
            this.btnEdit.Text = "Edit";
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.BackColor = Color.FromArgb(15, 118, 110);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.UseVisualStyleBackColor = false;

            this.btnDelete.Location = new Point(170, 64);
            this.btnDelete.Size = new Size(72, 28);
            this.btnDelete.Text = "Delete";
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.BackColor = Color.FromArgb(185, 28, 28);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.UseVisualStyleBackColor = false;

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(720, 460);
            this.Controls.Add(this.dgvCategories);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmCategories";
            // Small CRUD dialog: fixed size so it never opens into a huge empty maximized window.
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Categories";

            ((System.ComponentModel.ISupportInitialize)this.dgvCategories).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvCategories;
        private Panel pnlTop;
        private Label lblCategoryName;
        private Label lblDescription;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private CheckBox chkActive;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}


