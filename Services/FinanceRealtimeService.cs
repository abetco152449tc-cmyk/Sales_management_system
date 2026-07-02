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

                _cachedKpiData = new KpiData
                {
                    TodaysSales = salesData?.TotalSales ?? 0,
                    SalesTrend = "↗ +15% vs Yesterday", // TODO: Calculate actual trend
                    NetProfit = profitData?.NetProfit ?? 0,
                    ProfitTrend = "↗ +8.2% vs Last Month",
                    TransactionsToday = KpiMapping.ToTransactionCount((object?)salesData?.TransactionCount),
                    TransactionsSubtitle = "2 pending completion",
                    BestSellerProduct = bestSeller?.ProductName ?? "No sales today",
                    BestSellerSubtitle = bestSeller != null ? $"{bestSeller.TotalSold} units sold today" : "",
                    ActiveUsers = $"{activeUsers} / 10",
                    ActiveUsersSubtitle = "Currently logged in",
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

                // Sample alerts (replace with real queries)
                alerts.Add(new AlertItem
                {
                    Type = "WARNING",
                    Message = "Backup not performed in 48 hours",
                    Time = "1 hour ago",
                    Timestamp = DateTime.Now.AddHours(-1)
                });

                alerts.Add(new AlertItem
                {
                    Type = "INFO",
                    Message = "ETL job completed successfully (1,245 records)",
                    Time = "15 min ago",
                    Timestamp = DateTime.Now.AddMinutes(-15)
                });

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

                var activities = await connection.QueryAsync<dynamic>(@"
                    SELECT TOP 5 
                        Action,
                        Timestamp
                    FROM AuditLogs
                    ORDER BY Timestamp DESC");

                var result = new List<ActivityItem>();

                foreach (var activity in activities)
                {
                    var timeAgo = GetTimeAgo(activity.Timestamp);
                    result.Add(new ActivityItem
                    {
                        Activity = activity.Action,
                        Time = timeAgo,
                        Timestamp = activity.Timestamp
                    });
                }

                // Add sample activities if database is empty
                if (!result.Any())
                {
                    result.AddRange(new[]
                    {
                        new ActivityItem { Activity = "System started", Time = "2 hours ago", Timestamp = DateTime.Now.AddHours(-2) },
                        new ActivityItem { Activity = "Database backup completed", Time = "4 hours ago", Timestamp = DateTime.Now.AddHours(-4) }
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load recent activity; returning an empty list.");
                return new List<ActivityItem>();
            }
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