using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    public class UserAdminService : IUserAdminService
    {
        public const int MinPasswordLength = 6;
        private const string NotAllowed = "Only an Administrator can manage user accounts.";

        private readonly string _connectionString;
        private readonly IAuditService _audit;

        public UserAdminService(IConfiguration configuration, IAuditService audit)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
            _audit = audit;
        }

        public async Task<string?> CreateUserAsync(string actingRole, int actingUserId, string username, string fullName,
            string role, string? email, string? phone, string password)
        {
            if (!RolePolicy.CanManageUsers(actingRole)) return NotAllowed;

            username = (username ?? string.Empty).Trim();
            fullName = (fullName ?? string.Empty).Trim();
            if (username.Length < 3) return "Username must be at least 3 characters.";
            if (username.Any(char.IsWhiteSpace)) return "Username cannot contain spaces.";
            if (fullName.Length == 0) return "Full name is required.";
            if (!RolePolicy.IsValidRole(role)) return "Please choose a role.";
            var passwordError = ValidatePassword(password);
            if (passwordError != null) return passwordError;

            role = RolePolicy.Normalize(role);
            using var c = new SqlConnection(_connectionString);
            var taken = await c.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users WHERE Username = @username", new { username });
            if (taken > 0) return $"The username \"{username}\" is already taken.";

            var hash = BCrypt.Net.BCrypt.HashPassword(password, 12);
            var id = await c.ExecuteScalarAsync<int>(@"
                INSERT INTO Users (Username, PasswordHash, PasswordSalt, FullName, Role, Email, Phone, IsActive, CreatedBy)
                VALUES (@username, @hash, '', @fullName, @role, NULLIF(@email, ''), NULLIF(@phone, ''), 1, @actingUserId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new { username, hash, fullName, role, email = email?.Trim(), phone = phone?.Trim(), actingUserId });

            await _audit.LogAsync(actingUserId, "User Created", "Users", id, $"{username} ({role})");
            return null;
        }

        public async Task<string?> UpdateUserAsync(string actingRole, int actingUserId, int userId, string fullName,
            string role, string? email, string? phone, bool isActive)
        {
            if (!RolePolicy.CanManageUsers(actingRole)) return NotAllowed;
            if (string.IsNullOrWhiteSpace(fullName)) return "Full name is required.";
            if (!RolePolicy.IsValidRole(role)) return "Please choose a role.";
            role = RolePolicy.Normalize(role);

            using var c = new SqlConnection(_connectionString);
            var current = await c.QueryFirstOrDefaultAsync<(string Username, string Role, bool IsActive)?>(
                "SELECT Username, Role, IsActive FROM Users WHERE UserID = @userId", new { userId });
            if (current == null) return "User not found.";

            if (userId == actingUserId && !isActive) return "You cannot deactivate your own account.";

            // Never leave the system without an active administrator.
            bool losesAdmin = RolePolicy.IsAdministrator(current.Value.Role) && current.Value.IsActive
                              && (!RolePolicy.IsAdministrator(role) || !isActive);
            if (losesAdmin)
            {
                var others = await c.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Users WHERE Role = 'Administrator' AND IsActive = 1 AND UserID <> @userId", new { userId });
                if (others == 0) return "This is the only active Administrator. Create another Administrator first.";
            }

            await c.ExecuteAsync(@"
                UPDATE Users SET FullName = @fullName, Role = @role, Email = NULLIF(@email, ''), Phone = NULLIF(@phone, ''),
                       IsActive = @isActive, ModifiedDate = GETDATE(), ModifiedBy = @actingUserId
                WHERE UserID = @userId",
                new { fullName = fullName.Trim(), role, email = email?.Trim(), phone = phone?.Trim(), isActive, actingUserId, userId });

            await _audit.LogAsync(actingUserId, "User Updated", "Users", userId,
                $"{current.Value.Username}: role {current.Value.Role} -> {role}, active {isActive}");
            return null;
        }

        public async Task<string?> ResetPasswordAsync(string actingRole, int actingUserId, int userId, string newPassword)
        {
            if (!RolePolicy.CanManageUsers(actingRole)) return NotAllowed;
            var passwordError = ValidatePassword(newPassword);
            if (passwordError != null) return passwordError;

            using var c = new SqlConnection(_connectionString);
            var hash = BCrypt.Net.BCrypt.HashPassword(newPassword, 12);
            var rows = await c.ExecuteAsync(@"
                UPDATE Users SET PasswordHash = @hash, FailedLoginAttempts = 0, ModifiedDate = GETDATE(), ModifiedBy = @actingUserId
                WHERE UserID = @userId", new { hash, actingUserId, userId });
            if (rows == 0) return "User not found.";

            await _audit.LogAsync(actingUserId, "Password Reset", "Users", userId, "Password reset by administrator");
            return null;
        }

        public async Task<string?> UnlockUserAsync(string actingRole, int actingUserId, int userId)
        {
            if (!RolePolicy.CanManageUsers(actingRole)) return NotAllowed;
            using var c = new SqlConnection(_connectionString);
            var rows = await c.ExecuteAsync("UPDATE Users SET FailedLoginAttempts = 0 WHERE UserID = @userId", new { userId });
            if (rows == 0) return "User not found.";
            await _audit.LogAsync(actingUserId, "User Unlocked", "Users", userId, "Failed-login lock cleared");
            return null;
        }

        private static string? ValidatePassword(string? password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
                return $"Password must be at least {MinPasswordLength} characters.";
            return null;
        }
    }
}
