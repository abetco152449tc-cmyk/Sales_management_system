using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Phase 9 (Task 3): pins the CSV field-escaping rules (RFC 4180) used by the Sales report and
    /// Inventory exports — the one place in the export path with real, get-it-wrong-able logic.
    /// </summary>
    public class CsvExporterTests
    {
        [Theory]
        [InlineData("plain", "plain")]
        [InlineData("", "")]
        [InlineData("with space", "with space")]
        public void EscapeField_LeavesSimpleValuesUnquoted(string input, string expected)
        {
            Assert.Equal(expected, CsvExporter.EscapeField(input));
        }

        [Fact]
        public void EscapeField_QuotesWhenValueContainsAComma()
        {
            Assert.Equal("\"a,b\"", CsvExporter.EscapeField("a,b"));
        }

        [Fact]
        public void EscapeField_QuotesAndDoublesEmbeddedQuotes()
        {
            Assert.Equal("\"say \"\"hi\"\"\"", CsvExporter.EscapeField("say \"hi\""));
        }

        [Fact]
        public void EscapeField_QuotesWhenValueContainsNewline()
        {
            Assert.Equal("\"line1\nline2\"", CsvExporter.EscapeField("line1\nline2"));
        }

        [Fact]
        public void EscapeField_NullBecomesEmpty()
        {
            Assert.Equal("", CsvExporter.EscapeField(null));
        }

        [Fact]
        public void BuildCsv_WritesHeaderAndEscapedRows_WithCrlf()
        {
            var headers = new[] { "Name", "Note" };
            var rows = new[]
            {
                new[] { "Aspirin", "pain, relief" },
                new[] { "Vitamin C", "1,000mg" },
            };

            var csv = CsvExporter.BuildCsv(headers, rows);

            var expected =
                "Name,Note\r\n" +
                "Aspirin,\"pain, relief\"\r\n" +
                "Vitamin C,\"1,000mg\"\r\n";
            Assert.Equal(expected, csv);
        }
    }
}
