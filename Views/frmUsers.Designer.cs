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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            colFullName = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colLastLogin = new DataGridViewTextBoxColumn();
            pnlFooter = new Panel();
            lblCount = new Label();
            flowButtons = new FlowLayoutPanel();
            _btnAdd = new Button();
            _btnEdit = new Button();
            _btnReset = new Button();
            _btnUnlock = new Button();
            _btnToggle = new Button();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlFooter.SuspendLayout();
            flowButtons.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // dgvUsers
            //
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colFullName, colUsername, colRole, colEmail, colPhone, colStatus, colLastLogin });
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.TabIndex = 0;
            //
            // columns
            //
            colFullName.FillWeight = 140F;
            colFullName.HeaderText = "Full name";
            colFullName.MinimumWidth = 140;
            colFullName.Name = "FullName";
            colUsername.FillWeight = 90F;
            colUsername.HeaderText = "Username";
            colUsername.MinimumWidth = 100;
            colUsername.Name = "Username";
            colRole.FillWeight = 110F;
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 125;
            colRole.Name = "Role";
            colEmail.FillWeight = 160F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 150;
            colEmail.Name = "Email";
            colPhone.FillWeight = 90F;
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 100;
            colPhone.Name = "Phone";
            colStatus.FillWeight = 65F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 75;
            colStatus.Name = "Status";
            colLastLogin.FillWeight = 125F;
            colLastLogin.HeaderText = "Last login";
            colLastLogin.MinimumWidth = 135;
            colLastLogin.Name = "LastLogin";
            //
            // pnlFooter
            //
            pnlFooter.Controls.Add(lblCount);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14, 0, 14, 0);
            pnlFooter.Size = new Size(1120, 34);
            pnlFooter.TabIndex = 1;
            //
            // lblCount
            //
            lblCount.Dock = DockStyle.Fill;
            lblCount.Name = "lblCount";
            lblCount.Text = "0 user(s)";
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            //
            // flowButtons
            //
            flowButtons.BackColor = Color.White;
            flowButtons.Controls.Add(_btnAdd);
            flowButtons.Controls.Add(_btnEdit);
            flowButtons.Controls.Add(_btnReset);
            flowButtons.Controls.Add(_btnUnlock);
            flowButtons.Controls.Add(_btnToggle);
            flowButtons.Dock = DockStyle.Top;
            flowButtons.Name = "flowButtons";
            flowButtons.Padding = new Padding(14, 10, 14, 0);
            flowButtons.Size = new Size(1120, 54);
            flowButtons.TabIndex = 2;
            flowButtons.WrapContents = false;
            //
            // _btnAdd
            //
            _btnAdd.Name = "_btnAdd";
            _btnAdd.Size = new Size(120, 34);
            _btnAdd.TabIndex = 0;
            _btnAdd.Text = "+  Add User";
            //
            // _btnEdit
            //
            _btnEdit.Name = "_btnEdit";
            _btnEdit.Size = new Size(154, 34);
            _btnEdit.TabIndex = 1;
            _btnEdit.Text = "Edit / Change role";
            //
            // _btnReset
            //
            _btnReset.Name = "_btnReset";
            _btnReset.Size = new Size(130, 34);
            _btnReset.TabIndex = 2;
            _btnReset.Text = "Reset password";
            //
            // _btnUnlock
            //
            _btnUnlock.Name = "_btnUnlock";
            _btnUnlock.Size = new Size(90, 34);
            _btnUnlock.TabIndex = 3;
            _btnUnlock.Text = "Unlock";
            //
            // _btnToggle
            //
            _btnToggle.Name = "_btnToggle";
            _btnToggle.Size = new Size(110, 34);
            _btnToggle.TabIndex = 4;
            _btnToggle.Text = "Deactivate";
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1120, 70);
            pnlHeader.TabIndex = 3;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F);
            lblTitle.Location = new Point(20, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "User Management";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(22, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Add users and assign access roles";
            //
            // frmUsers
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1120, 620);
            Controls.Add(dgvUsers);
            Controls.Add(pnlFooter);
            Controls.Add(flowButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(860, 480);
            Name = "frmUsers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Management";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlFooter.ResumeLayout(false);
            flowButtons.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colLastLogin;
        private Panel pnlFooter;
        private Label lblCount;
        private FlowLayoutPanel flowButtons;
        private Button _btnAdd;
        private Button _btnEdit;
        private Button _btnReset;
        private Button _btnUnlock;
        private Button _btnToggle;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
    }
}
