namespace InventoryAndSalesManagementSystem.Models
{
    /// <summary>
    /// The editable store profile shown on the Settings screen (Phase 9). Persisted as key/value
    /// rows in the <c>AppSettings</c> table via <c>ISettingsService</c> — genuinely stored and
    /// editable, not a hardcoded string. (The old hardcoded "Asante Pharmacy" dashboard header was
    /// removed as a fake in Phase 5b; this is its honest, stored replacement.)
    /// </summary>
    public class StoreProfile
    {
        public string StoreName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
