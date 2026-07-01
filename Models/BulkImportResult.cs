namespace InventoryAndSalesManagementSystem.Models
{
    public class BulkImportResult
    {
        public int ImportID { get; set; }
        public DateTime ImportDate { get; set; }
        public string Filename { get; set; } = string.Empty;
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public string ImportedBy { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Completed, Failed, Partial
        public List<string> ErrorMessages { get; set; } = new List<string>();
        public string ImportLog { get; set; } = string.Empty;
    }
}
