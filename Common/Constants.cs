using Microsoft.VisualBasic;
using System.Drawing;

namespace InventoryAndSalesManagementSystem.Common
{
    public static class AppConstants
    {
        public static class Colors
        {
            public static readonly Color PrimaryBlue = Color.FromArgb(0, 120, 212);
            public static readonly Color PrimaryBlueHover = Color.FromArgb(16, 110, 190);
            public static readonly Color AdminBackground = Color.FromArgb(243, 249, 253);
            public static readonly Color CashierBackground = Color.FromArgb(255, 254, 243);
            public static readonly Color ErrorBackground = Color.FromArgb(254, 246, 246);
            public static readonly Color ErrorText = Color.FromArgb(68, 39, 38);
            public static readonly Color SuccessBackground = Color.FromArgb(241, 250, 241);
            public static readonly Color SuccessText = Color.FromArgb(19, 64, 29);
            public static readonly Color InfoBackground = Color.FromArgb(243, 249, 253);
            public static readonly Color InfoText = Color.FromArgb(0, 62, 107);
            public static readonly Color LightGray = Color.FromArgb(245, 245, 245);
            public static readonly Color BorderGray = Color.FromArgb(200, 200, 200);
        }

        public static class Credentials
        {
            // DEMO ONLY - Remove in production and use database
            public const string ADMIN_USERNAME = "admin";
            public const string ADMIN_PASSWORD = "admin123";
            public const string CASHIER_USERNAME = "cashier";
            public const string CASHIER_PASSWORD = "cashier123";
        }

        public static class Messages
        {
            public const string USERNAME_REQUIRED = "Please enter your username";
            public const string USERNAME_MIN_LENGTH = "Username must be at least 3 characters";
            public const string PASSWORD_REQUIRED = "Please enter your password";
            public const string PASSWORD_MIN_LENGTH = "Password must be at least 6 characters";
            public const string INVALID_CREDENTIALS = "Invalid username or password";
            public const string LOGIN_SUCCESS = "Login successful! Redirecting...";
        }
    }
}

