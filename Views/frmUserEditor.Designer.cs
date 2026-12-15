namespace InventoryAndSalesManagementSystem
{
    partial class frmUserEditor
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

        // Designed as the "Add User" layout. At run time the Edit layout hides pnlPassword
        // and slides the controls below it up (see ApplyMode in frmUserEditor.cs).
        private void InitializeComponent()
        {
            lblFullName = new Label();
            _txtFullName = new TextBox();
            lblUsername = new Label();
            _txtUsername = new TextBox();
            lblRole = new Label();
            _cmbRole = new ComboBox();
            _lblRoleInfo = new Label();
            lblEmail = new Label();
            _txtEmail = new TextBox();
            lblPhone = new Label();
            _txtPhone = new TextBox();
            pnlPassword = new Panel();
            lblPassword = new Label();
            _txtPassword = new TextBox();
            lblConfirm = new Label();
            _txtConfirm = new TextBox();
            _chkActive = new CheckBox();
            _lblError = new Label();
            _btnSave = new Button();
            _btnCancel = new Button();
            pnlPassword.SuspendLayout();
            SuspendLayout();
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 16);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name *";
            //
            // _txtFullName
            //
            _txtFullName.Location = new Point(20, 36);
            _txtFullName.Name = "_txtFullName";
            _txtFullName.Size = new Size(400, 27);
            _txtFullName.TabIndex = 0;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(20, 75);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username *";
            //
            // _txtUsername
            //
            _txtUsername.Location = new Point(20, 95);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.Size = new Size(400, 27);
            _txtUsername.TabIndex = 1;
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 134);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role *";
            //
            // _cmbRole
            //
            _cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRole.Location = new Point(20, 154);
            _cmbRole.Name = "_cmbRole";
            _cmbRole.Size = new Size(400, 28);
            _cmbRole.TabIndex = 2;
            //
            // _lblRoleInfo
            //
            _lblRoleInfo.Location = new Point(20, 185);
            _lblRoleInfo.Name = "_lblRoleInfo";
            _lblRoleInfo.Size = new Size(400, 34);
            _lblRoleInfo.Text = "Role description";
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 227);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            //
            // _txtEmail
            //
            _txtEmail.Location = new Point(20, 247);
            _txtEmail.Name = "_txtEmail";
            _txtEmail.Size = new Size(400, 27);
            _txtEmail.TabIndex = 3;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 286);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Phone";
            //
            // _txtPhone
            //
            _txtPhone.Location = new Point(20, 306);
            _txtPhone.Name = "_txtPhone";
            _txtPhone.Size = new Size(400, 27);
            _txtPhone.TabIndex = 4;
            //
            // pnlPassword  (Add mode only)
            //
            pnlPassword.Controls.Add(lblPassword);
            pnlPassword.Controls.Add(_txtPassword);
            pnlPassword.Controls.Add(lblConfirm);
            pnlPassword.Controls.Add(_txtConfirm);
            pnlPassword.Location = new Point(20, 345);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(400, 118);
            pnlPassword.TabIndex = 5;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(0, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password * (min 6 characters)";
            //
            // _txtPassword
            //
            _txtPassword.Location = new Point(0, 20);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.Size = new Size(400, 27);
            _txtPassword.TabIndex = 0;
            _txtPassword.UseSystemPasswordChar = true;
            //
            // lblConfirm
            //
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(0, 59);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Text = "Confirm password *";
            //
            // _txtConfirm
            //
            _txtConfirm.Location = new Point(0, 79);
            _txtConfirm.Name = "_txtConfirm";
            _txtConfirm.Size = new Size(400, 27);
            _txtConfirm.TabIndex = 1;
            _txtConfirm.UseSystemPasswordChar = true;
            //
            // _chkActive  (Edit mode only)
            //
            _chkActive.AutoSize = true;
            _chkActive.Checked = true;
            _chkActive.CheckState = CheckState.Checked;
            _chkActive.Location = new Point(20, 463);
            _chkActive.Name = "_chkActive";
            _chkActive.TabIndex = 6;
            _chkActive.Text = "Account is active";
            //
            // _lblError
            //
            _lblError.ForeColor = Color.FromArgb(185, 28, 28);
            _lblError.Location = new Point(20, 493);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(400, 22);
            //
            // _btnSave
            //
            _btnSave.Location = new Point(220, 519);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new Size(110, 36);
            _btnSave.TabIndex = 7;
            _btnSave.Text = "Save";
            //
            // _btnCancel
            //
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.Location = new Point(340, 519);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 36);
            _btnCancel.TabIndex = 8;
            _btnCancel.Text = "Cancel";
            //
            // frmUserEditor
            //
            AcceptButton = _btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = _btnCancel;
            ClientSize = new Size(440, 575);
            Controls.Add(lblFullName);
            Controls.Add(_txtFullName);
            Controls.Add(lblUsername);
            Controls.Add(_txtUsername);
            Controls.Add(lblRole);
            Controls.Add(_cmbRole);
            Controls.Add(_lblRoleInfo);
            Controls.Add(lblEmail);
            Controls.Add(_txtEmail);
            Controls.Add(lblPhone);
            Controls.Add(_txtPhone);
            Controls.Add(pnlPassword);
            Controls.Add(_chkActive);
            Controls.Add(_lblError);
            Controls.Add(_btnSave);
            Controls.Add(_btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmUserEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add User";
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullName;
        private TextBox _txtFullName;
        private Label lblUsername;
        private TextBox _txtUsername;
        private Label lblRole;
        private ComboBox _cmbRole;
        private Label _lblRoleInfo;
        private Label lblEmail;
        private TextBox _txtEmail;
        private Label lblPhone;
        private TextBox _txtPhone;
        private Panel pnlPassword;
        private Label lblPassword;
        private TextBox _txtPassword;
        private Label lblConfirm;
        private TextBox _txtConfirm;
        private CheckBox _chkActive;
        private Label _lblError;
        private Button _btnSave;
        private Button _btnCancel;
    }
}
