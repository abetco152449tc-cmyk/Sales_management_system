namespace InventoryAndSalesManagementSystem
{
    partial class frmUsers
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
            this.dgvUsers = new DataGridView();
            this.pnlTop = new Panel();
            this.lblHeader = new Label();
            this.lblNote = new Label();
            this.pnlBottom = new Panel();
            this.lblCount = new Label();
            ((System.ComponentModel.ISupportInitialize)this.dgvUsers).BeginInit();
            this.SuspendLayout();

            //
            // dgvUsers
            //
            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.BorderStyle = BorderStyle.None;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.Columns.Add("FullName", "Name");
            this.dgvUsers.Columns.Add("Username", "Username");
            this.dgvUsers.Columns.Add("Role", "Role");
            this.dgvUsers.Columns.Add("Email", "Email");
            this.dgvUsers.Columns.Add("Phone", "Phone");
            this.dgvUsers.Columns.Add("Status", "Status");
            this.dgvUsers.Columns.Add("LastLogin", "Last Login");
            this.dgvUsers.Columns["FullName"].FillWeight = 150;
            this.dgvUsers.Columns["Username"].FillWeight = 100;
            this.dgvUsers.Columns["Role"].FillWeight = 100;
            this.dgvUsers.Columns["Email"].FillWeight = 160;
            this.dgvUsers.Columns["Phone"].FillWeight = 100;
            this.dgvUsers.Columns["Status"].FillWeight = 70;
            this.dgvUsers.Columns["LastLogin"].FillWeight = 120;

            //
            // pnlTop
            //
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 52;
            this.pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlTop.Controls.Add(this.lblNote);
            this.pnlTop.Controls.Add(this.lblHeader);

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblHeader.Location = new Point(14, 8);
            this.lblHeader.Text = "System Users";

            this.lblNote.AutoSize = true;
            this.lblNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblNote.ForeColor = Color.FromArgb(90, 90, 90);
            this.lblNote.Location = new Point(16, 30);
            this.lblNote.Text = "Read-only. Account creation and password management are out of scope for this version.";

            //
            // pnlBottom
            //
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 32;
            this.pnlBottom.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlBottom.Controls.Add(this.lblCount);

            this.lblCount.AutoSize = true;
            this.lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCount.Location = new Point(14, 7);
            this.lblCount.Text = "";

            //
            // frmUsers
            //
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(840, 480);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Name = "frmUsers";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Users";

            ((System.ComponentModel.ISupportInitialize)this.dgvUsers).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvUsers;
        private Panel pnlTop;
        private Label lblHeader;
        private Label lblNote;
        private Panel pnlBottom;
        private Label lblCount;
    }
}
