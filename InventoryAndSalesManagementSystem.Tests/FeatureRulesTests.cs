using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Tests
{
    public class StatutoryDiscountTests
    {
        [Theory]
        [InlineData("Senior Citizen", 100, 20)]
        [InlineData("PWD", 250.55, 50.11)]
        [InlineData("None", 100, 0)]
        [InlineData("", 100, 0)]
        [InlineData(null, 100, 0)]
        public void Compute_AppliesTwentyPercentOnlyForSeniorAndPwd(string? type, double subtotal, double expected)
            => Assert.Equal((decimal)expected, StatutoryDiscount.Compute(type, (decimal)subtotal));

        [Theory]
        [InlineData("Senior Citizen", "")]
        [InlineData("PWD", "  ")]
        [InlineData("PWD", "12")]
        public void ValidateIdNumber_RequiredForStatutoryDiscount(string type, string id)
            => Assert.NotNull(StatutoryDiscount.ValidateIdNumber(type, id));

        [Fact]
        public void ValidateIdNumber_NotRequiredWithoutDiscount()
            => Assert.Null(StatutoryDiscount.ValidateIdNumber("None", ""));

        [Fact]
        public void ValidateIdNumber_AcceptsRealLookingId()
            => Assert.Null(StatutoryDiscount.ValidateIdNumber("PWD", "PWD-2024-00123"));
    }

    public class RolePolicyFourRoleTests
    {
        [Theory]
        [InlineData("Administrator", true)]
        [InlineData("Manager", false)]
        [InlineData("Inventory Analyst", false)]
        [InlineData("Cashier", false)]
        [InlineData(null, false)]
        public void OnlyAdministratorCanManageUsers(string? role, bool expected)
            => Assert.Equal(expected, RolePolicy.CanManageUsers(role));

        [Theory]
        [InlineData("Administrator", true)]
        [InlineData("Manager", true)]
        [InlineData("Inventory Analyst", false)]
        [InlineData("Cashier", false)]
        public void OnlyManagersAndAdminsApproveRefunds(string role, bool expected)
            => Assert.Equal(expected, RolePolicy.IsApprover(role));

        [Fact]
        public void ModuleAccess_MatchesRoles()
        {
            Assert.True(RolePolicy.CanUsePos("Cashier"));
            Assert.False(RolePolicy.CanAccessInventory("Cashier"));
            Assert.True(RolePolicy.CanAccessInventory("Inventory Analyst"));
            Assert.False(RolePolicy.CanUsePos("Inventory Analyst"));
            Assert.True(RolePolicy.CanViewAuditReport("Inventory Analyst"));
            Assert.False(RolePolicy.CanViewAuditReport("Cashier"));
            Assert.False(RolePolicy.CanAccessSettings("Manager"));
        }

        [Fact]
        public void AllRoles_AreTheFourExpected()
            => Assert.Equal(new[] { "Administrator", "Manager", "Inventory Analyst", "Cashier" }, RolePolicy.AllRoles);

        [Fact]
        public void Normalize_FixesCaseAndRejectsUnknown()
        {
            Assert.Equal("Inventory Analyst", RolePolicy.Normalize(" inventory analyst "));
            Assert.Equal(string.Empty, RolePolicy.Normalize("Owner"));
        }
    }

    public class ReportPeriodTests
    {
        private static readonly DateTime Today = new(2026, 3, 15);

        [Fact]
        public void ThisMonth_IsFirstToLastDay()
            => Assert.Equal((new DateTime(2026, 3, 1), new DateTime(2026, 3, 31)),
                ReportPeriod.Resolve(ReportPeriod.ThisMonth, Today, Today, Today, Today));

        [Fact]
        public void LastMonth_HandlesYearBoundary()
            => Assert.Equal((new DateTime(2025, 12, 1), new DateTime(2025, 12, 31)),
                ReportPeriod.Resolve(ReportPeriod.LastMonth, new DateTime(2026, 1, 10), Today, Today, Today));

        [Fact]
        public void SpecificMonth_UsesPickedMonth_IncludingLeapFebruary()
            => Assert.Equal((new DateTime(2028, 2, 1), new DateTime(2028, 2, 29)),
                ReportPeriod.Resolve(ReportPeriod.SpecificMonth, Today, new DateTime(2028, 2, 14), Today, Today));

        [Fact]
        public void Last7Days_IncludesToday()
            => Assert.Equal((new DateTime(2026, 3, 9), Today), ReportPeriod.Resolve(ReportPeriod.Last7Days, Today, Today, Today, Today));

        [Fact]
        public void Custom_SwapsReversedDates()
            => Assert.Equal((new DateTime(2026, 3, 1), new DateTime(2026, 3, 5)),
                ReportPeriod.Resolve(ReportPeriod.CustomRange, Today, Today, new DateTime(2026, 3, 5), new DateTime(2026, 3, 1)));
    }

    public class ReceiptBuilderTests
    {
        private static Transaction Sale() => new()
        {
            TransactionNumber = "TXN-1", TransactionDate = new DateTime(2026, 3, 15, 10, 30, 0), CashierName = "Ama",
            Subtotal = 100m, DiscountAmount = 20m, TaxAmount = 15m, TotalAmount = 95m, PaymentMethod = "Cash",
            AmountReceived = 100m, ChangeGiven = 5m, Status = "Completed",
            DiscountType = "PWD", DiscountIdNumber = "PWD-12345",
            Items = { new CartItem { ProductName = "Paracetamol 500mg", Quantity = 10, UnitPrice = 10m } }
        };

        [Fact]
        public void Receipt_ShowsDiscountIdAndTotals()
        {
            var text = ReceiptBuilder.BuildText(Sale(), new StoreProfile { StoreName = "Test Pharmacy" });
            Assert.Contains("PWD discount", text);
            Assert.Contains("PWD-12345", text);
            Assert.Contains("TOTAL", text);
            Assert.Contains("Paracetamol 500mg", text);
        }

        [Fact]
        public void Receipt_NoLineExceedsWidth()
        {
            var sale = Sale();
            sale.Items.Add(new CartItem { ProductName = "Artemether/Lumefantrine (Coartem) Very Long Product Name 20/120mg Tablets", Quantity = 3, UnitPrice = 15m });
            foreach (var line in ReceiptBuilder.Build(sale, new StoreProfile { StoreName = "Pharmacy", Address = "A long address line that has to wrap across more than one line of the receipt" }))
                Assert.True(line.Length <= ReceiptBuilder.Width, $"too wide: '{line}'");
        }

        [Fact]
        public void Pair_RightAlignsValue()
        {
            var line = ReceiptBuilder.Pair("Total", "₱5.00");
            Assert.Equal(ReceiptBuilder.Width, line.Length);
            Assert.EndsWith("₱5.00", line);
        }
    }

    public class ProductNameRuleTests
    {
        [Theory]
        [InlineData("test")]
        [InlineData("Product 1")]
        [InlineData("item")]
        [InlineData("asdf")]
        [InlineData("xx")]
        [InlineData("1234")]
        [InlineData("aaaa")]
        [InlineData("Dummy")]
        public void PlaceholderNames_AreRejected(string name)
            => Assert.True(ProductValidator.IsPlaceholderName(name));

        [Theory]
        [InlineData("Paracetamol 500mg")]
        [InlineData("ORS Sachets (Oral Rehydration Salts)")]
        [InlineData("Vitamin C 1000mg")]
        public void RealNames_AreAccepted(string name)
            => Assert.False(ProductValidator.IsPlaceholderName(name));

        [Fact]
        public void Validate_RequiresUnitWhenAsked()
            => Assert.Equal("Please select a unit of measure.",
                ProductValidator.Validate("Paracetamol 500mg", 1, 5m, 3m, unitOfMeasure: "", requireUnit: true));
    }
}
