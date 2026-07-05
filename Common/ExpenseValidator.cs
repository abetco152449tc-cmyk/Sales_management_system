namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Pure, UI-free validation for the Expenses editor (Phase 9), mirroring
    /// <see cref="ProductValidator"/>. Kept out of the WinForms form so the required-field rules can
    /// be unit-tested directly and reused by both the Add and Edit paths. Returns the first
    /// human-readable error, or <c>null</c> when the input is acceptable to save.
    /// </summary>
    public static class ExpenseValidator
    {
        public static string? Validate(int? categoryId, string? description, decimal amount)
        {
            if (categoryId is null or <= 0)
                return "Please select an expense category.";

            if (string.IsNullOrWhiteSpace(description))
                return "Description is required.";

            if (amount <= 0)
                return "Amount must be greater than zero.";

            return null;
        }
    }
}
