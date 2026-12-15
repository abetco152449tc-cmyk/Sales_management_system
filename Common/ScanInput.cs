using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Parsing + matching rules for the POS "scan or type, then Enter" box.
    /// Accepted input: <c>6001234567890</c> (quantity 1) or <c>5*6001234567890</c> (quantity 5);
    /// the term may be a barcode, a product code or a product name.
    /// </summary>
    public static class ScanInput
    {
        public const int MaxQuantity = 9999;

        /// <summary>Splits "qty*term". Returns false for empty or malformed input (zero/negative/huge/non-numeric qty, empty term).</summary>
        public static bool TryParse(string? raw, out int quantity, out string term)
        {
            quantity = 1; term = string.Empty;
            var text = raw?.Trim();
            if (string.IsNullOrEmpty(text)) return false;

            int star = text.IndexOf('*');
            if (star < 0) { term = text; return true; }

            if (!int.TryParse(text.AsSpan(0, star).Trim(), out int qty) || qty < 1 || qty > MaxQuantity) return false;
            var rest = text[(star + 1)..].Trim();
            if (rest.Length == 0) return false;

            quantity = qty; term = rest;
            return true;
        }

        /// <summary>
        /// Picks the product a scan/typed term refers to: an exact barcode, then exact product code,
        /// then exact name; otherwise the only candidate if there is exactly one. Returns null when
        /// there is no match or the term is ambiguous.
        /// </summary>
        public static Product? Resolve(IReadOnlyList<Product> candidates, string term)
        {
            if (candidates.Count == 0 || string.IsNullOrWhiteSpace(term)) return null;
            static bool Eq(string? a, string b) => string.Equals(a?.Trim(), b, StringComparison.OrdinalIgnoreCase);

            term = term.Trim();
            return candidates.FirstOrDefault(p => Eq(p.Barcode, term))
                ?? candidates.FirstOrDefault(p => Eq(p.ProductCode, term))
                ?? candidates.FirstOrDefault(p => Eq(p.ProductName, term))
                ?? (candidates.Count == 1 ? candidates[0] : null);
        }
    }
}
