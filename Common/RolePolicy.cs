using System;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Central, lightweight role checks for the handful of POS actions that carry real business
    /// risk when a cashier performs them unsupervised. This is deliberately NOT an authorization
    /// framework — just a few pure predicates so the same rule is applied (and unit-tested)
    /// consistently across the forms. "Administrator" is the only privileged role; anything else
    /// (e.g. "Cashier", empty, unknown) is treated as unprivileged.
    /// </summary>
    public static class RolePolicy
    {
        public const string AdministratorRole = "Administrator";

        /// <summary>True only for the administrator role (case-/whitespace-insensitive).</summary>
        public static bool IsAdministrator(string? role) =>
            string.Equals(role?.Trim(), AdministratorRole, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Creating inventory (the POS "Quick Add" product dialog) is a management task, not a
        /// till task, so it is restricted to administrators.
        /// </summary>
        public static bool CanCreateProduct(string? role) => IsAdministrator(role);

        /// <summary>
        /// Permanently deleting a suspended sale discards a record irreversibly, so it is
        /// restricted to administrators. Cashiers can still suspend and resume their own sales.
        /// </summary>
        public static bool CanDeleteSuspendedSale(string? role) => IsAdministrator(role);

        /// <summary>
        /// A refund immediately returns money and adds stock back. An administrator may issue one
        /// directly; a cashier must have an administrator authorise it first.
        /// </summary>
        public static bool CanIssueRefundWithoutAuthorization(string? role) => IsAdministrator(role);
    }
}
