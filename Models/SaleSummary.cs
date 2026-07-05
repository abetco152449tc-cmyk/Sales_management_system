namespace InventoryAndSalesManagementSystem.Models
{
    /// <summary>
    /// One header row in the Sales report / completed-sale history list (Phase 9). Deliberately
    /// lightweight — just what the list shows. The full line-item detail for a selected row is
    /// loaded on demand via <c>IPOSService.GetSaleByIdAsync</c>, which returns a full
    /// <see cref="Transaction"/>.
    /// </summary>
    public class SaleSummary
    {
        public int SaleID { get; set; }
        public string TransactionCode { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
