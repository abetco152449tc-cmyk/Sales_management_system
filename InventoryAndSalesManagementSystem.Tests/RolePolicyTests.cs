using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Phase 8 (RBAC): pins the light role gating for the risky POS actions. Only the
    /// "Administrator" role is privileged; a cashier (or an empty/unknown role) must not be able
    /// to create products, delete a suspended sale, or issue a refund without an admin authorising
    /// it. <see cref="RolePolicy"/> is pure, so these tests are DB- and UI-independent.
    /// </summary>
    public class RolePolicyTests
    {
        [Theory]
        [InlineData("Administrator")]
        [InlineData("administrator")]   // case-insensitive
        [InlineData("  Administrator ")] // whitespace-tolerant
        public void IsAdministrator_TrueForAdminRole(string role)
        {
            Assert.True(RolePolicy.IsAdministrator(role));
        }

        [Theory]
        [InlineData("Cashier")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Manager")]
        [InlineData(null)]
        public void IsAdministrator_FalseForEverythingElse(string? role)
        {
            Assert.False(RolePolicy.IsAdministrator(role));
        }

        [Fact]
        public void Administrator_CanDoAllGatedActions()
        {
            Assert.True(RolePolicy.CanCreateProduct("Administrator"));
            Assert.True(RolePolicy.CanDeleteSuspendedSale("Administrator"));
            Assert.True(RolePolicy.CanIssueRefundWithoutAuthorization("Administrator"));
        }

        [Fact]
        public void Cashier_CannotDoAnyGatedAction()
        {
            Assert.False(RolePolicy.CanCreateProduct("Cashier"));
            Assert.False(RolePolicy.CanDeleteSuspendedSale("Cashier"));
            Assert.False(RolePolicy.CanIssueRefundWithoutAuthorization("Cashier"));
        }

        [Fact]
        public void UnknownOrEmptyRole_IsTreatedAsUnprivileged()
        {
            Assert.False(RolePolicy.CanCreateProduct(null));
            Assert.False(RolePolicy.CanDeleteSuspendedSale(""));
            Assert.False(RolePolicy.CanIssueRefundWithoutAuthorization("guest"));
        }
    }
}
