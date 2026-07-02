using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Holds the identity of the user who is currently logged in. Registered as a singleton so
    /// the same instance is shared by every service, presenter and form. Populated at successful
    /// login and read wherever the app previously hardcoded <c>CashierID = 1</c> / "Current User".
    /// </summary>
    public interface ICurrentUserSession
    {
        bool IsAuthenticated { get; }

        /// <summary>The logged-in user's <c>Users.UserID</c>, or 0 when nobody is signed in.</summary>
        int UserId { get; }

        /// <summary>The logged-in user's username, or empty when nobody is signed in.</summary>
        string Username { get; }

        /// <summary>The logged-in user's display name, or empty when nobody is signed in.</summary>
        string FullName { get; }

        /// <summary>"Administrator" or "Cashier", or empty when nobody is signed in.</summary>
        string Role { get; }

        /// <summary>The full user record, or null when nobody is signed in.</summary>
        User? User { get; }

        /// <summary>Records the given user as the current session (called at successful login).</summary>
        void SignIn(User user);

        /// <summary>Clears the current session (called at logout).</summary>
        void SignOut();
    }
}
