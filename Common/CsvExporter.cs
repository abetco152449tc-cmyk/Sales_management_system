using System.Text;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// A tiny, dependency-free CSV builder (Phase 9) used by the Sales report and Inventory exports.
    /// Full Excel/PDF export was judged disproportionate for this prototype (see ROADMAP); CSV opens
    /// directly in Excel and is trivially correct. The field-escaping rules follow RFC 4180: a field
    /// is quoted when it contains a comma, quote, or newline, and embedded quotes are doubled.
    /// </summary>
    public static class CsvExporter
    {
        /// <summary>Escapes a single field per RFC 4180, quoting only when necessary.</summary>
        public static string EscapeField(string? value)
        {
            value ??= string.Empty;

            bool mustQuote = value.Contains(',') || value.Contains('"')
                          || value.Contains('\n') || value.Contains('\r');

            if (!mustQuote) return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        /// <summary>
        /// Builds a full CSV document (with a header row) from the given headers and rows. Rows are
        /// padded/truncated implicitly by the caller; each cell is escaped. Lines are separated by
        /// CRLF, the convention Excel expects.
        /// </summary>
        public static string BuildCsv(IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
        {
            var sb = new StringBuilder();
            sb.Append(string.Join(",", headers.Select(EscapeField)));
            sb.Append("\r\n");

            foreach (var row in rows)
            {
                sb.Append(string.Join(",", row.Select(EscapeField)));
                sb.Append("\r\n");
            }

            return sb.ToString();
        }
    }
}
