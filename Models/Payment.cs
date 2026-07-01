namespace InventoryAndSalesManagementSystem.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int TransactionID { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Cash, MobileMoney, Card
        public string PaymentReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = string.Empty; // Completed, Pending, Failed
        public string Provider { get; set; } = string.Empty; // MTN, Vodafone, AirtelTigo, etc.
        public string LastFourDigits { get; set; } = string.Empty;
    }
}
