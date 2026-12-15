using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>Add / edit a user. Only reachable by an Administrator (the Users screen is admin-only).</summary>
    public partial class frmUserEditor : Form
    {
        private readonly IUserAdminService _service;
        private readonly ICurrentUserSession _session;
        private readonly User? _editing;

        public frmUserEditor(IUserAdminService service, ICurrentUserSession session, User? editing = null)
        {
            _service = service;
            _session = session;
            _editing = editing;

            InitializeComponent();
            _cmbRole.Items.AddRange(RolePolicy.AllRoles);
            ApplyMode(editing == null);

            foreach (var caption in new[] { lblFullName, lblUsername, lblRole, lblEmail, lblPhone, lblPassword, lblConfirm })
                caption.ForeColor = ModernTheme.TextSecondary;
            _lblRoleInfo.ForeColor = ModernTheme.TextSecondary;
            _lblError.ForeColor = ModernTheme.ErrorRed;

            _cmbRole.SelectedIndexChanged += (s, e) => _lblRoleInfo.Text = DescribeRole(_cmbRole.SelectedItem as string);
            _btnSave.Click += async (s, e) => await SaveAsync();

            if (editing != null)
            {
                _txtFullName.Text = editing.FullName;
                _txtUsername.Text = editing.Username;
                _txtUsername.ReadOnly = true;
                _txtUsername.BackColor = SystemColors.Control;
                _cmbRole.SelectedItem = RolePolicy.Normalize(editing.Role);
                _txtEmail.Text = editing.Email;
                _txtPhone.Text = editing.Phone;
                _chkActive.Checked = editing.IsActive;
            }
            else
            {
                _cmbRole.SelectedItem = RolePolicy.CashierRole;
            }

            ModernTheme.Apply(this);
            BackColor = Color.White;
            _btnSave.BackColor = ModernTheme.PrimaryButton;
            _btnSave.ForeColor = Color.White;
            _btnSave.FlatAppearance.BorderSize = 0;
        }

        /// <summary>
        /// The designer holds the "Add User" layout. Edit mode drops the password block and
        /// shows the Active checkbox; the controls below slide up to close the gap.
        /// </summary>
        private void ApplyMode(bool adding)
        {
            Text = adding ? "Add User" : "Edit User";
            int up = DialogTheme.Scale(this, adding ? 30 : 118);   // 30 = unused checkbox row, 118 = password block
            pnlPassword.Visible = adding;
            _chkActive.Visible = !adding;
            if (!adding) _chkActive.Top -= up;
            _lblError.Top -= up;
            _btnSave.Top -= up;
            _btnCancel.Top -= up;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - up);
        }

        public static string DescribeRole(string? role) => role switch
        {
            RolePolicy.AdministratorRole => "Full access. The only role that can add users, assign roles and change settings.",
            RolePolicy.ManagerRole => "Dashboard, POS, Inventory, Reports, Expenses and Audit Report. Approves refunds.",
            RolePolicy.InventoryAnalystRole => "Inventory, stock in / write-offs, Reports and Audit Report. No POS or user access.",
            RolePolicy.CashierRole => "Point of Sale only: ring up sales, suspend / resume, request refunds.",
            _ => string.Empty
        };

        private async Task SaveAsync()
        {
            _lblError.Text = string.Empty;
            if (_editing == null && _txtPassword.Text != _txtConfirm.Text)
            {
                _lblError.Text = "Passwords do not match.";
                return;
            }

            _btnSave.Enabled = false;
            try
            {
                var role = _cmbRole.SelectedItem as string ?? string.Empty;
                string? error = _editing == null
                    ? await _service.CreateUserAsync(_session.Role, _session.UserId, _txtUsername.Text, _txtFullName.Text, role,
                        _txtEmail.Text, _txtPhone.Text, _txtPassword.Text)
                    : await _service.UpdateUserAsync(_session.Role, _session.UserId, _editing.UserID, _txtFullName.Text, role,
                        _txtEmail.Text, _txtPhone.Text, _chkActive.Checked);

                if (error != null) { _lblError.Text = error; return; }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = $"Could not save: {ex.Message}";
            }
            finally
            {
                _btnSave.Enabled = true;
            }
        }
    }
}
