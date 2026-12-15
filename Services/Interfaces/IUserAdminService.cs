using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Account administration. There is NO public sign-up: only an Administrator can create
    /// accounts, assign roles, deactivate users or reset passwords. Every method re-checks that
    /// the acting user is an Administrator, so the rule holds even if a screen forgets to.
    /// </summary>
    public interface IUserAdminService
    {
        /// <summary>Returns null on success, otherwise a human-readable error.</summary>
        Task<string?> CreateUserAsync(string actingRole, int actingUserId, string username, string fullName, string role,
            string? email, string? phone, string password);

        Task<string?> UpdateUserAsync(string actingRole, int actingUserId, int userId, string fullName, string role,
            string? email, string? phone, bool isActive);

        Task<string?> ResetPasswordAsync(string actingRole, int actingUserId, int userId, string newPassword);

        /// <summary>Clears a lock caused by too many failed logins.</summary>
        Task<string?> UnlockUserAsync(string actingRole, int actingUserId, int userId);
    }
}
