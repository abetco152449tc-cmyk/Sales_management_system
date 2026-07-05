using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Phase 9 (Task 2): a simple, read-only list of system users (name, username, role, contact,
    /// active status, last login). Rounds out the UAC picture without building the security-sensitive
    /// account-creation / password-management surface, which is explicitly out of scope for this
    /// phase. The query deliberately never returns password material.
    /// </summary>
    public partial class frmUsers : Form
    {
        private readonly IDataAccessService _dataAccess;

        public frmUsers(IDataAccessService dataAccess)
        {
            InitializeComponent();
            _dataAccess = dataAccess;
            this.Load += FrmUsers_Load;
        }

        private async void FrmUsers_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await _dataAccess.GetAllUsersAsync();
                dgvUsers.Rows.Clear();

                foreach (var user in users)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dgvUsers,
                        user.FullName,
                        user.Username,
                        user.Role,
                        user.Email ?? string.Empty,
                        user.Phone ?? string.Empty,
                        user.IsActive ? "Active" : "Inactive",
                        user.LastLoginDate.HasValue ? user.LastLoginDate.Value.ToString("yyyy-MM-dd HH:mm") : "Never");

                    // Grey-out inactive accounts so the status reads at a glance.
                    if (!user.IsActive)
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);

                    dgvUsers.Rows.Add(row);
                }

                dgvUsers.ClearSelection();

                int active = users.Count(u => u.IsActive);
                lblCount.Text = $"{users.Count} user(s)   ·   {active} active";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
