using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmLogin : Form, ILoginView
    {
        private readonly ILoginPresenter _presenter;

        public frmLogin(ILoginPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetView(this);
            AttachEventHandlers();
            CreatePlaceholderImages();
            this.Text = "Inventory and Sales Management System - Login";
        }

        #region ILoginView Implementation

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public bool IsAdminRole => rbAdmin.Checked;
        public bool RememberMe => chkRememberMe.Checked;

        public event EventHandler? LoginButtonClicked;

        public void ShowMessage(string message, MessageType type)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = true;

            Bitmap iconBitmap = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(iconBitmap))
            {
                g.Clear(Color.Transparent);
                using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                {
                    string icon = type switch
                    {
                        MessageType.Error => "⚠",
                        MessageType.Success => "✓",
                        MessageType.Info => "ℹ",
                        _ => "ℹ"
                    };
                    g.DrawString(icon, iconFont, Brushes.Black, new PointF(0, 0));
                }
            }
            picMessageIcon.Image = iconBitmap;

            switch (type)
            {
                case MessageType.Error:
                    pnlMessage.BackColor = AppConstants.Colors.ErrorBackground;
                    lblMessage.ForeColor = AppConstants.Colors.ErrorText;
                    break;

                case MessageType.Success:
                    pnlMessage.BackColor = AppConstants.Colors.SuccessBackground;
                    lblMessage.ForeColor = AppConstants.Colors.SuccessText;
                    break;

                case MessageType.Info:
                    pnlMessage.BackColor = AppConstants.Colors.InfoBackground;
                    lblMessage.ForeColor = AppConstants.Colors.InfoText;
                    break;
            }
        }

        public void ShowProgress(bool show)
        {
            progressLogin.Visible = show;
            btnLogin.Enabled = !show;
            btnLogin.Text = show ? "Logging in..." : "LOGIN";
        }

        public void ClearForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtPassword.PasswordChar = '●';
            btnShowPassword.Text = "👁";
            rbAdmin.Checked = true;
            chkRememberMe.Checked = false;
            HideMessage();
            txtUsername.Focus();
        }

        public void NavigateToDashboard(bool isAdmin, string username)
        {
            this.Hide();

            if (isAdmin)
            {
                var dashboardForm = Program.ServiceProvider?.GetService(typeof(frmAdminDashboard)) as frmAdminDashboard;
                if (dashboardForm != null)
                {
                    dashboardForm.ShowDialog();
                }
            }
            else
            {
                var posForm = Program.ServiceProvider?.GetService(typeof(frmPOS)) as frmPOS;
                if (posForm != null)
                {
                    posForm.ShowDialog();
                }
            }

            this.Show();
            ClearForm();
        }

        #endregion

        #region Event Handlers

        private void AttachEventHandlers()
        {
            rbAdmin.CheckedChanged += RoleSelection_CheckedChanged;
            rbCashier.CheckedChanged += RoleSelection_CheckedChanged;
            btnLogin.Click += BtnLogin_Click;
            this.KeyPress += FrmLogin_KeyPress;

            txtUsername.TextChanged += (s, e) => HideMessage();
            txtPassword.TextChanged += (s, e) => HideMessage();

            lnkForgotPassword.LinkClicked += LnkForgotPassword_LinkClicked;
            lnkNeedHelp.LinkClicked += LnkNeedHelp_LinkClicked;

            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(16, 110, 190);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 120, 212);
            btnShowPassword.MouseEnter += (s, e) => btnShowPassword.BackColor = Color.FromArgb(230, 230, 230);
            btnShowPassword.MouseLeave += (s, e) => btnShowPassword.BackColor = Color.FromArgb(245, 245, 245);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            LoginButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void BtnShowPassword_Click(object? sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
                btnShowPassword.Text = "👁️‍🗨️";
            }
            else
            {
                txtPassword.PasswordChar = '●';
                btnShowPassword.Text = "👁";
            }

            txtPassword.Focus();
        }

        // Designer references this handler: ensure it exists and performs the same toggle.
        private void btnShowPassword_Click_1(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
                btnShowPassword.Text = "👁️‍🗨️";
            }
            else
            {
                txtPassword.PasswordChar = '●';
                btnShowPassword.Text = "👁";
            }

            txtPassword.Focus();
        }

        private void RoleSelection_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateRolePanel();
        }

        private void UpdateRolePanel()
        {
            if (rbAdmin.Checked)
            {
                pnlRoleSelection.BackColor = Color.FromArgb(243, 249, 253);

                Bitmap adminIcon = new Bitmap(20, 20);
                using (Graphics g = Graphics.FromImage(adminIcon))
                {
                    g.Clear(Color.Transparent);
                    using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                    {
                        g.DrawString("👤", iconFont, Brushes.Black, new PointF(0, 0));
                    }
                }
                picRoleIcon.Image = adminIcon;
            }
            else
            {
                pnlRoleSelection.BackColor = Color.FromArgb(255, 254, 243);

                Bitmap cashierIcon = new Bitmap(20, 20);
                using (Graphics g = Graphics.FromImage(cashierIcon))
                {
                    g.Clear(Color.Transparent);
                    using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                    {
                        g.DrawString("💳", iconFont, Brushes.Black, new PointF(0, 0));
                    }
                }
                picRoleIcon.Image = cashierIcon;
            }
        }

        private void FrmLogin_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && btnLogin.Enabled)
            {
                e.Handled = true;
                LoginButtonClicked?.Invoke(this, EventArgs.Empty);
            }
        }

        private void LnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact your system administrator to reset your password.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LnkNeedHelp_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Demo Credentials:\n\n" +
                "Administrator:\n" +
                "  Username: admin\n" +
                "  Password: admin123\n\n" +
                "Cashier:\n" +
                "  Username: cashier\n" +
                "  Password: cashier123",
                "Login Help",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        #region Helper Methods

        private void CreatePlaceholderImages()
        {
            // Logo image
            Bitmap logoBitmap = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(logoBitmap))
            {
                g.Clear(Color.FromArgb(0, 120, 212));
                using (Font iconFont = new Font("Segoe UI Emoji", 40F))
                {
                    g.DrawString("🏥", iconFont, Brushes.White, new PointF(10, 10));
                }
            }
            picLogo.Image = logoBitmap;

            // Role icon (initial admin icon)
            Bitmap adminIcon = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(adminIcon))
            {
                g.Clear(Color.Transparent);
                using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                {
                    g.DrawString("👤", iconFont, Brushes.Black, new PointF(0, 0));
                }
            }
            picRoleIcon.Image = adminIcon;
        }

        private void HideMessage()
        {
            pnlMessage.Visible = false;
        }

        #endregion
    }
}
