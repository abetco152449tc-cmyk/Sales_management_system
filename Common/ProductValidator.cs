using System.Linq;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Pure, UI-free validation for the product editor (Phase 7). Kept out of the WinForms form so
    /// the required-field rules can be unit-tested directly (see ProductValidatorTests) and reused by
    /// both the Add and Edit paths. Returns the first human-readable error, or <c>null</c> when the
    /// input is acceptable to save.
    /// </summary>
    public static class ProductValidator
    {
        public static string? Validate(
            string? productName,
            int? categoryId,
            decimal sellingPrice,
            decimal costPrice,
            int reorderLevel = 0,
            int? maxStockLevel = null,
            string? unitOfMeasure = null,
            bool requireUnit = false)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return "Product name is required.";

            if (IsPlaceholderName(productName))
                return "Please enter the real product name (e.g. \"Paracetamol 500mg\"), not a placeholder like \"test\" or \"item 1\".";

            if (requireUnit && string.IsNullOrWhiteSpace(unitOfMeasure))
                return "Please select a unit of measure.";

            if (categoryId is null or <= 0)
                return "Please select a category.";

            if (sellingPrice <= 0)
                return "Selling price must be greater than zero.";

            if (costPrice < 0)
                return "Cost price cannot be negative.";

            if (reorderLevel < 0)
                return "Reorder level cannot be negative.";

            if (maxStockLevel is int max && max > 0 && max < reorderLevel)
                return "Maximum stock level cannot be less than the reorder level.";

            return null;
        }

        private static readonly string[] PlaceholderWords =
            { "test", "testing", "dummy", "sample", "asdf", "qwerty", "sdfsdf", "xxx", "abc", "lorem", "foo", "bar", "product", "item", "name", "untitled", "new product" };

        /// <summary>
        /// True for obvious dummy names: too short, no letters, a single repeated character, or only
        /// placeholder words optionally followed by a number ("Product 1", "test", "Item 23").
        /// </summary>
        public static bool IsPlaceholderName(string? name)
        {
            var n = (name ?? string.Empty).Trim();
            if (n.Length < 3) return true;
            if (!n.Any(char.IsLetter)) return true;
            var letters = n.Where(char.IsLetterOrDigit).ToArray();
            if (letters.Length > 0 && letters.Distinct().Count() == 1) return true;

            var stripped = new string(n.ToLowerInvariant().Where(c => !char.IsDigit(c) && c != '#' && c != '-' && c != '_').ToArray())
                .Replace("(copy)", string.Empty).Trim();
            return PlaceholderWords.Contains(stripped);
        }
    }
}
