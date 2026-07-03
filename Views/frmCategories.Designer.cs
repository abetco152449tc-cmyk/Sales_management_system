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

            // Top panel
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 60;
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.chkActive);
            this.pnlTop.Controls.Add(this.txtDescription);
            this.pnlTop.Controls.Add(this.txtCategoryName);

            this.txtCategoryName.Location = new Point(10, 8);
            this.txtCategoryName.Size = new Size(200, 23);
            this.txtCategoryName.PlaceholderText = "Category name";
            this.txtDescription.Location = new Point(220, 8);
            this.txtDescription.Size = new Size(260, 23);
            this.txtDescription.PlaceholderText = "Description (optional)";
            this.chkActive.Location = new Point(490, 9);
            this.chkActive.Checked = true;
            this.chkActive.Text = "Active";
            this.btnAdd.Location = new Point(10, 34);
            this.btnAdd.Size = new Size(70, 24);
            this.btnAdd.Text = "Add";
            this.btnEdit.Location = new Point(86, 34);
            this.btnEdit.Size = new Size(70, 24);
            this.btnEdit.Text = "Edit";
            this.btnDelete.Location = new Point(162, 34);
            this.btnDelete.Size = new Size(70, 24);
            this.btnDelete.Text = "Delete";

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(700, 450);
            this.Controls.Add(this.dgvCategories);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmCategories";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Categories";

            ((System.ComponentModel.ISupportInitialize)this.dgvCategories).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvCategories;
        private Panel pnlTop;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private CheckBox chkActive;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}


