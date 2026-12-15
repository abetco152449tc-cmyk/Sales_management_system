using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using Serilog;

namespace InventoryAndSalesManagementSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IDataAccessService _dataAccess;

        public AuthenticationService(IDataAccessService dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<AuthenticationResult> AuthenticateAsync(string username, string password, bool isAdmin)
        {
            try
            {
                // 1. Retrieve user from database
                var user = await _dataAccess.GetUserByUsernameAsync(username);

                if (user == null)
                {
                    Log.Warning("Login failed for username {Username}: user not found", username);
                    return AuthenticationResult.Failed("Invalid username or password");
                }

                // 2. Check account status
                if (!user.IsActive)
                {
                    Log.Warning("Login blocked for {Username}: account inactive", username);
                    return AuthenticationResult.Failed("Account is inactive. Contact administrator.");
                }

                if (user.FailedLoginAttempts >= 3)
                {
                    Log.Warning("Login blocked for {Username}: account locked ({Attempts} failed attempts)",
                        username, user.FailedLoginAttempts);
                    return AuthenticationResult.Failed("Account locked due to multiple failed attempts.");
                }

                // 3. Verify password using BCrypt
                bool passwordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                if (!passwordValid)
                {
                    await _dataAccess.IncrementFailedLoginAttemptsAsync(user.UserID);
                    Log.Warning("Login failed for {Username}: incorrect password", username);
                    return AuthenticationResult.Failed("Invalid username or password");
                }

                // 4. Role. Users no longer pick a role at login — it comes from their account.
                //    Legacy callers that pass isAdmin=true still demand an Administrator account.
                if (!RolePolicy.IsValidRole(user.Role) || (isAdmin && !RolePolicy.IsAdministrator(user.Role)))
                {
                    Log.Warning("Login failed for {Username}: role not permitted (role={Role}, adminRequired={IsAdmin})",
                        username, user.Role, isAdmin);
                    return AuthenticationResult.Failed("Invalid username or password");
                }

                // 5. Reset failed attempts and update last login
                await _dataAccess.ResetFailedLoginAttemptsAsync(user.UserID);
                await _dataAccess.UpdateLastLoginAsync(user.UserID);

                // 6. Return success
                Log.Information("Login succeeded for {Username} (UserID {UserID}, role {Role})",
                    user.Username, user.UserID, user.Role);
                return AuthenticationResult.Successful(user);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Authentication error for username {Username}", username);
                return AuthenticationResult.Failed("An error occurred during authentication");
            }
        }
    }
}