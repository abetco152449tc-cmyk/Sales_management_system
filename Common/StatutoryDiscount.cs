namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>Senior Citizen / PWD discount rules (pure, unit-tested).</summary>
    public static class StatutoryDiscount
    {
        public const string None = "None";
        public const string SeniorCitizen = "Senior Citizen";
        public const string Pwd = "PWD";

        /// <summary>Statutory discount rate (20%).</summary>
        public const decimal Rate = 0.20m;

        public static readonly string[] Types = { None, SeniorCitizen, Pwd };

        public static bool IsStatutory(string? type) =>
            string.Equals(type, SeniorCitizen, System.StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, Pwd, System.StringComparison.OrdinalIgnoreCase);

        /// <summary>Discount amount for a subtotal; zero for "None"/unknown types.</summary>
        public static decimal Compute(string? type, decimal subtotal) =>
            IsStatutory(type) ? System.Math.Round(subtotal * Rate, 2, System.MidpointRounding.AwayFromZero) : 0m;

        /// <summary>Returns an error message if the ID number is missing/too short, otherwise null.</summary>
        public static string? ValidateIdNumber(string? type, string? idNumber)
        {
            if (!IsStatutory(type)) return null;
            var id = idNumber?.Trim() ?? string.Empty;
            if (id.Length == 0) return $"Enter the {type} ID number to apply the discount.";
            if (id.Length < 4) return $"The {type} ID number looks too short.";
            return null;
        }
    }
}
