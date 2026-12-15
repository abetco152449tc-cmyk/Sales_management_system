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

        // Senior Citizen / PWD discount. DiscountType is "" (none), "Senior Citizen" or "PWD".
        // A statutory discount is only valid with the customer's ID number, recorded here.
        public string DiscountType { get; set; } = string.Empty;
        public string DiscountIdNumber { get; set; } = string.Empty;
        public string DiscountHolderName { get; set; } = string.Empty;

        // Refunds only: why the item came back and who approved it.
        public string RefundReason { get; set; } = string.Empty;
        public int? ApprovedByUserID { get; set; }
        public string ApprovedByName { get; set; } = string.Empty;
        public int? OriginalSaleID { get; set; }
    }
}
