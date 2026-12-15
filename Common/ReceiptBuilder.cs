using System.Text;
using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Lays a sale out as a fixed-width (monospace) receipt. Pure so the layout can be unit-tested;
    /// the same lines feed both the on-screen preview and the printout, so they always match.
    /// </summary>
    public static class ReceiptBuilder
    {
        public const int Width = 42;

        public static List<string> Build(Transaction sale, StoreProfile? store)
        {
            var lines = new List<string>();
            var rule = new string('-', Width);
            var dbl = new string('=', Width);

            string storeName = string.IsNullOrWhiteSpace(store?.StoreName) ? "Market" : store!.StoreName.Trim();
            lines.Add(Center(storeName.ToUpperInvariant()));
            if (!string.IsNullOrWhiteSpace(store?.Address)) lines.AddRange(Wrap(store!.Address.Trim()).Select(Center));
            if (!string.IsNullOrWhiteSpace(store?.Phone)) lines.Add(Center("Tel: " + store!.Phone.Trim()));
            lines.Add(dbl);
            lines.Add(sale.Status == "Refunded" ? Center("REFUND RECEIPT") : Center("SALES RECEIPT"));
            lines.Add(rule);
            lines.Add(Pair("Receipt #:", sale.TransactionNumber));
            lines.Add(Pair("Date:", sale.TransactionDate.ToString("yyyy-MM-dd HH:mm")));
            lines.Add(Pair("Cashier:", sale.CashierName));
            lines.Add(rule);

            foreach (var item in sale.Items)
            {
                lines.AddRange(Wrap(item.ProductName));
                lines.Add(Pair($"  {item.Quantity} x {Money(item.UnitPrice)}", Money(item.Subtotal)));
            }

            lines.Add(rule);
            lines.Add(Pair("Subtotal", Money(sale.Subtotal > 0 ? sale.Subtotal : sale.Items.Sum(i => i.Subtotal))));
            if (sale.DiscountAmount > 0)
            {
                string label = string.IsNullOrWhiteSpace(sale.DiscountType)
                    ? "Discount" : $"{sale.DiscountType} discount (20%)";
                lines.Add(Pair(label, "-" + Money(sale.DiscountAmount)));
                if (!string.IsNullOrWhiteSpace(sale.DiscountIdNumber))
                    lines.Add(Pair("  ID No.:", sale.DiscountIdNumber));
            }
            if (sale.TaxAmount > 0) lines.Add(Pair("VAT", Money(sale.TaxAmount)));
            lines.Add(dbl);
            lines.Add(Pair("TOTAL", Money(sale.TotalAmount)));
            lines.Add(dbl);

            lines.Add(Pair("Payment:", PaymentLabel(sale.PaymentMethod)));
            if (!string.IsNullOrWhiteSpace(sale.PaymentReference)) lines.Add(Pair("Reference:", sale.PaymentReference));
            if (sale.PaymentMethod == "Cash" && sale.AmountReceived > 0)
            {
                lines.Add(Pair("Cash received:", Money(sale.AmountReceived)));
                lines.Add(Pair("Change:", Money(sale.ChangeGiven)));
            }
            if (sale.Status == "Refunded" && !string.IsNullOrWhiteSpace(sale.RefundReason))
                lines.Add(Pair("Refund reason:", sale.RefundReason));

            lines.Add(rule);
            lines.Add(Center("Thank you for your purchase!"));
            lines.Add(Center("Keep this receipt for returns."));
            return lines;
        }

        public static string BuildText(Transaction sale, StoreProfile? store) =>
            string.Join(Environment.NewLine, Build(sale, store));

        private static string Money(decimal amount) => CurrencyFormatter.Format(amount);

        private static string PaymentLabel(string method) => method switch
        {
            "MobileMoney" => "Mobile Money",
            _ => method
        };

        private static string Center(string text)
        {
            if (text.Length >= Width) return text;
            return new string(' ', (Width - text.Length) / 2) + text;
        }

        /// <summary>Left text and right text on one line; if they don't fit, the left is trimmed.</summary>
        public static string Pair(string left, string right)
        {
            right ??= string.Empty;
            int space = Width - right.Length - 1;
            if (space < 1) return left + " " + right;
            if (left.Length > space) left = left[..Math.Max(0, space - 1)] + "…";
            return left + new string(' ', Width - left.Length - right.Length) + right;
        }

        private static IEnumerable<string> Wrap(string text)
        {
            var sb = new StringBuilder();
            foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (sb.Length > 0 && sb.Length + 1 + word.Length > Width)
                {
                    yield return sb.ToString();
                    sb.Clear();
                }
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(word);
            }
            if (sb.Length > 0) yield return sb.ToString();
        }
    }
}
