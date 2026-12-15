using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Tests
{
    public class ScanInputTests
    {
        [Theory]
        [InlineData("6001234", 1, "6001234")]
        [InlineData("  soap  ", 1, "soap")]
        [InlineData("5*6001234", 5, "6001234")]
        [InlineData(" 12 * Bathing Soap ", 12, "Bathing Soap")]
        [InlineData("9999*x", 9999, "x")]
        public void TryParse_accepts_valid_input(string raw, int qty, string term)
        {
            Assert.True(ScanInput.TryParse(raw, out int q, out string t));
            Assert.Equal(qty, q);
            Assert.Equal(term, t);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("0*abc")]
        [InlineData("-3*abc")]
        [InlineData("abc*5")]
        [InlineData("10000*abc")]
        [InlineData("5*")]
        [InlineData("*abc")]
        public void TryParse_rejects_empty_or_malformed_input(string? raw)
            => Assert.False(ScanInput.TryParse(raw, out _, out _));

        private static Product P(int id, string name, string code, string? barcode = null)
            => new() { ProductID = id, ProductName = name, ProductCode = code, Barcode = barcode };

        [Fact]
        public void Resolve_prefers_exact_barcode_then_code_then_name()
        {
            var list = new List<Product> { P(1, "Soap", "PC-001", "111"), P(2, "111", "111-X", "222"), P(3, "Soap bar", "PC-002", null) };
            Assert.Equal(1, ScanInput.Resolve(list, "111")!.ProductID);     // barcode beats a product literally named "111"
            Assert.Equal(3, ScanInput.Resolve(list, "pc-002")!.ProductID);  // case-insensitive code
            Assert.Equal(1, ScanInput.Resolve(list, "soap")!.ProductID);    // exact name
        }

        [Fact]
        public void Resolve_accepts_a_single_partial_match_but_not_an_ambiguous_one()
        {
            Assert.Equal(7, ScanInput.Resolve(new List<Product> { P(7, "Bathing Soap", "PC-001") }, "bath")!.ProductID);
            Assert.Null(ScanInput.Resolve(new List<Product> { P(1, "Soap A", "A"), P(2, "Soap B", "B") }, "soap"));
        }

        [Fact]
        public void Resolve_returns_null_for_no_candidates()
            => Assert.Null(ScanInput.Resolve(new List<Product>(), "anything"));
    }
}
