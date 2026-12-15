namespace InventoryAndSalesManagementSystem.Models
{
    /// <summary>One row of the stock history: every change to a product's stock level.</summary>
    public class StockMovement
    {
        public long MovementID { get; set; }
        public DateTime MovementDate { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        // Stock In, Sale, Refund Restock, Damaged, Expired, Adjustment
        public string MovementType { get; set; } = string.Empty;
        /// <summary>Signed: positive adds stock, negative removes it.</summary>
        public int Quantity { get; set; }
        public int BalanceAfter { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public int? UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class AuditLogEntry
    {
        public long AuditID { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public int? RecordID { get; set; }
        public string Details { get; set; } = string.Empty;
    }

    public class TopProductRow
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal SalesAmount { get; set; }
    }
}
