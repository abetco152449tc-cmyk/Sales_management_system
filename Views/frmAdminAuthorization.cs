using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// A small modal that asks for administrator credentials to authorize a sensitive action a
    /// cashier initiated (currently: issuing a refund). Deliberately minimal — it reuses the
    /// existing <see cref="IAuthenticationService"/> and does not introduce any new permissions
    /// machinery. Built in code (no designer) to keep the addition self-contained.
    /// </summary>
    public partial class frmAdminAuthorization : Form
    {
        private readonly IAuthenticationService _authService;
        private readonly TextBox _txtUsername = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Label _lblError = new Label();
        private readonly Button _btnAuthorize = new Button();
        private readonly Button _btnCancel = new Button();

        /// <summary>Display name of the administrator who authorized the action (set on success).</summary>
        public string AuthorizedByFullName { get; private set; } = string.Empty;

        public frmAdminAuthorization(IAuthenticationService authService, string actionDescription)
        {
            _authService = authService;
            BuildUi(actionDescription);
        }

        private void BuildUi(string actionDescription)
        {
            this.Text = "Administrator Authorization";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(420, 250);
            this.Font = new Font("Segoe UI", 9F);

            var lblPrompt = new Label
            {
                AutoSize = false,
                Location = new Point(20, 18),
                Size = new Size(380, 40),
                Text = actionDescription
            };

            var lblUser = new Label { AutoSize = true, Location = new Point(20, 70), Text = "Administrator username" };
            _txtUsername.Location = new Point(20, 90);
            _txtUsername.Size = new Size(380, 25);

            var lblPass = new Label { AutoSize = true, Location = new Point(20, 122), Text = "Password" };
            _txtPassword.Location = new Point(20, 142);
            _txtPassword.Size = new Size(380, 25);
            _txtPassword.PasswordChar = '●';

            _lblError.AutoSize = false;
            _lblError.Location = new Point(20, 172);
            _lblError.Size = new Size(380, 20);
            _lblError.ForeColor = Color.FromArgb(198, 40, 40);
            _lblError.Text = string.Empty;

            _btnAuthorize.Text = "Authorize";
            _btnAuthorize.Size = new Size(110, 32);
            _btnAuthorize.Location = new Point(180, 205);
            _btnAuthorize.BackColor = Color.FromArgb(0, 120, 212);
            _btnAuthorize.ForeColor = Color.White;
            _btnAuthorize.FlatStyle = FlatStyle.Flat;
            _btnAuthorize.FlatAppearance.BorderSize = 0;
            _btnAuthorize.Click += async (s, e) => await AuthorizeAsync();

            _btnCancel.Text = "Cancel";
            _btnCancel.Size = new Size(90, 32);
            _btnCancel.Location = new Point(300, 205);
            _btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblPrompt);
            this.Controls.Add(lblUser);
            this.Controls.Add(_txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(_txtPassword);
            this.Controls.Add(_lblError);
            this.Controls.Add(_btnAuthorize);
            this.Controls.Add(_btnCancel);

            this.AcceptButton = _btnAuthorize;
            this.CancelButton = _btnCancel;
        }

        private async Task AuthorizeAsync()
        {
            var username = _txtUsername.Text.Trim();
            var password = _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                _lblError.Text = "Enter an administrator username and password.";
                return;
            }

            _btnAuthorize.Enabled = false;
            _lblError.Text = string.Empty;
            try
            {
                // isAdmin: true — AuthenticateAsync only succeeds when the account's role is
                // "Administrator", so a cashier's own credentials cannot self-authorize.
                var result = await _authService.AuthenticateAsync(username, password, true);
                if (result.Success && result.User != null)
                {
                    AuthorizedByFullName = result.User.FullName;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _lblError.Text = "Not a valid administrator account.";
                    _txtPassword.Clear();
                    _txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                _lblError.Text = $"Authorization error: {ex.Message}";
            }
            finally
            {
                _btnAuthorize.Enabled = true;
            }
        }
    }
}
