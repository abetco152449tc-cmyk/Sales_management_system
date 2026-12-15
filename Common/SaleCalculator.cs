namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Pure sale arithmetic shared by the POS presenter (cart summary + checkout) so the totals
    /// shown on screen are computed the same way as the totals recorded to the database. Kept
    /// side-effect free and DB-independent so it can be unit tested directly.
    /// </summary>
    public static class SaleCalculator
    {
        /// <summary>Tax charged on the gross subtotal (VAT is applied before discount, matching the on-screen summary).</summary>
        public static decimal ComputeTax(decimal subtotal, decimal taxRate) => subtotal * taxRate;

        /// <summary>Amount payable: gross subtotal, less any discount, plus tax.</summary>
        public static decimal ComputeTotal(decimal subtotal, decimal discount, decimal tax)
            => subtotal - discount + tax;

        /// <summary>
        /// Change owed to the customer. Positive when the customer overpays, zero on exact payment,
        /// and negative when the tendered amount does not cover the total (an underpayment).
        /// </summary>
        public static decimal ComputeChange(decimal amountReceived, decimal total)
            => amountReceived - total;

        /// <summary>
        /// What to give back for one line: its share of what the customer actually paid, so tax and
        /// any discount on the original sale are refunded in the same proportion.
        /// </summary>
        public static decimal ComputeRefund(decimal lineSubtotal, decimal saleSubtotal, decimal saleTotal)
            => saleSubtotal <= 0
                ? lineSubtotal
                : System.Math.Round(lineSubtotal * saleTotal / saleSubtotal, 2, System.MidpointRounding.AwayFromZero);
    }
}
