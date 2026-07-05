namespace InventoryAndSalesManagementSystem.Models
{
    /// <summary>
    /// A category an expense can be filed under (Phase 9). Maps to the pre-existing
    /// <c>ExpenseCategories</c> table (seeded in Phase 3, e.g. "Rent", "Utilities", "Salaries").
    /// </summary>
    public class ExpenseCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        // Shown directly in a ComboBox, so the display text is the category name.
        public override string ToString() => CategoryName;
    }
}
