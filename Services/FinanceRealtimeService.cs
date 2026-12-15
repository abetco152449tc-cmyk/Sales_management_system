using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using Serilog;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    public class FinanceRealtimeService : IFinanceRealtimeService
    {
        private readonly string _connectionString;
        private KpiData? _cachedKpiData;
        private DateTime _lastKpiUpdate = DateTime.MinValue;

        public FinanceRealtimeService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<KpiData> GetKpiDataAsync()
        {
            // Cache for 5 seconds to avoid excessive DB queries
            if (_cachedKpiData != null && (DateTime.Now - _lastKpiUpdate).TotalSeconds < 5)
            {
                return _cachedKpiData;
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);

                // Query indexed views for performance
                var salesData = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
                    SELECT 
                        ISNULL(TotalSales, 0) AS TotalSales,
                        ISNULL(TransactionCount, 0) AS TransactionCount
                    FROM vw_TodaysSales");

                var profitData = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
                    SELECT ISNULL(NetProfit, 0) AS NetProfit 
                    FROM vw_TodaysProfit");

                var bestSeller = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
                    SELECT TOP 1 
                        p.ProductName,
                        SUM(si.Quantity) AS TotalSold
                    FROM SaleItems si
                    INNER JOIN Products p ON si.ProductID = p.ProductID
                    INNER JOIN Sales s ON si.SaleID = s.SaleID
                    WHERE CAST(s.SaleDate AS DATE) = CAST(GETDATE() AS DATE)
                        AND s.Status = 'Completed'
                    GROUP BY p.ProductName
                    ORDER BY SUM(si.Quantity) DESC");

                var activeUsers = await connection.QueryFirstAsync<int>(@"
                    SELECT COUNT(*) FROM Users WHERE IsActive = 1");

                var lowStockCount = await connection.QueryFirstAsync<int>(@"
                    SELECT COUNT(*)
                    FROM Products
                    WHERE CurrentStock <= ReorderLevel
                        AND IsActive = 1");

                // Real figures for the day-over-day trend labels (these replace the former
                // hardcoded "+15% vs Yesterday" / "+8.2% vs Last Month" fakes).
                var refunds = await connection.QueryFirstAsync<(decimal Today, decimal Yesterday)>(@"
                    SELECT
                        ISNULL(SUM(CASE WHEN CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) THEN TotalAmount ELSE 0 END), 0),
                        ISNULL(SUM(CASE WHEN CAST(SaleDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) THEN TotalAmount ELSE 0 END), 0)
                    FROM Sales
                    WHERE Status = 'Refunded'");

                var yesterdaySales = await connection.QueryFirstAsync<decimal>(@"
                    SELECT ISNULL(SUM(TotalAmount), 0)
                    FROM Sales
                    WHERE Status = 'Completed'
                        AND CAST(SaleDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)");

                var yesterdayProfit = await connection.QueryFirstAsync<decimal>(@"
                    SELECT
                        (SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales
                         WHERE Status = 'Completed'
                             AND CAST(SaleDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE))
                      - (SELECT ISNULL(SUM(Amount), 0) FROM Expenses
                         WHERE ExpenseDate = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE))");

                // Real count of held (suspended) sales, replacing the hardcoded "2 pending completion".
                var suspendedCount = await connection.QueryFirstAsync<int>(@"
                    SELECT COUNT(*) FROM Sales WHERE Status = 'Suspended'");

                decimal todaysSales = salesData?.TotalSales ?? 0m;
                decimal todaysProfit = (profitData?.NetProfit ?? 0m) - refunds.Today;
                yesterdayProfit -= refunds.Yesterday;

                _cachedKpiData = new KpiData
                {
                    TodaysSales = todaysSales,
                    SalesTrend = FormatDayTrend(todaysSales, yesterdaySales, "sales"),
                    NetProfit = todaysProfit,
                    // Profit is only a meaningful comparison once the day has sales; before then
                    // it is just the day's expenses, so report that honestly instead of a big swing.
                    ProfitTrend = todaysSales > 0m
                        ? FormatDayTrend(todaysProfit, yesterdayProfit, "profit")
                        : "No profit yet today",
                    TransactionsToday = KpiMapping.ToTransactionCount((object?)salesData?.TransactionCount),
                    TransactionsSubtitle = suspendedCount > 0
                        ? $"{suspendedCount} suspended (held)"
                        : "All transactions completed",
                    BestSellerProduct = bestSeller?.ProductName ?? "No sales today",
                    BestSellerSubtitle = bestSeller != null ? $"{bestSeller.TotalSold} units sold today" : "",
                    ActiveUsers = activeUsers.ToString(),
                    ActiveUsersSubtitle = "Accounts that can sign in",
                    LowStockCount = lowStockCount,
                    LowStockSubtitle = "Require immediate attention",
                    LastUpdate = DateTime.Now
                };

                _lastKpiUpdate = DateTime.Now;
                return _cachedKpiData;
            }
            catch (Exception ex)
            {
                // Keep the dashboard resilient (show zeroed cards) but never swallow the
                // failure silently — a swallowed exception here is exactly what hid the
                // bigint->int KPI bug. Surface it in the log.
                Log.Error(ex, "Failed to load dashboard KPI data; returning zeroed figures.");

                // Return default data on error
                return new KpiData
                {
                    TodaysSales = 0,
                    SalesTrend = "Data unavailable",
                    NetProfit = 0,
                    ProfitTrend = "Data unavailable",
                    LastUpdate = DateTime.Now
                };
            }
        }

        public async Task<List<AlertItem>> GetAlertsAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var alerts = new List<AlertItem>();

                // Critical: Low stock items
                var lowStockItems = await connection.QueryAsync<dynamic>(@"
                    SELECT TOP 5 
                        ProductName, 
                        CurrentStock 
                    FROM Products 
                    WHERE CurrentStock <= ReorderLevel 
                        AND IsActive = 1
                    ORDER BY CurrentStock");

                foreach (var item in lowStockItems)
                {
                    alerts.Add(new AlertItem
                    {
                        Type = "CRITICAL",
                        Message = $"{item.ProductName} critically low ({item.CurrentStock} units remaining)",
                        Time = "Just now",
                        Timestamp = DateTime.Now
                    });
                }

                // Only real, verifiable alerts belong here. The former "backup not
                // performed" and "ETL job completed" entries were hardcoded fakes
                // (backup and ETL are designed but not implemented) and were removed.
                return alerts;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load dashboard alerts; returning an empty list.");
                return new List<AlertItem>();
            }
        }

        public async Task<List<ActivityItem>> GetRecentActivityAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                // Real feed sourced from the AuditLogs the app now writes (sale
                // completions, refunds, etc.), with the acting user's real name.
                // LEFT JOIN so an entry still shows if its user row is missing.
                var activities = await connection.QueryAsync<dynamic>(@"
                    SELECT TOP 15
                        a.Action,
                        u.FullName AS UserName,
                        a.Timestamp
                    FROM AuditLogs a
                    LEFT JOIN Users u ON a.UserID = u.UserID
                    ORDER BY a.Timestamp DESC");

                var result = new List<ActivityItem>();

                foreach (var activity in activities)
                {
                    var timeAgo = GetTimeAgo(activity.Timestamp);
                    string userName = activity.UserName ?? "System";
                    result.Add(new ActivityItem
                    {
                        Activity = $"{activity.Action} by {userName}",
                        Time = timeAgo,
                        Timestamp = activity.Timestamp
                    });
                }

                // No hardcoded fallback: if there is genuinely no activity yet, the
                // feed shows nothing rather than fabricated "System started" entries.
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load recent activity; returning an empty list.");
                return new List<ActivityItem>();
            }
        }

        // Builds an honest day-over-day trend string from real figures. Avoids emitting a
        // misleading percentage when today has no activity yet (a partial day) or when there
        // is no prior-day figure to compare against.
        private static string FormatDayTrend(decimal today, decimal yesterday, string metric)
        {
            if (today == 0m && yesterday == 0m)
                return $"No {metric} yet";
            if (today == 0m)
                return $"No {metric} yet today";
            if (yesterday == 0m)
                return $"↗ New {metric} today";

            decimal pct = (today - yesterday) / Math.Abs(yesterday) * 100m;
            string arrow = pct > 0 ? "↗" : pct < 0 ? "↘" : "▬";
            string sign = pct > 0 ? "+" : string.Empty;
            return $"{arrow} {sign}{pct:0}% vs yesterday";
        }

        private string GetTimeAgo(DateTime timestamp)
        {
            var span = DateTime.Now - timestamp;
            
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
            return $"{(int)span.TotalDays} days ago";
        }
    }
}