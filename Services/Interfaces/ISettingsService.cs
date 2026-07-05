using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Reads and writes the editable store profile (Phase 9). Backed by a small key/value
    /// <c>AppSettings</c> table so the values are genuinely persisted and editable, not hardcoded.
    /// </summary>
    public interface ISettingsService
    {
        Task<StoreProfile> GetStoreProfileAsync();
        Task SaveStoreProfileAsync(StoreProfile profile);
    }
}
