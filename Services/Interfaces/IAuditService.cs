namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Writes rows to the <c>AuditLogs</c> table. The table has existed since the schema was
    /// created but was never populated; this service records who did what and when for key
    /// actions (sale completion, refund, etc.).
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Records a single audit entry. Best-effort: a logging failure must never break the
        /// action being audited, so implementations swallow and log their own errors.
        /// </summary>
        /// <param name="userId">The acting user's <c>Users.UserID</c>.</param>
        /// <param name="action">Short description of what happened, e.g. "Sale Completed".</param>
        /// <param name="tableName">The affected table, e.g. "Sales".</param>
        /// <param name="recordId">The affected row's primary key, when applicable.</param>
        /// <param name="newValue">Optional human-readable detail about the change.</param>
        Task LogAsync(int userId, string action, string? tableName = null, int? recordId = null, string? newValue = null);
    }
}
