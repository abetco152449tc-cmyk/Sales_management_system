namespace InventoryAndSalesManagementSystem.Models
{
    public class BulkUpdateRequest
    {
        public string UpdateField { get; set; } = string.Empty; // Category, Supplier, Markup, TaxRate
        public string NewValue { get; set; } = string.Empty;
        public List<int> ProductIDs { get; set; } = new List<int>();
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime UpdateDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
