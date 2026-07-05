using System.Globalization;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Phase 9 (Task 3): the Sales report — and, with it, the app's first real completed-sale
    /// history view (Phase 6 confirmed none existed anywhere; only single-sale lookups did). Lists
    /// completed sales in a chosen date range, shows a running count/revenue summary, lets you view a
    /// selected sale's line items (master-detail), and exports the list to CSV.
    ///
    /// Follows the direct-service dialog pattern. The fiddly date-window and totals logic lives in the
    /// pure <see cref="SalesReportCalculator"/> (unit-tested); this form just wires it to the UI.
    /// </summary>
    public partial class frmReports : Form
    {
        private readonly IPOSService _posService;
        private List<SaleSummary> _currentSales = new();

        public frmReports(IPOSService posService)
        {
            InitializeComponent();
            _posService = posService;

            // Default to the last 30 days so the report shows real data the moment it opens.
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            this.Load += async (s, e) => await RunReportAsync();
            btnRun.Click += async (s, e) => await RunReportAsync();
            btnExport.Click += (s, e) => ExportCsv();
            dgvSales.SelectionChanged += async (s, e) => await LoadSelectedSaleItemsAsync();
        }

        private async Task RunReportAsync()
        {
            try
            {
                var (start, end) = SalesReportCalculator.DateWindow(dtpFrom.Value, dtpTo.Value);
                _currentSales = await _posService.GetSalesAsync(start, end, "Completed");

                dgvSales.Rows.Clear();
                foreach (var sale in _currentSales)
                {
                    var row = new DataGridViewRow();
                    row.Tag = sale.SaleID;
                    row.CreateCells(dgvSales,
                        sale.SaleDate.ToString("yyyy-MM-dd HH:mm"),
                        sale.TransactionCode,
                        sale.CashierName,
                        CurrencyFormatter.Format(sale.TotalAmount),
                        sale.PaymentMethod,
                        sale.Status);
                    dgvSales.Rows.Add(row);
                }

                var (count, revenue) = SalesReportCalculator.Summarize(_currentSales);
                lblSummary.Text = $"Completed sales: {count}   ·   Revenue: {CurrencyFormatter.Format(revenue)}";

                dgvSales.ClearSelection();
                dgvItems.Rows.Clear();
                lblDetailHeader.Text = "Line items — select a sale above to view its items";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error running the sales report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadSelectedSaleItemsAsync()
        {
            if (dgvSales.SelectedRows.Count == 0 || dgvSales.SelectedRows[0].Tag is not int saleId)
            {
                dgvItems.Rows.Clear();
                return;
            }

            try
            {
                var sale = await _posService.GetSaleByIdAsync(saleId);
                dgvItems.Rows.Clear();
                if (sale == null)
                {
                    lblDetailHeader.Text = "Line items — sale not found";
                    return;
                }

                foreach (var item in sale.Items)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dgvItems,
                        item.ProductName,
                        item.Quantity,
                        CurrencyFormatter.Format(item.UnitPrice),
                        CurrencyFormatter.Format(item.Subtotal));
                    dgvItems.Rows.Add(row);
                }

                lblDetailHeader.Text = $"Line items for {sale.TransactionNumber}  ·  {sale.Items.Count} item(s)  ·  Total {CurrencyFormatter.Format(sale.TotalAmount)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sale details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            if (_currentSales.Count == 0)
            {
                MessageBox.Show("There are no sales to export for the selected range.", "Nothing to export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"sales-report-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var headers = new[] { "Date", "Transaction Code", "Cashier", "Total", "Payment Method", "Status" };
                var rows = _currentSales.Select(s => new[]
                {
                    s.SaleDate.ToString("yyyy-MM-dd HH:mm"),
                    s.TransactionCode,
                    s.CashierName,
                    s.TotalAmount.ToString("0.00", CultureInfo.InvariantCulture),
                    s.PaymentMethod,
                    s.Status
                });

                var csv = CsvExporter.BuildCsv(headers, rows);
                File.WriteAllText(dialog.FileName, csv);

                MessageBox.Show($"Exported {_currentSales.Count} sale(s) to:\n{dialog.FileName}", "Export complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to CSV: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
