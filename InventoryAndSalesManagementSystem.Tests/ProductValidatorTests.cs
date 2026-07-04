using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Pins the Phase 7 product-editor required-field rules. The editor's Add and Edit paths both
    /// call <see cref="ProductValidator.Validate"/> before saving, so these tests lock in exactly
    /// which inputs are rejected (and in what order) and which are allowed through.
    /// </summary>
    public class ProductValidatorTests
    {
        // A complete, valid baseline: name, real category, positive selling price, non-negative cost.
        private static string? ValidateBaseline() =>
            ProductValidator.Validate("Paracetamol 500mg", categoryId: 3, sellingPrice: 5m, costPrice: 3m);

        [Fact]
        public void Validate_CompleteInput_ReturnsNull()
        {
            Assert.Null(ValidateBaseline());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_MissingName_IsRejected(string? name)
        {
            var error = ProductValidator.Validate(name, categoryId: 3, sellingPrice: 5m, costPrice: 3m);
            Assert.Equal("Product name is required.", error);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_NoCategorySelected_IsRejected(int? categoryId)
        {
            // The editor's category placeholder carries CategoryID 0, so "nothing chosen" must fail.
            var error = ProductValidator.Validate("Paracetamol", categoryId, sellingPrice: 5m, costPrice: 3m);
            Assert.Equal("Please select a category.", error);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Validate_SellingPriceNotPositive_IsRejected(int sellingPrice)
        {
            var error = ProductValidator.Validate("Paracetamol", categoryId: 3, sellingPrice: sellingPrice, costPrice: 3m);
            Assert.Equal("Selling price must be greater than zero.", error);
        }

        [Fact]
        public void Validate_NegativeCost_IsRejected()
        {
            var error = ProductValidator.Validate("Paracetamol", categoryId: 3, sellingPrice: 5m, costPrice: -1m);
            Assert.Equal("Cost price cannot be negative.", error);
        }

        [Fact]
        public void Validate_SellingBelowCost_IsAllowed()
        {
            // A loss-making price is a business decision, not an invalid one; the margin readout
            // turns red but the save is permitted.
            Assert.Null(ProductValidator.Validate("Clearance item", categoryId: 3, sellingPrice: 2m, costPrice: 5m));
        }

        [Fact]
        public void Validate_MaxStockBelowReorder_IsRejected()
        {
            var error = ProductValidator.Validate(
                "Paracetamol", categoryId: 3, sellingPrice: 5m, costPrice: 3m,
                reorderLevel: 50, maxStockLevel: 20);
            Assert.Equal("Maximum stock level cannot be less than the reorder level.", error);
        }

        [Fact]
        public void Validate_MaxStockZeroOrNull_MeansNoCeiling()
        {
            // Max level is optional; 0/null must not trip the reorder-vs-max rule.
            Assert.Null(ProductValidator.Validate(
                "Paracetamol", categoryId: 3, sellingPrice: 5m, costPrice: 3m,
                reorderLevel: 50, maxStockLevel: null));
            Assert.Null(ProductValidator.Validate(
                "Paracetamol", categoryId: 3, sellingPrice: 5m, costPrice: 3m,
                reorderLevel: 50, maxStockLevel: 0));
        }

        [Fact]
        public void Validate_NameCheckedBeforeCategory()
        {
            // Order matters: with several fields invalid, the first message the user sees is the
            // name one, so the editor's inline banner is deterministic.
            var error = ProductValidator.Validate(null, categoryId: 0, sellingPrice: 0m, costPrice: -1m);
            Assert.Equal("Product name is required.", error);
        }
    }
}
