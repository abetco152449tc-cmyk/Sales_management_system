using System.Text;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// A tiny, dependency-free CSV builder (Phase 9) used by the Sales report and Inventory exports.
    /// Full Excel/PDF export was judged disproportionate for this prototype; CSV opens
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
        /// Reads RFC 4180 CSV text into rows of fields (quoted fields may contain commas, quotes and
        /// line breaks). Blank lines are skipped and a leading byte-order mark is ignored.
        /// </summary>
        public static List<List<string>> Parse(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;

            void EndRow()
            {
                row.Add(field.ToString());
                field.Clear();
                if (row.Any(f => f.Trim().Length > 0)) rows.Add(row);
                row = new List<string>();
            }

            text = (text ?? string.Empty).TrimStart('\uFEFF');
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '"' && field.Length == 0) quoted = true;
                else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
                else if (c == '\n') EndRow();
                else if (c != '\r') field.Append(c);
            }
            if (field.Length > 0 || row.Count > 0) EndRow();
            return rows;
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
