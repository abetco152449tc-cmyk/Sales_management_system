using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Pins the Phase 6b suspended-sales read bug. <c>GetSuspendedTransactionsAsync</c> used a single
    /// flat <c>LEFT JOIN SaleItems</c> and mapped every joined row to its own <see cref="Transaction"/>,
    /// so one held sale with seven lines surfaced as seven "0 items" rows with a blank cashier — which
    /// is exactly what QA saw (several identical "₵154.10" entries). The fix reads headers once and
    /// attaches items with <see cref="SuspendedSaleMapper"/>; these tests lock in that grouping. The
    /// mapper is pure, so the tests are DB-independent.
    /// </summary>
    public class SuspendedSaleMapperTests
    {
        [Fact]
        public void SevenItemRows_ForOneSale_ProduceOneSaleWithSevenItems()
        {
            // Mirrors the real data: one suspended sale (SaleID 144) with seven line items.
            var transactions = new List<Transaction>
            {
                new() { TransactionID = 144, TransactionNumber = "SUSP-20260703-003645" }
            };
            var itemRows = Enumerable.Range(1, 7)
                .Select(i => new SuspendedSaleItemRow { SaleID = 144, ProductID = i, Quantity = 1, UnitPrice = i })
                .ToList();

            SuspendedSaleMapper.AttachItems(transactions, itemRows);

            Assert.Single(transactions);
            Assert.Equal(7, transactions[0].Items.Count);
        }

        [Fact]
        public void Items_AreGroupedOntoTheirOwnSale()
        {
            var transactions = new List<Transaction>
            {
                new() { TransactionID = 10 },
                new() { TransactionID = 20 }
            };
            var itemRows = new List<SuspendedSaleItemRow>
            {
                new() { SaleID = 10, ProductID = 1, Quantity = 2, UnitPrice = 5m },
                new() { SaleID = 10, ProductID = 2, Quantity = 1, UnitPrice = 3m },
                new() { SaleID = 20, ProductID = 3, Quantity = 4, UnitPrice = 2m }
            };

            SuspendedSaleMapper.AttachItems(transactions, itemRows);

            Assert.Equal(2, transactions[0].Items.Count);
            Assert.Single(transactions[1].Items);
            Assert.Equal(3, transactions[1].Items[0].ProductID);
            // Subtotal is a derived property (UnitPrice * Quantity) so it survives the round-trip.
            Assert.Equal(10m, transactions[0].Items[0].Subtotal);
        }

        [Fact]
        public void SaleWithNoItems_GetsEmptyList_NotNull()
        {
            var transactions = new List<Transaction> { new() { TransactionID = 99 } };

            SuspendedSaleMapper.AttachItems(transactions, new List<SuspendedSaleItemRow>());

            Assert.NotNull(transactions[0].Items);
            Assert.Empty(transactions[0].Items);
        }
    }
}
