using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using Serilog;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <inheritdoc cref="IAuditService"/>
    public class AuditService : IAuditService
    {
        private readonly string _connectionString;

        public AuditService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task LogAsync(int userId, string action, string? tableName = null, int? recordId = null, string? newValue = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                const string query = @"
                    INSERT INTO AuditLogs (UserID, Action, TableName, RecordID, NewValue)
                    VALUES (@UserID, @Action, @TableName, @RecordID, @NewValue);";

                await connection.ExecuteAsync(query, new
                {
                    UserID = userId,
                    Action = action,
                    TableName = tableName,
                    RecordID = recordId,
                    NewValue = newValue
                });
            }
            catch (Exception ex)
            {
                // Auditing must never break the action it records.
                Log.Error(ex, "Failed to write audit log entry: {Action} on {TableName} #{RecordID} by user {UserID}",
                    action, tableName, recordId, userId);
            }
        }
    }
}
