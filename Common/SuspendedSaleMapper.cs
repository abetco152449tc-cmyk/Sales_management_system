using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// A flat (SaleID, item) row as returned by the suspended-sales item query. One row per line item.
    /// </summary>
    public sealed class SuspendedSaleItemRow
    {
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// Groups flat line-item rows onto their parent suspended transactions.
    ///
    /// The Phase 6b bug: <c>GetSuspendedTransactionsAsync</c> read suspended sales with a single flat
    /// <c>LEFT JOIN SaleItems</c> and mapped each joined row straight to a <see cref="Transaction"/>.
    /// A held sale with seven lines therefore surfaced as seven separate "0 items" rows (Items was
    /// never populated), which looked like duplicate sales in the list. This mapper restores the
    /// one-transaction-per-sale invariant with its items attached, and is kept pure/DB-independent so
    /// the grouping can be unit tested directly.
    /// </summary>
    public static class SuspendedSaleMapper
    {
        public static void AttachItems(
            IReadOnlyList<Transaction> transactions,
            IEnumerable<SuspendedSaleItemRow> itemRows)
        {
            var itemsBySale = itemRows
                .GroupBy(r => r.SaleID)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => new CartItem
                    {
                        ProductID = r.ProductID,
                        ProductName = r.ProductName,
                        UnitPrice = r.UnitPrice,
                        Quantity = r.Quantity
                    }).ToList());

            foreach (var transaction in transactions)
            {
                transaction.Items = itemsBySale.TryGetValue(transaction.TransactionID, out var items)
                    ? items
                    : new List<CartItem>();
            }
        }
    }
}
