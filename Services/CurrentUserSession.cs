using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using Serilog;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <inheritdoc cref="ICurrentUserSession"/>
    public class CurrentUserSession : ICurrentUserSession
    {
        private User? _user;

        public bool IsAuthenticated => _user != null;
        public int UserId => _user?.UserID ?? 0;
        public string Username => _user?.Username ?? string.Empty;
        public string FullName => _user?.FullName ?? string.Empty;
        public string Role => _user?.Role ?? string.Empty;
        public User? User => _user;

        public void SignIn(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            Log.Information("Session started for {Username} (UserID {UserID}, role {Role})",
                user.Username, user.UserID, user.Role);
        }

        public void SignOut()
        {
            if (_user != null)
            {
                Log.Information("Session ended for {Username} (UserID {UserID})", _user.Username, _user.UserID);
            }
            _user = null;
        }
    }
}
