namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Helpers for mapping raw dashboard KPI query results onto <c>KpiData</c>.
    /// </summary>
    public static class KpiMapping
    {
        /// <summary>
        /// Converts the raw "transactions today" scalar from <c>vw_TodaysSales</c> into an int.
        ///
        /// The view counts rows with <c>COUNT_BIG(*)</c>, which is SQL <c>bigint</c> and is
        /// materialised by Dapper as a C# <see cref="long"/>. Assigning that long straight into
        /// <c>KpiData.TransactionsToday</c> (an <see cref="int"/>) through Dapper's <c>dynamic</c>
        /// row threw a RuntimeBinderException ("Cannot implicitly convert long to int") that was
        /// silently swallowed, zeroing every card on the dashboard. Converting defensively lets any
        /// numeric SQL type (bigint / int / decimal) — or a NULL / absent value — map cleanly.
        /// </summary>
        public static int ToTransactionCount(object? raw) =>
            raw is null or DBNull ? 0 : Convert.ToInt32(raw);
    }
}
