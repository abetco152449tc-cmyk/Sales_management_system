using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Phase 9 (Task 1): pins the pure required-field rules for the Expenses editor. Mirrors the
    /// ProductValidator tests — DB- and UI-independent.
    /// </summary>
    public class ExpenseValidatorTests
    {
        [Fact]
        public void Validate_ReturnsNull_ForValidInput()
        {
            Assert.Null(ExpenseValidator.Validate(3, "October shop rent", 1500m));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_RequiresACategory(int? categoryId)
        {
            var error = ExpenseValidator.Validate(categoryId, "Some expense", 50m);
            Assert.Equal("Please select an expense category.", error);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_RequiresADescription(string? description)
        {
            var error = ExpenseValidator.Validate(2, description, 50m);
            Assert.Equal("Description is required.", error);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-0.01)]
        [InlineData(-100)]
        public void Validate_RequiresPositiveAmount(decimal amount)
        {
            var error = ExpenseValidator.Validate(2, "Valid description", amount);
            Assert.Equal("Amount must be greater than zero.", error);
        }

        [Fact]
        public void Validate_ChecksCategoryBeforeDescriptionBeforeAmount()
        {
            // Category is checked first: with everything wrong, the category message wins.
            Assert.Equal("Please select an expense category.",
                ExpenseValidator.Validate(null, "", 0m));
        }
    }
}
