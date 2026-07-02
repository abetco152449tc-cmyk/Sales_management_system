using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Locks in the Phase 5a checkout math. Before this phase the POS presenter hardcoded
    /// <c>AmountReceived = 0</c> and <c>ChangeGiven = 0</c> with a "TODO: Calculate" comment, so
    /// no sale ever recorded real change. <see cref="SaleCalculator"/> now computes change the same
    /// way the on-screen summary and the recorded transaction do, so these tests pin that behaviour.
    /// </summary>
    public class SaleCalculatorTests
    {
        [Fact]
        public void Change_Overpayment_IsPositiveDifference()
        {
            // Customer owes 42.50 and tenders 50 -> 7.50 change.
            Assert.Equal(7.50m, SaleCalculator.ComputeChange(amountReceived: 50m, total: 42.50m));
        }

        [Fact]
        public void Change_ExactPayment_IsZero()
        {
            Assert.Equal(0m, SaleCalculator.ComputeChange(amountReceived: 42.50m, total: 42.50m));
        }

        [Fact]
        public void Change_Underpayment_IsNegative()
        {
            // The presenter blocks a cash sale when change is negative; the sign must be right.
            Assert.Equal(-2.50m, SaleCalculator.ComputeChange(amountReceived: 40m, total: 42.50m));
            Assert.True(SaleCalculator.ComputeChange(40m, 42.50m) < 0);
        }

        [Fact]
        public void Tax_IsFifteenPercentOfSubtotal()
        {
            // 15% VAT on a 100.00 subtotal.
            Assert.Equal(15m, SaleCalculator.ComputeTax(subtotal: 100m, taxRate: 0.15m));
        }

        [Fact]
        public void Total_IsSubtotalLessDiscountPlusTax()
        {
            // subtotal 100, discount 10, tax 15 -> 105.
            var tax = SaleCalculator.ComputeTax(100m, 0.15m);
            Assert.Equal(105m, SaleCalculator.ComputeTotal(subtotal: 100m, discount: 10m, tax: tax));
        }

        [Fact]
        public void Total_Then_Change_ComposeConsistently()
        {
            // End-to-end: what the cart summary shows is what change is computed against.
            var subtotal = 20m;
            var tax = SaleCalculator.ComputeTax(subtotal, 0.15m);   // 3.00
            var total = SaleCalculator.ComputeTotal(subtotal, 0m, tax); // 23.00
            var change = SaleCalculator.ComputeChange(50m, total);      // 27.00

            Assert.Equal(23m, total);
            Assert.Equal(27m, change);
        }
    }
}
