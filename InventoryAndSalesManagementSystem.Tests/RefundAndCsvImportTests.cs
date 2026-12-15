using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    public class RefundAndCsvImportTests
    {
        [Fact]
        public void Refunding_the_whole_sale_returns_exactly_what_was_paid()
        {
            Assert.Equal(95m, SaleCalculator.ComputeRefund(100m, 100m, 95m));
        }

        [Fact]
        public void Refunding_one_line_returns_its_share_of_the_total_paid()
        {
            // 25 of a 100 subtotal that cost 115 with tax
            Assert.Equal(28.75m, SaleCalculator.ComputeRefund(25m, 100m, 115m));
        }

        [Fact]
        public void A_sale_with_no_subtotal_refunds_nothing_extra()
        {
            Assert.True(SaleCalculator.ComputeRefund(0m, 0m, 0m) == 0m);
        }

        [Fact]
        public void Parse_keeps_commas_quotes_and_line_breaks_inside_quoted_fields()
        {
            var rows = CsvExporter.Parse("Name,Note\r\n\"Juice, 1L\",\"He said \"\"cold\"\"\r\nplease\"\r\n");

            Assert.Equal(2, rows.Count);
            Assert.Equal("Juice, 1L", rows[1][0]);
            Assert.Equal("He said \"cold\"\r\nplease", rows[1][1]);
        }

        [Fact]
        public void Parse_ignores_byte_order_mark_and_blank_lines_and_keeps_empty_fields()
        {
            var rows = CsvExporter.Parse("﻿A,B,C\n\n1,,3\n,,\n");

            Assert.Equal(2, rows.Count);
            Assert.Equal("A", rows[0][0]);
            Assert.Equal(new[] { "1", "", "3" }, rows[1]);
        }

        [Fact]
        public void Parse_reads_back_what_BuildCsv_writes()
        {
            var csv = CsvExporter.BuildCsv(new[] { "A", "B" }, new[] { new[] { "x,y", "z\"q" } });

            Assert.Equal(new[] { "x,y", "z\"q" }, CsvExporter.Parse(csv)[1]);
        }
    }
}
