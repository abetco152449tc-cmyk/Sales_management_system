using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Phase 9 (Task 4): a small Settings screen. The store name/address/phone are genuinely stored
    /// and editable (persisted via <see cref="ISettingsService"/> in the <c>AppSettings</c> table) —
    /// not a hardcoded string. The old hardcoded "Asante Pharmacy" dashboard header was removed as a
    /// fake in Phase 5b; this is its honest, editable home. Currency is fixed to Philippine Peso for this
    /// deployment and is shown read-only.
    /// </summary>
    public partial class frmSettings : Form
    {
        private readonly ISettingsService _settingsService;

        public frmSettings(ISettingsService settingsService)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakePrimary(btnSave);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakeSecondary(btnClose);
            _settingsService = settingsService;
            CancelButton = btnClose;
            AcceptButton = btnSave;

            lblCurrency.Text = $"Philippine Peso  ({CurrencyFormatter.Symbol} / PHP)  —  fixed for this deployment";

            this.Load += FrmSettings_Load;
            btnSave.Click += BtnSave_Click;
            btnClose.Click += (s, e) => this.Close();

            // Clearing the "Saved" note as soon as the user edits keeps the confirmation honest.
            txtStoreName.TextChanged += (s, e) => lblStatus.Text = "";
            txtAddress.TextChanged += (s, e) => lblStatus.Text = "";
            txtPhone.TextChanged += (s, e) => lblStatus.Text = "";
        }

        private async void FrmSettings_Load(object? sender, EventArgs e)
        {
            try
            {
                var profile = await _settingsService.GetStoreProfileAsync();
                txtStoreName.Text = profile.StoreName;
                txtAddress.Text = profile.Address;
                txtPhone.Text = profile.Phone;
                lblStatus.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading settings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            var profile = new StoreProfile
            {
                StoreName = txtStoreName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            btnSave.Enabled = false;
            try
            {
                await _settingsService.SaveStoreProfileAsync(profile);
                lblStatus.Text = "Saved ✓";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}
