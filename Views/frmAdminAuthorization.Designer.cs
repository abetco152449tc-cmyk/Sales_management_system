namespace InventoryAndSalesManagementSystem
{
    partial class frmAdminAuthorization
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
            lblPrompt = new Label();
            lblUser = new Label();
            _txtUsername = new TextBox();
            lblPass = new Label();
            _txtPassword = new TextBox();
            _lblError = new Label();
            _btnAuthorize = new Button();
            _btnCancel = new Button();
            SuspendLayout();
            //
            // lblPrompt
            //
            lblPrompt.Location = new Point(20, 18);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(380, 40);
            lblPrompt.Text = "Action description";
            //
            // lblUser
            //
            lblUser.AutoSize = true;
            lblUser.Location = new Point(20, 70);
            lblUser.Name = "lblUser";
            lblUser.Text = "Manager / Administrator username";
            //
            // _txtUsername
            //
            _txtUsername.Location = new Point(20, 90);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.Size = new Size(380, 25);
            _txtUsername.TabIndex = 0;
            //
            // lblPass
            //
            lblPass.AutoSize = true;
            lblPass.Location = new Point(20, 122);
            lblPass.Name = "lblPass";
            lblPass.Text = "Password";
            //
            // _txtPassword
            //
            _txtPassword.Location = new Point(20, 142);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PasswordChar = '●';
            _txtPassword.Size = new Size(380, 25);
            _txtPassword.TabIndex = 1;
            //
            // _lblError
            //
            _lblError.ForeColor = Color.FromArgb(198, 40, 40);
            _lblError.Location = new Point(20, 172);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(380, 20);
            //
            // _btnAuthorize
            //
            _btnAuthorize.BackColor = Color.FromArgb(15, 118, 110);
            _btnAuthorize.FlatAppearance.BorderSize = 0;
            _btnAuthorize.FlatStyle = FlatStyle.Flat;
            _btnAuthorize.ForeColor = Color.White;
            _btnAuthorize.Location = new Point(180, 205);
            _btnAuthorize.Name = "_btnAuthorize";
            _btnAuthorize.Size = new Size(110, 32);
            _btnAuthorize.TabIndex = 2;
            _btnAuthorize.Text = "Authorize";
            _btnAuthorize.UseVisualStyleBackColor = false;
            //
            // _btnCancel
            //
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.Location = new Point(300, 205);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 32);
            _btnCancel.TabIndex = 3;
            _btnCancel.Text = "Cancel";
            //
            // frmAdminAuthorization
            //
            AcceptButton = _btnAuthorize;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = _btnCancel;
            ClientSize = new Size(420, 250);
            Controls.Add(lblPrompt);
            Controls.Add(lblUser);
            Controls.Add(_txtUsername);
            Controls.Add(lblPass);
            Controls.Add(_txtPassword);
            Controls.Add(_lblError);
            Controls.Add(_btnAuthorize);
            Controls.Add(_btnCancel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAdminAuthorization";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manager Approval";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private Label lblUser;
        private TextBox _txtUsername;
        private Label lblPass;
        private TextBox _txtPassword;
        private Label _lblError;
        private Button _btnAuthorize;
        private Button _btnCancel;
    }
}
