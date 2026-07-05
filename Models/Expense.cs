namespace InventoryAndSalesManagementSystem.Models
{
    /// <summary>
    /// A single recorded business expense (Phase 9). Maps to the pre-existing <c>Expenses</c> table
    /// (seeded in Phase 3). <see cref="CategoryName"/> and <see cref="RecordedByName"/> are joined in
    /// for display and are not persisted columns on this row.
    /// </summary>
    public class Expense
    {
        public int ExpenseID { get; set; }
        public DateTime ExpenseDate { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty; // joined from ExpenseCategories
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public int? RecordedBy { get; set; }
        public string RecordedByName { get; set; } = string.Empty; // joined from Users
        public DateTime CreatedDate { get; set; }
    }
}
