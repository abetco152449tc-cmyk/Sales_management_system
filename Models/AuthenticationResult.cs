namespace InventoryAndSalesManagementSystem.Models
{
    public class AuthenticationResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public User? User { get; set; }
        public bool IsAdmin => User?.Role == "Administrator";
        public string Username => User?.Username ?? string.Empty;

        public static AuthenticationResult Successful(User user)
        {
            return new AuthenticationResult
            {
                Success = true,
                User = user
            };
        }

        public static AuthenticationResult Failed(string errorMessage)
        {
            return new AuthenticationResult
            {
                Success = false,
                ErrorMessage = errorMessage
            };
        }
    }
}