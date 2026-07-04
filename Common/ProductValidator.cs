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
            int? maxStockLevel = null)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return "Product name is required.";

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
    }
}
