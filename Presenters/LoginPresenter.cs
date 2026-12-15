using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views.Interfaces;

namespace InventoryAndSalesManagementSystem.Presenters
{
    public class LoginPresenter : ILoginPresenter
    {
        private ILoginView? _view;
        private bool _busy;
        private readonly IAuthenticationService _authService;
        private readonly ICurrentUserSession _session;

        public LoginPresenter(IAuthenticationService authService, ICurrentUserSession session)
        {
            _authService = authService;
            _session = session;
        }

        public void SetView(ILoginView view)
        {
            _view = view;
            _view.LoginButtonClicked += OnLoginClicked;
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            // Enter or a second click while signing in must not start another login.
            if (_view == null || _busy) return;

            // Validation
            if (!ValidateInput(out string errorMessage))
            {
                _view.ShowMessage(errorMessage, MessageType.Error);
                return;
            }

            _busy = true;
            _view.ShowProgress(true);

            try
            {
                // Authenticate via service
                var result = await _authService.AuthenticateAsync(
                    _view.Username,
                    _view.Password,
                    _view.IsAdminRole
                );

                _view.ShowProgress(false);

                if (result.Success)
                {
                    // Record the real logged-in user so POS/Inventory/forms stop hardcoding user #1.
                    _session.SignIn(result.User!);

                    _view.ShowMessage("Login successful! Redirecting...", MessageType.Success);
                    await Task.Delay(500);
                    _view.NavigateToDashboard(result.IsAdmin, result.Username);

                    // The dashboard/POS form is shown modally; when it closes control returns here
                    // and the login form is reused for the next user, so clear the stale session.
                    _session.SignOut();
                }
                else
                {
                    _view.ShowMessage(result.ErrorMessage, MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                _view.ShowProgress(false);
                Serilog.Log.Error(ex, "Sign-in failed.");
                _view.ShowMessage($"An error occurred: {ex.Message}", MessageType.Error);
            }
            finally
            {
                _busy = false;
            }
        }

        private bool ValidateInput(out string errorMessage)
        {
            if (_view == null)
            {
                errorMessage = "View not initialized";
                return false;
            }

            if (string.IsNullOrWhiteSpace(_view.Username))
            {
                errorMessage = "Username is required";
                return false;
            }

            if (_view.Username.Length < 3)
            {
                errorMessage = "Username must be at least 3 characters";
                return false;
            }

            if (string.IsNullOrEmpty(_view.Password))
            {
                errorMessage = "Password is required";
                return false;
            }

            if (_view.Password.Length < 6)
            {
                errorMessage = "Password must be at least 6 characters";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}