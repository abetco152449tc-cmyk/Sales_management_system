namespace InventoryAndSalesManagementSystem.Models
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public string TransactionNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public int CashierID { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentReference { get; set; } = string.Empty;
        public decimal AmountReceived { get; set; }
        public decimal ChangeGiven { get; set; }
        public string Status { get; set; } = string.Empty; // Completed, Suspended, Refunded
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public string Notes { get; set; } = string.Empty;
    }
}
