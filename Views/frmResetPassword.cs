using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>Small masked prompt for an administrator to type a user's new password.</summary>
    public partial class frmResetPassword : Form
    {
        /// <summary>The password typed by the administrator (valid when the dialog returns OK).</summary>
        public string NewPassword => txtPassword.Text;

        public frmResetPassword(string prompt, int minLength)
        {
            InitializeComponent();
            lblPrompt.Text = prompt;
            lblInfo.Text = $"Minimum {minLength} characters.";
            ModernTheme.Apply(this);
            BackColor = Color.White;
            lblInfo.ForeColor = ModernTheme.TextSecondary;
        }
    }
}
