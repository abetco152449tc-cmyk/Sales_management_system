using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IDataAccessService
    {
        Task<User?> GetUserByUsernameAsync(string username);
        // Read-only user list for the Users screen (Phase 9). No password material is returned.
        Task<List<User>> GetAllUsersAsync();
        Task<bool> UpdateLastLoginAsync(int userId);
        Task<bool> IncrementFailedLoginAttemptsAsync(int userId);
        Task<bool> ResetFailedLoginAttemptsAsync(int userId);
        Task<bool> TestConnectionAsync();
    }
}