using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// User management — Administrator only. There is no public sign-up: this screen is the only
    /// way accounts are created. Add users, assign one of four roles (Administrator, Manager,
    /// Inventory Analyst, Cashier), edit, deactivate, unlock and reset passwords.
    /// </summary>
    public partial class frmUsers : Form
    {
        private readonly IDataAccessService _dataAccess;
        private readonly IUserAdminService _admin;
        private readonly ICurrentUserSession _session;

        private List<User> _users = new();

        public frmUsers(IDataAccessService dataAccess, IUserAdminService admin, ICurrentUserSession session)
        {
            _dataAccess = dataAccess;
            _admin = admin;
            _session = session;

            InitializeComponent();

            Load += async (s, e) => await LoadUsersAsync();
            dgvUsers.SelectionChanged += (s, e) => UpdateButtons();
            dgvUsers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
            _btnAdd.Click += (s, e) => AddUser();
            _btnEdit.Click += (s, e) => EditSelected();
            _btnReset.Click += async (s, e) => await ResetPasswordAsync();
            _btnUnlock.Click += async (s, e) => await UnlockAsync();
            _btnToggle.Click += async (s, e) => await ToggleActiveAsync();

            ModernTheme.Apply(this);
            ModernTheme.WhitenHeader(pnlHeader, lblTitle, lblSubtitle);
            lblSubtitle.ForeColor = ModernTheme.TextSecondary;
            lblCount.ForeColor = ModernTheme.TextSecondary;
            _btnAdd.BackColor = ModernTheme.PrimaryButton;
            _btnAdd.ForeColor = Color.White;
            _btnAdd.FlatAppearance.BorderSize = 0;
            UpdateButtons();
        }

        private User? Selected =>
            dgvUsers.SelectedRows.Count > 0 && dgvUsers.SelectedRows[0].Tag is User u ? u : null;

        private void UpdateButtons()
        {
            var u = Selected;
            bool has = u != null;
            _btnEdit.Enabled = _btnReset.Enabled = _btnToggle.Enabled = has;
            _btnUnlock.Enabled = has && u!.FailedLoginAttempts >= 3;
            _btnToggle.Text = has && !u!.IsActive ? "Activate" : "Deactivate";
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                int? keep = Selected?.UserID;
                _users = await _dataAccess.GetAllUsersAsync();
                dgvUsers.Rows.Clear();
                foreach (var user in _users)
                {
                    string status = !user.IsActive ? "Inactive" : user.FailedLoginAttempts >= 3 ? "Locked" : "Active";
                    int i = dgvUsers.Rows.Add(user.FullName, user.Username, user.Role, user.Email ?? "", user.Phone ?? "", status,
                        user.LastLoginDate.HasValue ? user.LastLoginDate.Value.ToString("yyyy-MM-dd HH:mm") : "Never");
                    var row = dgvUsers.Rows[i];
                    row.Tag = user;
                    if (status != "Active") row.DefaultCellStyle.ForeColor = status == "Locked" ? ModernTheme.ErrorRed : Color.FromArgb(150, 150, 150);
                    if (keep == user.UserID) row.Selected = true;
                }
                if (keep == null) dgvUsers.ClearSelection();

                lblCount.Text = $"{_users.Count} user(s)   ·   {_users.Count(u => u.IsActive)} active   ·   " +
                                string.Join("   ·   ", RolePolicy.AllRoles.Select(r => $"{r}: {_users.Count(u => u.Role == r)}"));
                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void AddUser()
        {
            using var dlg = new frmUserEditor(_admin, _session);
            if (dlg.ShowDialog(this) == DialogResult.OK) await LoadUsersAsync();
        }

        private async void EditSelected()
        {
            var u = Selected;
            if (u == null) return;
            using var dlg = new frmUserEditor(_admin, _session, u);
            if (dlg.ShowDialog(this) == DialogResult.OK) await LoadUsersAsync();
        }

        private async Task ResetPasswordAsync()
        {
            var u = Selected;
            if (u == null) return;
            var pw = PromptPassword($"New password for {u.FullName} ({u.Username}):");
            if (pw == null) return;
            var error = await _admin.ResetPasswordAsync(_session.Role, _session.UserId, u.UserID, pw);
            if (error != null) { MessageBox.Show(error, "Cannot reset password", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show($"Password reset for {u.Username}. Tell them to keep it private.", "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadUsersAsync();
        }

        private async Task UnlockAsync()
        {
            var u = Selected;
            if (u == null) return;
            var error = await _admin.UnlockUserAsync(_session.Role, _session.UserId, u.UserID);
            if (error != null) MessageBox.Show(error, "Cannot unlock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            await LoadUsersAsync();
        }

        private async Task ToggleActiveAsync()
        {
            var u = Selected;
            if (u == null) return;
            bool activate = !u.IsActive;
            if (!activate && MessageBox.Show($"Deactivate {u.FullName}? They will no longer be able to sign in.", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var error = await _admin.UpdateUserAsync(_session.Role, _session.UserId, u.UserID, u.FullName, u.Role, u.Email, u.Phone, activate);
            if (error != null) MessageBox.Show(error, "Cannot change status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            await LoadUsersAsync();
        }

        // Small modal password prompt (masked). Returns null if cancelled.
        private string? PromptPassword(string prompt)
        {
            using var dlg = new frmResetPassword(prompt, Services.UserAdminService.MinPasswordLength);
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.NewPassword : null;
        }
    }
}
