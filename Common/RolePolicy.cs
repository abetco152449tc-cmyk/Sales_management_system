using System;
using System.Linq;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Central, pure role checks. The system has four roles: Administrator, Manager,
    /// Inventory Analyst and Cashier. Only an Administrator can create users / assign roles.
    /// Anything unknown or empty is treated as having no privileges.
    /// </summary>
    public static class RolePolicy
    {
        public const string AdministratorRole = "Administrator";
        public const string ManagerRole = "Manager";
        public const string InventoryAnalystRole = "Inventory Analyst";
        public const string CashierRole = "Cashier";

        /// <summary>Every assignable role, in display order.</summary>
        public static readonly string[] AllRoles =
            { AdministratorRole, ManagerRole, InventoryAnalystRole, CashierRole };

        private static bool Is(string? role, string expected) =>
            string.Equals(role?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

        public static bool IsAdministrator(string? role) => Is(role, AdministratorRole);
        public static bool IsManager(string? role) => Is(role, ManagerRole);
        public static bool IsInventoryAnalyst(string? role) => Is(role, InventoryAnalystRole);
        public static bool IsCashier(string? role) => Is(role, CashierRole);

        public static bool IsValidRole(string? role) => AllRoles.Any(r => Is(role, r));

        /// <summary>Returns the canonical spelling of a role, or empty if it isn't a known role.</summary>
        public static string Normalize(string? role) =>
            AllRoles.FirstOrDefault(r => Is(role, r)) ?? string.Empty;

        /// <summary>Administrator or Manager — the roles that may approve sensitive actions.</summary>
        public static bool IsApprover(string? role) => IsAdministrator(role) || IsManager(role);

        // ----- Module access -------------------------------------------------------------

        /// <summary>Only an Administrator can add users, change roles, or reset passwords.</summary>
        public static bool CanManageUsers(string? role) => IsAdministrator(role);

        public static bool CanAccessSettings(string? role) => IsAdministrator(role);

        public static bool CanUsePos(string? role) =>
            IsAdministrator(role) || IsManager(role) || IsCashier(role);

        public static bool CanAccessInventory(string? role) =>
            IsAdministrator(role) || IsManager(role) || IsInventoryAnalyst(role);

        public static bool CanAccessReports(string? role) =>
            IsAdministrator(role) || IsManager(role) || IsInventoryAnalyst(role);

        public static bool CanAccessExpenses(string? role) => IsApprover(role);

        public static bool CanViewAuditReport(string? role) =>
            IsAdministrator(role) || IsManager(role) || IsInventoryAnalyst(role);

        /// <summary>Dashboard (financial KPIs) is for Administrator and Manager.</summary>
        public static bool CanAccessDashboard(string? role) => IsApprover(role);

        // ----- Sensitive actions ---------------------------------------------------------

        public static bool CanCreateProduct(string? role) =>
            IsAdministrator(role) || IsManager(role) || IsInventoryAnalyst(role);

        public static bool CanDeleteSuspendedSale(string? role) => IsApprover(role);

        /// <summary>
        /// Every refund needs Manager (or Administrator) approval. A Manager/Administrator who is
        /// themselves issuing the refund counts as the approver; anyone else must have one
        /// authorise it with their credentials.
        /// </summary>
        public static bool CanIssueRefundWithoutAuthorization(string? role) => IsApprover(role);

        /// <summary>Stock adjustments / stock-in are inventory work.</summary>
        public static bool CanAdjustStock(string? role) => CanAccessInventory(role);
    }
}
