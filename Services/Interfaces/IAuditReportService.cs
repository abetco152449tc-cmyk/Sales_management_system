using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>Read-only queries behind the Audit Report (stock history + system activity).</summary>
    public interface IAuditReportService
    {
        /// <param name="movementType">Null/empty = all types.</param>
        Task<List<StockMovement>> GetStockMovementsAsync(DateTime startInclusive, DateTime endExclusive, string? movementType = null, string? search = null);
        Task<List<AuditLogEntry>> GetAuditLogsAsync(DateTime startInclusive, DateTime endExclusive, string? search = null);
    }
}
