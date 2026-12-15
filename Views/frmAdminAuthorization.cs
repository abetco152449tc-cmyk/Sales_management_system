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
    /// machinery.
    /// </summary>
    public partial class frmAdminAuthorization : Form
    {
        private readonly IAuthenticationService _authService;
        /// <summary>Display name of the administrator who authorized the action (set on success).</summary>
        public string AuthorizedByFullName { get; private set; } = string.Empty;

        /// <summary>UserID of the approving manager/administrator (set on success).</summary>
        public int AuthorizedByUserId { get; private set; }

        public frmAdminAuthorization(IAuthenticationService authService, string actionDescription)
        {
            _authService = authService;
            InitializeComponent();
            lblPrompt.Text = actionDescription;
            _btnAuthorize.Click += async (s, e) => await AuthorizeAsync();
            Common.ModernTheme.Apply(this);
        }

        private async Task AuthorizeAsync()
        {
            var username = _txtUsername.Text.Trim();
            var password = _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                _lblError.Text = "Enter a manager username and password.";
                return;
            }

            _btnAuthorize.Enabled = false;
            _lblError.Text = string.Empty;
            try
            {
                // Credentials must be valid AND belong to a Manager or Administrator, so a
                // cashier's own login can never approve their own refund.
                var result = await _authService.AuthenticateAsync(username, password, false);
                if (result.Success && result.User != null && Common.RolePolicy.IsApprover(result.User.Role))
                {
                    AuthorizedByFullName = result.User.FullName;
                    AuthorizedByUserId = result.User.UserID;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _lblError.Text = "Not a valid Manager or Administrator account.";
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
