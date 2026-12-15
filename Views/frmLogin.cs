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
            RemoveRoleSelection();
            ModernizeLook();
            AttachEventHandlers();
            CreatePlaceholderImages();
            this.Text = "Closewise - Login";
            ApplyBranding();
            LoadRememberedUser();
        }

        private void ApplyBranding()
        {
            Common.Branding.ApplyIcon(this);
            picLogo.Image = Common.Branding.Logo;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            int S(int v) => DialogTheme.Scale(this, v);
            picLogo.Size = new Size(S(260), S(66));
            picLogo.Location = new Point((ClientSize.Width - picLogo.Width) / 2, S(26));
            lblSystemTitle1.Visible = false;   // the logo and the card heading say it already
            lblSystemTitle2.Visible = false;
        }

        #region ILoginView Implementation

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        // Role is no longer chosen at login; the account's own role decides what opens.
        public bool IsAdminRole => false;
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
            btnShowPassword.Text = "Show";
            HideMessage();
            LoadRememberedUser();
        }

        public void NavigateToDashboard(bool isAdmin, string username)
        {
            SaveRememberedUser(username);
            this.Hide();

            var session = Program.ServiceProvider?.GetService(typeof(Services.Interfaces.ICurrentUserSession)) as Services.Interfaces.ICurrentUserSession;
            var role = session?.Role ?? string.Empty;

            Form? next = role switch
            {
                RolePolicy.AdministratorRole or RolePolicy.ManagerRole
                    => Program.ServiceProvider?.GetService(typeof(frmAdminDashboard)) as Form,
                RolePolicy.InventoryAnalystRole
                    => Program.ServiceProvider?.GetService(typeof(frmInventory)) as Form,
                _ => Program.ServiceProvider?.GetService(typeof(frmPOS)) as Form
            };
            next?.ShowDialog();

            this.Show();
            ClearForm();
        }

        /// <summary>
        /// The Administrator/Cashier radio buttons are gone: every user signs in with just a
        /// username and password and gets the screens their role allows. Close the gap they left.
        /// </summary>
        // Softer page background, white card, larger inputs, clearer headings.
        private void ModernizeLook()
        {
            BackColor = ModernTheme.PageBackground;
            grpLogin.BackColor = Color.White;
            grpLogin.Text = "Sign in to your account";
            grpLogin.Font = new Font("Segoe UI Semibold", 10F);
            grpLogin.ForeColor = ModernTheme.TextPrimary;
            foreach (Control c in grpLogin.Controls)
            {
                if (c is Label lbl && lbl.Name != "lblMessage") { lbl.BackColor = Color.White; lbl.Font = new Font("Segoe UI", 9.5F); }
                if (c is TextBox tb) { tb.Font = new Font("Segoe UI", 11F); tb.BackColor = Color.White; }
                if (c is CheckBox cb) { cb.BackColor = Color.White; cb.Font = new Font("Segoe UI", 9F); cb.ForeColor = ModernTheme.TextSecondary; }
            }
            btnLogin.Font = new Font("Segoe UI Semibold", 11F);
            lblSystemTitle1.ForeColor = ModernTheme.SidebarBackground;
            lblSystemTitle2.ForeColor = ModernTheme.SidebarBackground;
            lblVersion.ForeColor = ModernTheme.TextLight;
            btnShowPassword.BackColor = Color.White;
            ApplyCardLayout();
        }

        // Centered logo + title above a single white card, matching the approved mockup.
        // All positions are in 96-dpi design units and scaled to the screen's DPI.
        private void ApplyCardLayout()
        {
            float k = DeviceDpi / 96f;
            int S(int v) => (int)Math.Round(v * k);

            var teal = Color.FromArgb(15, 118, 110);
            var dark = Color.FromArgb(17, 24, 39);
            var gray = Color.FromArgb(107, 114, 128);
            var red = Color.FromArgb(185, 28, 28);
            const int cardX = 40, cardW = 440, pad = 28, innerW = cardW - 2 * pad;
            const int formW = 520, formH = 610;

            ClientSize = new Size(S(formW), S(formH));
            BackColor = Color.FromArgb(244, 246, 251);

            picLogo.BackColor = Color.Transparent;
            picLogo.SizeMode = PictureBoxSizeMode.Normal;
            picLogo.Size = new Size(56, 56);
            picLogo.Location = new Point((ClientSize.Width - 56) / 2, S(36));

            foreach (var (lbl, text, y) in new[] { (lblSystemTitle1, "Sales Management", 112), (lblSystemTitle2, "System", 146) })
            {
                lbl.AutoSize = false;
                lbl.Text = text;
                lbl.Font = new Font("Segoe UI Semibold", 15F);
                lbl.ForeColor = dark;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.SetBounds(0, S(y), ClientSize.Width, S(34));
            }

            grpLogin.Text = string.Empty;
            grpLogin.SetBounds(S(cardX), S(110), S(cardW), S(410));
            // A plain white card with a hairline border instead of the classic group-box frame.
            grpLogin.Paint += (s, e) =>
            {
                e.Graphics.Clear(Color.White);
                using var border = new Pen(ModernTheme.CardBorder);
                e.Graphics.DrawRectangle(border, 0, 0, grpLogin.Width - 1, grpLogin.Height - 1);
            };

            Label MakeLabel(string text, Font font, Color color, int y)
            {
                var l = new Label { AutoSize = true, Text = text, Font = font, ForeColor = color, BackColor = Color.White, Location = new Point(S(pad), S(y)) };
                grpLogin.Controls.Add(l);
                return l;
            }
            MakeLabel("Sign in to your account", new Font("Segoe UI Semibold", 12F), dark, 20);
            MakeLabel("Enter your credentials to continue", new Font("Segoe UI", 9F), gray, 52);

            void FieldLabel(Label name, Label star, string text, int y)
            {
                name.Text = text;
                name.Font = new Font("Segoe UI Semibold", 9F);
                name.ForeColor = dark;
                name.Location = new Point(S(pad), S(y));
                star.Font = new Font("Segoe UI Semibold", 9F);
                star.ForeColor = red;
                star.Location = new Point(name.Right - 4, S(y));
                star.BringToFront();
            }
            FieldLabel(lblUsername, lblUsernameRequired, "Username", 92);
            FieldLabel(lblPassword, lblPasswordRequired, "Password", 166);

            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.PlaceholderText = string.Empty;
            txtUsername.SetBounds(S(pad), S(118), S(innerW), S(34));

            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.SetBounds(S(pad), S(192), S(innerW - 76), S(34));
            btnShowPassword.Font = new Font("Segoe UI Semibold", 9F);
            btnShowPassword.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            btnShowPassword.ForeColor = dark;
            btnShowPassword.SetBounds(S(pad + innerW - 68), S(192), S(68), txtPassword.Height);

            chkRememberMe.Text = "Remember Me";
            chkRememberMe.Location = new Point(S(pad), S(246));

            btnLogin.SetBounds(S(pad), S(288), S(innerW), S(48));
            btnLogin.BackColor = teal;
            progressLogin.SetBounds(S(pad), S(346), S(innerW), S(5));
            pnlMessage.SetBounds(S(pad), S(352), S(innerW), S(46));

            // Centered help links and footer.
            var links = new Control[] { lnkForgotPassword, lblDivider, lnkNeedHelp };
            foreach (var c in links) { c.AutoSize = true; c.Font = new Font("Segoe UI", 9F); }
            lblDivider.ForeColor = Color.FromArgb(200, 205, 215);
            int gap = S(12);
            int total = links.Sum(c => c.PreferredSize.Width) + gap * 2;
            int x = (ClientSize.Width - total) / 2;
            foreach (var c in links)
            {
                c.Location = new Point(x, S(538));
                x += c.PreferredSize.Width + gap;
            }
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.SetBounds(0, S(572), ClientSize.Width, S(24));
        }

        private void RemoveRoleSelection()
        {
            const int gap = 80;
            pnlRoleSelection.Visible = false;
            lblRole.Visible = false;
            lblRoleRequired.Visible = false;

            foreach (Control c in new Control[] { chkRememberMe, btnLogin, progressLogin, pnlMessage })
                c.Top -= gap;

            grpLogin.Height -= gap;
            foreach (Control c in new Control[] { lnkForgotPassword, lblDivider, lnkNeedHelp, lblVersion })
                c.Top -= gap;
            this.ClientSize = new Size(this.ClientSize.Width, this.ClientSize.Height - gap);
        }

        #endregion

        #region Event Handlers

        private void AttachEventHandlers()
        {
            btnLogin.Click += BtnLogin_Click;
            this.AcceptButton = btnLogin;

            txtUsername.TextChanged += (s, e) => HideMessage();
            txtPassword.TextChanged += (s, e) => HideMessage();

            lnkForgotPassword.LinkClicked += LnkForgotPassword_LinkClicked;
            lnkNeedHelp.LinkClicked += LnkNeedHelp_LinkClicked;

            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(13, 98, 92);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(15, 118, 110);
            btnShowPassword.MouseEnter += (s, e) => btnShowPassword.BackColor = Color.FromArgb(230, 230, 230);
            btnShowPassword.MouseLeave += (s, e) => btnShowPassword.BackColor = Color.FromArgb(245, 245, 245);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            LoginButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        // Wired up by the designer.
        private void btnShowPassword_Click_1(object sender, EventArgs e)
        {
            bool reveal = txtPassword.PasswordChar != '\0';
            txtPassword.PasswordChar = reveal ? '\0' : '●';
            btnShowPassword.Text = reveal ? "Hide" : "Show";
            txtPassword.Focus();
        }

        private void RoleSelection_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateRolePanel();
        }

        private void UpdateRolePanel()
        {
            if (true)
            {
                pnlRoleSelection.BackColor = Color.FromArgb(240, 247, 246);

                Bitmap adminIcon = new Bitmap(20, 20);
                using (Graphics g = Graphics.FromImage(adminIcon))
                {
                    g.Clear(Color.Transparent);
                    using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                    {
                        g.DrawString("", iconFont, Brushes.Black, new PointF(0, 0));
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
                        g.DrawString("", iconFont, Brushes.Black, new PointF(0, 0));
                    }
                }
                picRoleIcon.Image = cashierIcon;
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
                "Accounts are created by your system Administrator — there is no public sign-up.\n\n" +
                "If you cannot sign in, ask an Administrator to create your account or reset your password.",
                "Login Help",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        #region Helper Methods

        private void CreatePlaceholderImages()
        {
            // Logo image
            Bitmap logoBitmap = new Bitmap(56, 56);
            using (Graphics g = Graphics.FromImage(logoBitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    const int r = 14, d = r * 2, s = 55;
                    path.AddArc(0, 0, d, d, 180, 90);
                    path.AddArc(s - d, 0, d, d, 270, 90);
                    path.AddArc(s - d, s - d, d, d, 0, 90);
                    path.AddArc(0, s - d, d, d, 90, 90);
                    path.CloseFigure();
                    using var fill = new SolidBrush(Color.FromArgb(15, 118, 110));
                    g.FillPath(fill, path);
                }
                using var pen = new Pen(Color.White, 4f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
                g.DrawLine(pen, 28, 17, 28, 39);
                g.DrawLine(pen, 17, 28, 39, 28);
            }
            picLogo.Image = logoBitmap;

            // Role icon (initial admin icon)
            Bitmap adminIcon = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(adminIcon))
            {
                g.Clear(Color.Transparent);
                using (Font iconFont = new Font("Segoe UI Emoji", 10F))
                {
                    g.DrawString("", iconFont, Brushes.Black, new PointF(0, 0));
                }
            }
            picRoleIcon.Image = adminIcon;
        }

        // "Remember Me" keeps the user name only, never the password.
        private static string RememberedUserPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Closewise", "remembered-user.txt");

        private void LoadRememberedUser()
        {
            string name = string.Empty;
            try { if (File.Exists(RememberedUserPath)) name = File.ReadAllText(RememberedUserPath).Trim(); }
            catch (Exception ex) { Serilog.Log.Warning(ex, "Could not read the remembered user name."); }

            txtUsername.Text = name;
            chkRememberMe.Checked = name.Length > 0;
            ActiveControl = name.Length > 0 ? txtPassword : txtUsername;
        }

        private void SaveRememberedUser(string username)
        {
            try
            {
                if (chkRememberMe.Checked)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(RememberedUserPath)!);
                    File.WriteAllText(RememberedUserPath, username);
                }
                else if (File.Exists(RememberedUserPath))
                {
                    File.Delete(RememberedUserPath);
                }
            }
            catch (Exception ex) { Serilog.Log.Warning(ex, "Could not save the remembered user name."); }
        }

        private void HideMessage()
        {
            pnlMessage.Visible = false;
        }

        #endregion
    }
}
