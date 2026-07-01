namespace InventoryAndSalesManagementSystem.Models
{
    public class BulkDeleteRequest
    {
        public List<int> ProductIDs { get; set; } = new List<int>();
        public string DeleteReason { get; set; } = string.Empty;
        public string DeletedBy { get; set; } = string.Empty;
        public DateTime DeleteDate { get; set; }
        public bool IsSoftDelete { get; set; } = true;
    }
}
