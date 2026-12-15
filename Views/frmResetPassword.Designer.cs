namespace InventoryAndSalesManagementSystem
{
    partial class frmResetPassword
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
            txtPassword = new TextBox();
            lblInfo = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblPrompt
            //
            lblPrompt.Location = new Point(16, 14);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(368, 22);
            lblPrompt.Text = "New password for:";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(16, 42);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(368, 27);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(16, 74);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Minimum characters.";
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(190, 102);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(90, 34);
            btnOk.TabIndex = 1;
            btnOk.Text = "Reset";
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(290, 102);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            //
            // frmResetPassword
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(400, 150);
            Controls.Add(lblPrompt);
            Controls.Add(txtPassword);
            Controls.Add(lblInfo);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmResetPassword";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reset password";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtPassword;
        private Label lblInfo;
        private Button btnOk;
        private Button btnCancel;
    }
}
