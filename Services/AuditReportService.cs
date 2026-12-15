using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    public class AuditReportService : IAuditReportService
    {
        private readonly string _connectionString;

        public AuditReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<List<StockMovement>> GetStockMovementsAsync(DateTime startInclusive, DateTime endExclusive, string? movementType = null, string? search = null)
        {
            using var connection = new SqlConnection(_connectionString);
            const string query = @"
                SELECT m.MovementID, m.MovementDate, m.ProductID, p.ProductName, m.MovementType, m.Quantity,
                       ISNULL(m.BalanceAfter, 0) AS BalanceAfter, ISNULL(m.Reason, '') AS Reason,
                       ISNULL(m.Reference, '') AS Reference, m.UserID, ISNULL(u.FullName, '') AS UserName
                FROM StockMovements m
                INNER JOIN Products p ON p.ProductID = m.ProductID
                LEFT JOIN Users u ON u.UserID = m.UserID
                WHERE m.MovementDate >= @Start AND m.MovementDate < @End
                  AND (@Type IS NULL OR m.MovementType = @Type)
                  AND (@Search IS NULL OR p.ProductName LIKE '%' + @Search + '%' OR m.Reference LIKE '%' + @Search + '%')
                ORDER BY m.MovementDate DESC, m.MovementID DESC";
            var rows = await connection.QueryAsync<StockMovement>(query, new
            {
                Start = startInclusive,
                End = endExclusive,
                Type = string.IsNullOrWhiteSpace(movementType) ? null : movementType,
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim()
            });
            return rows.ToList();
        }

        public async Task<List<AuditLogEntry>> GetAuditLogsAsync(DateTime startInclusive, DateTime endExclusive, string? search = null)
        {
            using var connection = new SqlConnection(_connectionString);
            const string query = @"
                SELECT a.AuditID, a.Timestamp, ISNULL(u.FullName, '') AS UserName, a.Action,
                       ISNULL(a.TableName, '') AS TableName, a.RecordID, ISNULL(a.NewValue, '') AS Details
                FROM AuditLogs a
                LEFT JOIN Users u ON u.UserID = a.UserID
                WHERE a.Timestamp >= @Start AND a.Timestamp < @End
                  AND (@Search IS NULL OR a.Action LIKE '%' + @Search + '%' OR a.NewValue LIKE '%' + @Search + '%' OR u.FullName LIKE '%' + @Search + '%')
                ORDER BY a.Timestamp DESC, a.AuditID DESC";
            var rows = await connection.QueryAsync<AuditLogEntry>(query, new
            {
                Start = startInclusive,
                End = endExclusive,
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim()
            });
            return rows.ToList();
        }
    }
}
