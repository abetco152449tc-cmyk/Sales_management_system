using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    public interface IDataAccessService
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task<bool> UpdateLastLoginAsync(int userId);
        Task<bool> IncrementFailedLoginAttemptsAsync(int userId);
        Task<bool> ResetFailedLoginAttemptsAsync(int userId);
        Task<bool> TestConnectionAsync();
    }
}