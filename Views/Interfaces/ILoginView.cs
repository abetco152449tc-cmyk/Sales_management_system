namespace InventoryAndSalesManagementSystem.Views.Interfaces
{
    public enum MessageType
    {
        Error,
        Success,
        Info
    }

    public interface ILoginView
    {
        string Username { get; }
        string Password { get; }
        bool IsAdminRole { get; }
        bool RememberMe { get; }

        void ShowMessage(string message, MessageType type);
        void ShowProgress(bool show);
        void ClearForm();
        void NavigateToDashboard(bool isAdmin, string username);

        event EventHandler? LoginButtonClicked;
    }
}