namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>Quick date presets used by the Reports and Audit screens. Pure and unit-tested.</summary>
    public static class ReportPeriod
    {
        public const string Today = "Today";
        public const string Last7Days = "Last 7 days";
        public const string ThisMonth = "This month";
        public const string LastMonth = "Last month";
        public const string SpecificMonth = "Specific month";
        public const string CustomRange = "Custom range";

        public static readonly string[] Modes = { Today, Last7Days, ThisMonth, LastMonth, SpecificMonth, CustomRange };

        /// <summary>
        /// Inclusive [From, To] dates for a preset. <paramref name="monthPick"/> is used by
        /// "Specific month"; <paramref name="customFrom"/>/<paramref name="customTo"/> by "Custom range".
        /// </summary>
        public static (DateTime From, DateTime To) Resolve(string mode, DateTime today, DateTime monthPick, DateTime customFrom, DateTime customTo)
        {
            today = today.Date;
            switch (mode)
            {
                case Today: return (today, today);
                case Last7Days: return (today.AddDays(-6), today);
                case ThisMonth: return MonthRange(today);
                case LastMonth: return MonthRange(today.AddMonths(-1));
                case SpecificMonth: return MonthRange(monthPick);
                default:
                    var a = customFrom.Date; var b = customTo.Date;
                    return a <= b ? (a, b) : (b, a);
            }
        }

        private static (DateTime, DateTime) MonthRange(DateTime anyDayInMonth)
        {
            var first = new DateTime(anyDayInMonth.Year, anyDayInMonth.Month, 1);
            return (first, first.AddMonths(1).AddDays(-1));
        }

        public static string Describe(DateTime from, DateTime to) =>
            from.Date == to.Date ? from.ToString("MMM d, yyyy") : $"{from:MMM d, yyyy} – {to:MMM d, yyyy}";
    }
}
