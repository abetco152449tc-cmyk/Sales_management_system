using System.Globalization;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Reports: a Date / Month filter drives two views —
    ///  * Sales: completed sales in the period, with line items and View Receipt.
    ///  * Top Products: best sellers, ranked EITHER by sales amount (revenue) OR by quantity sold
    ///    (units) — the chosen basis is stated on screen so there is no ambiguity.
    /// Only completed sales count; refunds are shown separately and excluded from revenue.
    /// </summary>
    public partial class frmReports : Form
    {
        private const string BasisAmount = "Sales amount (revenue)";
        private const string BasisQuantity = "Quantity sold (units)";

        private readonly IPOSService _posService;
        private readonly ISettingsService _settings;

        private List<SaleSummary> _currentSales = new();
        private List<TopProductRow> _currentTop = new();

        public frmReports(IPOSService posService, ISettingsService settings)
        {
            _posService = posService;
            _settings = settings;

            InitializeComponent();
            _cmbBasis.Items.AddRange(new object[] { BasisAmount, BasisQuantity });
            _cmbBasis.SelectedIndex = 0;
            _lblBasisNote.ForeColor = ModernTheme.TextSecondary;

            Load += async (s, e) => await RunReportAsync();
            _range.RangeChanged += async (s, e) => await RunReportAsync();
            _cmbBasis.SelectedIndexChanged += async (s, e) => await RunReportAsync();
            _btnExport.Click += (s, e) => ExportCsv();
            _btnReceipt.Click += async (s, e) => await ShowReceiptAsync();
            dgvSales.SelectionChanged += async (s, e) => await LoadSelectedSaleItemsAsync();
            _tabs.SelectedIndexChanged += (s, e) => UpdateSummaryLine();

            ModernTheme.Apply(this);
            ModernTheme.WhitenHeader(pnlHeader, lblTitle, lblSubtitle);
            lblSubtitle.ForeColor = ModernTheme.TextSecondary;
            pnlSummary.BackColor = ModernTheme.PrimaryLight;
            foreach (var g in new[] { dgvSales, dgvItems, dgvTop }) DialogTheme.StyleGrid(g, this);
            ModernTheme.StyleButton(_btnReceipt);
            _btnReceipt.BackColor = ModernTheme.PrimaryButton;
            _btnReceipt.ForeColor = Color.White;
            _btnReceipt.FlatAppearance.BorderSize = 0;
        }

        private void lblLine(string text) => lblDetailHeader.Text = text;

        private bool ByAmount => _cmbBasis.SelectedItem as string == BasisAmount;

        private async Task RunReportAsync()
        {
            try
            {
                var (start, end) = _range.Window;
                _currentSales = await _posService.GetSalesAsync(start, end, "Completed");
                _currentTop = await _posService.GetTopProductsAsync(start, end, ByAmount, 10);
                var refunds = await _posService.GetRefundTotalsAsync(start, end);

                dgvSales.Rows.Clear();
                foreach (var sale in _currentSales)
                {
                    int i = dgvSales.Rows.Add(
                        sale.SaleDate.ToString("yyyy-MM-dd HH:mm"), sale.TransactionCode, sale.CashierName,
                        CurrencyFormatter.Format(sale.TotalAmount), sale.PaymentMethod, sale.Status);
                    dgvSales.Rows[i].Tag = sale.SaleID;
                }
                dgvSales.ClearSelection();
                dgvItems.Rows.Clear();
                _btnReceipt.Enabled = false;
                lblLine("Line items — select a sale above to view its items");

                // Top products: highlight the column that the ranking is based on.
                dgvTop.Rows.Clear();
                int rank = 1;
                foreach (var p in _currentTop)
                    dgvTop.Rows.Add(rank++, p.ProductName, p.QuantitySold.ToString("N0"), CurrencyFormatter.Format(p.SalesAmount));
                var boldFont = new Font(dgvTop.DefaultCellStyle.Font ?? Font, FontStyle.Bold);
                dgvTop.Columns["Amount"]!.DefaultCellStyle.Font = ByAmount ? boldFont : dgvTop.DefaultCellStyle.Font;
                dgvTop.Columns["Qty"]!.DefaultCellStyle.Font = ByAmount ? dgvTop.DefaultCellStyle.Font : boldFont;
                dgvTop.Columns["Amount"]!.HeaderText = ByAmount ? "Sales amount  ▼ ranked by" : "Sales amount";
                dgvTop.Columns["Qty"]!.HeaderText = ByAmount ? "Quantity sold (units)" : "Quantity sold (units)  ▼ ranked by";

                _lblBasisNote.Text = (ByAmount
                    ? "Ranked by SALES AMOUNT: total revenue (₱) each product earned — highest first."
                    : "Ranked by QUANTITY SOLD: total units each product sold — highest first.")
                    + $"  Period: {_range.Description}. Completed sales only; refunds excluded.";

                var (count, revenue) = SalesReportCalculator.Summarize(_currentSales);
                _summaryText = $"{_range.Description}   ·   Completed sales: {count}   ·   Revenue: {CurrencyFormatter.Format(revenue)}" +
                               $"   ·   Refunds: {refunds.Count} ({CurrencyFormatter.Format(refunds.Amount)})";
                UpdateSummaryLine();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error running the report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string _summaryText = string.Empty;
        private void UpdateSummaryLine() => _lblSummary.Text = _summaryText;

        private int? SelectedSaleId =>
            dgvSales.SelectedRows.Count > 0 && dgvSales.SelectedRows[0].Tag is int id ? id : null;

        private async Task LoadSelectedSaleItemsAsync()
        {
            if (SelectedSaleId is not int saleId)
            {
                dgvItems.Rows.Clear();
                _btnReceipt.Enabled = false;
                return;
            }

            try
            {
                var sale = await _posService.GetSaleByIdAsync(saleId);
                dgvItems.Rows.Clear();
                if (sale == null) { lblLine("Line items — sale not found"); _btnReceipt.Enabled = false; return; }

                foreach (var item in sale.Items)
                    dgvItems.Rows.Add(item.ProductName, item.Quantity, CurrencyFormatter.Format(item.UnitPrice), CurrencyFormatter.Format(item.Subtotal));

                _btnReceipt.Enabled = true;
                var discount = string.IsNullOrEmpty(sale.DiscountType) ? "" : $"  ·  {sale.DiscountType} discount (ID {sale.DiscountIdNumber})";
                lblLine($"{sale.TransactionNumber}  ·  {sale.Items.Count} item(s)  ·  Total {CurrencyFormatter.Format(sale.TotalAmount)}{discount}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sale details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ShowReceiptAsync()
        {
            if (SelectedSaleId is not int saleId) return;
            try
            {
                var sale = await _posService.GetSaleByIdAsync(saleId);
                if (sale == null) return;
                var store = await _settings.GetStoreProfileAsync();
                using var receipt = new frmReceipt(sale, store);
                receipt.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open the receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            bool top = _tabs.SelectedIndex == 1;
            if ((top ? _currentTop.Count : _currentSales.Count) == 0)
            {
                MessageBox.Show("There is nothing to export for the selected period.", "Nothing to export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"{(top ? "top-products" : "sales-report")}-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string csv;
                if (top)
                {
                    int rank = 0;
                    csv = CsvExporter.BuildCsv(
                        new[] { "Rank", "Product", "Quantity sold", "Sales amount", "Ranked by" },
                        _currentTop.Select(p => new[] { (++rank).ToString(), p.ProductName, p.QuantitySold.ToString(CultureInfo.InvariantCulture),
                            p.SalesAmount.ToString("0.00", CultureInfo.InvariantCulture), ByAmount ? "Sales amount" : "Quantity" }));
                }
                else
                {
                    csv = CsvExporter.BuildCsv(
                        new[] { "Date", "Transaction Code", "Cashier", "Total", "Payment Method", "Status" },
                        _currentSales.Select(s => new[] { s.SaleDate.ToString("yyyy-MM-dd HH:mm"), s.TransactionCode, s.CashierName,
                            s.TotalAmount.ToString("0.00", CultureInfo.InvariantCulture), s.PaymentMethod, s.Status }));
                }
                File.WriteAllText(dialog.FileName, csv, System.Text.Encoding.UTF8);
                MessageBox.Show($"Exported to:\n{dialog.FileName}", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to CSV: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
