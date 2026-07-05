using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Pure helpers for the Sales report (Phase 9): turning a pair of picked dates into an inclusive
    /// query window, and summarising a set of sales. Kept UI- and DB-free so the fiddly bits — the
    /// inclusive end-of-day boundary and the running totals — can be unit-tested directly.
    /// </summary>
    public static class SalesReportCalculator
    {
        /// <summary>
        /// Converts a From/To pair of picked dates into a half-open <c>[start, end)</c> window
        /// suitable for a SQL <c>SaleDate &gt;= start AND SaleDate &lt; end</c> filter. The end is the
        /// day *after* the To date so the whole of the To day (up to 23:59:59.999) is included — the
        /// classic off-by-one on date-range reports. Times on the inputs are ignored, and the pair is
        /// normalised so a From later than To is swapped rather than yielding an empty window.
        /// </summary>
        public static (DateTime StartInclusive, DateTime EndExclusive) DateWindow(DateTime fromDate, DateTime toDate)
        {
            var start = fromDate.Date;
            var end = toDate.Date;
            if (end < start)
                (start, end) = (end, start);
            return (start, end.AddDays(1));
        }

        /// <summary>
        /// Totals a set of sales: the number of sales and the sum of their amounts. Null-safe.
        /// </summary>
        public static (int Count, decimal TotalRevenue) Summarize(IEnumerable<SaleSummary>? sales)
        {
            if (sales == null) return (0, 0m);

            int count = 0;
            decimal revenue = 0m;
            foreach (var s in sales)
            {
                count++;
                revenue += s.TotalAmount;
            }
            return (count, revenue);
        }
    }
}
