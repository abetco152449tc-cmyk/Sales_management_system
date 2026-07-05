using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Phase 9 (Task 3): pins the fiddly bits of the Sales report — the inclusive end-of-day date
    /// window and the count/revenue totals. Pure, so DB- and UI-independent.
    /// </summary>
    public class SalesReportCalculatorTests
    {
        [Fact]
        public void DateWindow_EndIsExclusiveDayAfterTo_SoTheWholeToDayIsIncluded()
        {
            var (start, end) = SalesReportCalculator.DateWindow(
                new DateTime(2026, 7, 1, 9, 30, 0),   // time-of-day is ignored
                new DateTime(2026, 7, 4, 18, 45, 0));

            Assert.Equal(new DateTime(2026, 7, 1), start);
            Assert.Equal(new DateTime(2026, 7, 5), end); // day AFTER the To date
        }

        [Fact]
        public void DateWindow_SingleDay_CoversThatWholeDay()
        {
            var day = new DateTime(2026, 7, 4);
            var (start, end) = SalesReportCalculator.DateWindow(day, day);

            Assert.Equal(new DateTime(2026, 7, 4), start);
            Assert.Equal(new DateTime(2026, 7, 5), end);

            // A sale at 23:59:59 on the To day falls inside [start, end).
            var lateSale = new DateTime(2026, 7, 4, 23, 59, 59);
            Assert.True(lateSale >= start && lateSale < end);
        }

        [Fact]
        public void DateWindow_SwapsReversedInputs()
        {
            var (start, end) = SalesReportCalculator.DateWindow(
                new DateTime(2026, 7, 10), new DateTime(2026, 7, 1));

            Assert.Equal(new DateTime(2026, 7, 1), start);
            Assert.Equal(new DateTime(2026, 7, 11), end);
        }

        [Fact]
        public void Summarize_CountsAndSumsTotals()
        {
            var sales = new List<SaleSummary>
            {
                new() { TotalAmount = 100.50m },
                new() { TotalAmount = 49.50m },
                new() { TotalAmount = 200m },
            };

            var (count, revenue) = SalesReportCalculator.Summarize(sales);

            Assert.Equal(3, count);
            Assert.Equal(350.00m, revenue);
        }

        [Fact]
        public void Summarize_EmptyOrNull_IsZero()
        {
            Assert.Equal((0, 0m), SalesReportCalculator.Summarize(new List<SaleSummary>()));
            Assert.Equal((0, 0m), SalesReportCalculator.Summarize(null));
        }
    }
}
