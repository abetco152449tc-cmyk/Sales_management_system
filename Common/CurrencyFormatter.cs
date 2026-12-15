using System.Globalization;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Formats monetary values in Philippine Pesos (PHP / ₱).
    ///
    /// The numeric part is always rendered with <see cref="CultureInfo.InvariantCulture"/>.
    /// This app is single-currency (PHP), so the machine locale must never influence the
    /// output. Relying on <c>decimal.ToString("C")</c> did exactly that — on a UK-locale
    /// machine it rendered prices as "£", which is the bug this helper replaces.
    /// </summary>
    public static class CurrencyFormatter
    {
        /// <summary>The Philippine Peso currency symbol.</summary>
        public const string Symbol = "₱";

        /// <summary>
        /// Formats an amount as the Peso symbol followed by a grouped, two-decimal
        /// number, e.g. <c>1450.5m</c> → "₱1,450.50". Independent of machine locale.
        /// </summary>
        public static string Format(decimal amount) =>
            Symbol + amount.ToString("N2", CultureInfo.InvariantCulture);
    }
}
