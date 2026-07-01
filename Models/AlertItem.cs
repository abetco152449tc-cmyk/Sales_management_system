namespace InventoryAndSalesManagementSystem.Models
{
    public class AlertItem
    {
        public string Type { get; set; } = string.Empty; // "CRITICAL", "WARNING", "INFO"
        public string Message { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}