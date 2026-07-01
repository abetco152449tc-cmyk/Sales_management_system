using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryAndSalesManagementSystem
{
    partial class frmLogin : Form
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
            picLogo = new PictureBox();
            lblSystemTitle1 = new Label();
            lblSystemTitle2 = new Label();
            grpLogin = new GroupBox();
            pnlMessage = new Panel();
            lblMessage = new Label();
            picMessageIcon = new PictureBox();
            progressLogin = new ProgressBar();
            btnLogin = new Button();
            chkRememberMe = new CheckBox();
            pnlRoleSelection = new Panel();
            rbCashier = new RadioButton();
            rbAdmin = new RadioButton();
            picRoleIcon = new PictureBox();
            lblRoleRequired = new Label();
            lblRole = new Label();
            btnShowPassword = new Button();
            txtPassword = new TextBox();
            lblPasswordRequired = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsernameRequired = new Label();
            lblUsername = new Label();
            lnkForgotPassword = new LinkLabel();
            lblDivider = new Label();
            lnkNeedHelp = new LinkLabel();
            lblVersion = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpLogin.SuspendLayout();
            pnlMessage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMessageIcon).BeginInit();
            pnlRoleSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRoleIcon).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(0, 120, 212);
            picLogo.Location = new Point(211, 53);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(91, 107);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblSystemTitle1
            // 
            lblSystemTitle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSystemTitle1.ForeColor = Color.FromArgb(0, 120, 212);
            lblSystemTitle1.Location = new Point(91, 173);
            lblSystemTitle1.Name = "lblSystemTitle1";
            lblSystemTitle1.Size = new Size(331, 27);
            lblSystemTitle1.TabIndex = 1;
            lblSystemTitle1.Text = "INVENTORY AND SALES MANAGEMENT";
            lblSystemTitle1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSystemTitle2
            // 
            lblSystemTitle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSystemTitle2.ForeColor = Color.FromArgb(0, 120, 212);
            lblSystemTitle2.Location = new Point(91, 200);
            lblSystemTitle2.Name = "lblSystemTitle2";
            lblSystemTitle2.Size = new Size(331, 27);
            lblSystemTitle2.TabIndex = 2;
            lblSystemTitle2.Text = "SYSTEM";
            lblSystemTitle2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpLogin
            // 
            grpLogin.Controls.Add(pnlMessage);
            grpLogin.Controls.Add(progressLogin);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(chkRememberMe);
            grpLogin.Controls.Add(pnlRoleSelection);
            grpLogin.Controls.Add(lblRoleRequired);
            grpLogin.Controls.Add(lblRole);
            grpLogin.Controls.Add(btnShowPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPasswordRequired);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtUsername);
            grpLogin.Controls.Add(lblUsernameRequired);
            grpLogin.Controls.Add(lblUsername);
            grpLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpLogin.ForeColor = Color.FromArgb(31, 31, 31);
            grpLogin.Location = new Point(40, 247);
            grpLogin.Margin = new Padding(3, 4, 3, 4);
            grpLogin.Name = "grpLogin";
            grpLogin.Padding = new Padding(3, 4, 3, 4);
            grpLogin.Size = new Size(434, 413);
            grpLogin.TabIndex = 3;
            grpLogin.TabStop = false;
            grpLogin.Text = "User Authentication";
            // 
            // pnlMessage
            // 
            pnlMessage.BackColor = Color.FromArgb(254, 246, 246);
            pnlMessage.BorderStyle = BorderStyle.FixedSingle;
            pnlMessage.Controls.Add(lblMessage);
            pnlMessage.Controls.Add(picMessageIcon);
            pnlMessage.Location = new Point(103, 336);
            pnlMessage.Margin = new Padding(3, 4, 3, 4);
            pnlMessage.Name = "pnlMessage";
            pnlMessage.Size = new Size(303, 53);
            pnlMessage.TabIndex = 13;
            pnlMessage.Visible = false;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 8F);
            lblMessage.ForeColor = Color.FromArgb(68, 39, 38);
            lblMessage.Location = new Point(34, 16);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(257, 21);
            lblMessage.TabIndex = 9;
            lblMessage.Text = "Invalid username or password";
            // 
            // picMessageIcon
            // 
            picMessageIcon.BackColor = Color.Transparent;
            picMessageIcon.Location = new Point(9, 13);
            picMessageIcon.Margin = new Padding(3, 4, 3, 4);
            picMessageIcon.Name = "picMessageIcon";
            picMessageIcon.Size = new Size(18, 21);
            picMessageIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            picMessageIcon.TabIndex = 0;
            picMessageIcon.TabStop = false;
            // 
            // progressLogin
            // 
            progressLogin.Location = new Point(103, 320);
            progressLogin.Margin = new Padding(3, 4, 3, 4);
            progressLogin.MarqueeAnimationSpeed = 30;
            progressLogin.Name = "progressLogin";
            progressLogin.Size = new Size(303, 5);
            progressLogin.Style = ProgressBarStyle.Marquee;
            progressLogin.TabIndex = 12;
            progressLogin.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 120, 212);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(103, 267);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(303, 43);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F);
            chkRememberMe.Location = new Point(103, 227);
            chkRememberMe.Margin = new Padding(3, 4, 3, 4);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(129, 24);
            chkRememberMe.TabIndex = 4;
            chkRememberMe.Text = "Remember Me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // pnlRoleSelection
            // 
            pnlRoleSelection.BackColor = Color.FromArgb(243, 249, 253);
            pnlRoleSelection.BorderStyle = BorderStyle.FixedSingle;
            pnlRoleSelection.Controls.Add(rbCashier);
            pnlRoleSelection.Controls.Add(rbAdmin);
            pnlRoleSelection.Controls.Add(picRoleIcon);
            pnlRoleSelection.Location = new Point(103, 147);
            pnlRoleSelection.Margin = new Padding(3, 4, 3, 4);
            pnlRoleSelection.Name = "pnlRoleSelection";
            pnlRoleSelection.Padding = new Padding(6, 7, 6, 7);
            pnlRoleSelection.Size = new Size(303, 66);
            pnlRoleSelection.TabIndex = 2;
            // 
            // rbCashier
            // 
            rbCashier.AutoSize = true;
            rbCashier.Font = new Font("Segoe UI", 9F);
            rbCashier.Location = new Point(194, 20);
            rbCashier.Margin = new Padding(3, 4, 3, 4);
            rbCashier.Name = "rbCashier";
            rbCashier.Size = new Size(78, 24);
            rbCashier.TabIndex = 3;
            rbCashier.Text = "Cashier";
            rbCashier.UseVisualStyleBackColor = true;
            // 
            // rbAdmin
            // 
            rbAdmin.AutoSize = true;
            rbAdmin.Checked = true;
            rbAdmin.Font = new Font("Segoe UI", 9F);
            rbAdmin.Location = new Point(51, 20);
            rbAdmin.Margin = new Padding(3, 4, 3, 4);
            rbAdmin.Name = "rbAdmin";
            rbAdmin.Size = new Size(121, 24);
            rbAdmin.TabIndex = 2;
            rbAdmin.TabStop = true;
            rbAdmin.Text = "Administrator";
            rbAdmin.UseVisualStyleBackColor = true;
            // 
            // picRoleIcon
            // 
            picRoleIcon.BackColor = Color.Transparent;
            picRoleIcon.Location = new Point(11, 16);
            picRoleIcon.Margin = new Padding(3, 4, 3, 4);
            picRoleIcon.Name = "picRoleIcon";
            picRoleIcon.Size = new Size(23, 27);
            picRoleIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            picRoleIcon.TabIndex = 0;
            picRoleIcon.TabStop = false;
            // 
            // lblRoleRequired
            // 
            lblRoleRequired.AutoSize = true;
            lblRoleRequired.Font = new Font("Segoe UI", 9F);
            lblRoleRequired.ForeColor = Color.FromArgb(209, 52, 56);
            lblRoleRequired.Location = new Point(78, 153);
            lblRoleRequired.Name = "lblRoleRequired";
            lblRoleRequired.Size = new Size(15, 20);
            lblRoleRequired.TabIndex = 8;
            lblRoleRequired.Text = "*";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F);
            lblRole.Location = new Point(17, 153);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(69, 20);
            lblRole.TabIndex = 10;
            lblRole.Text = "Login As:";
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.FromArgb(245, 245, 245);
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Font = new Font("Segoe UI", 10F);
            btnShowPassword.Location = new Point(371, 92);
            btnShowPassword.Margin = new Padding(3, 4, 3, 4);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(34, 31);
            btnShowPassword.TabIndex = 8;
            btnShowPassword.TabStop = false;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.Click += btnShowPassword_Click_1;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9F);
            txtPassword.Location = new Point(103, 92);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.Size = new Size(263, 27);
            txtPassword.TabIndex = 5;
            // 
            // lblPasswordRequired
            // 
            lblPasswordRequired.AutoSize = true;
            lblPasswordRequired.Font = new Font("Segoe UI", 9F);
            lblPasswordRequired.ForeColor = Color.FromArgb(209, 52, 56);
            lblPasswordRequired.Location = new Point(82, 96);
            lblPasswordRequired.Name = "lblPasswordRequired";
            lblPasswordRequired.Size = new Size(15, 20);
            lblPasswordRequired.TabIndex = 4;
            lblPasswordRequired.Text = "*";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F);
            lblPassword.Location = new Point(17, 96);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 20);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(103, 43);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter username";
            txtUsername.Size = new Size(303, 27);
            txtUsername.TabIndex = 2;
            // 
            // lblUsernameRequired
            // 
            lblUsernameRequired.AutoSize = true;
            lblUsernameRequired.Font = new Font("Segoe UI", 9F);
            lblUsernameRequired.ForeColor = Color.FromArgb(209, 52, 56);
            lblUsernameRequired.Location = new Point(86, 47);
            lblUsernameRequired.Name = "lblUsernameRequired";
            lblUsernameRequired.Size = new Size(15, 20);
            lblUsernameRequired.TabIndex = 1;
            lblUsernameRequired.Text = "*";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(17, 47);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(78, 20);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Segoe UI", 8F);
            lnkForgotPassword.LinkColor = Color.FromArgb(0, 120, 212);
            lnkForgotPassword.Location = new Point(137, 687);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(118, 19);
            lnkForgotPassword.TabIndex = 6;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot Password?";
            // 
            // lblDivider
            // 
            lblDivider.AutoSize = true;
            lblDivider.Font = new Font("Segoe UI", 8F);
            lblDivider.ForeColor = Color.FromArgb(200, 200, 200);
            lblDivider.Location = new Point(263, 687);
            lblDivider.Name = "lblDivider";
            lblDivider.Size = new Size(12, 19);
            lblDivider.TabIndex = 5;
            lblDivider.Text = "|";
            // 
            // lnkNeedHelp
            // 
            lnkNeedHelp.AutoSize = true;
            lnkNeedHelp.Font = new Font("Segoe UI", 8F);
            lnkNeedHelp.LinkColor = Color.FromArgb(0, 120, 212);
            lnkNeedHelp.Location = new Point(280, 687);
            lnkNeedHelp.Name = "lnkNeedHelp";
            lnkNeedHelp.Size = new Size(79, 19);
            lnkNeedHelp.TabIndex = 7;
            lnkNeedHelp.TabStop = true;
            lnkNeedHelp.Text = "Need Help?";
            // 
            // lblVersion
            // 
            lblVersion.Font = new Font("Segoe UI", 7F);
            lblVersion.ForeColor = Color.FromArgb(138, 138, 138);
            lblVersion.Location = new Point(137, 727);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(240, 20);
            lblVersion.TabIndex = 11;
            lblVersion.Text = "Version 1.0.0 | © 2025 KNUST IT Project";
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 249, 249);
            ClientSize = new Size(494, 775);
            Controls.Add(lblVersion);
            Controls.Add(lnkNeedHelp);
            Controls.Add(lblDivider);
            Controls.Add(lnkForgotPassword);
            Controls.Add(grpLogin);
            Controls.Add(lblSystemTitle2);
            Controls.Add(lblSystemTitle1);
            Controls.Add(picLogo);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory and Sales Management System - Login";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            pnlMessage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMessageIcon).EndInit();
            pnlRoleSelection.ResumeLayout(false);
            pnlRoleSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRoleIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSystemTitle1;
        private System.Windows.Forms.Label lblSystemTitle2;
        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblUsernameRequired;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblPasswordRequired;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnShowPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblRoleRequired;
        private System.Windows.Forms.Panel pnlRoleSelection;
        private System.Windows.Forms.PictureBox picRoleIcon;
        private System.Windows.Forms.RadioButton rbAdmin;
        private System.Windows.Forms.RadioButton rbCashier;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.ProgressBar progressLogin;
        private System.Windows.Forms.Panel pnlMessage;
        private System.Windows.Forms.PictureBox picMessageIcon;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private System.Windows.Forms.Label lblDivider;
        private System.Windows.Forms.LinkLabel lnkNeedHelp;
        private System.Windows.Forms.Label lblVersion;
    }
}