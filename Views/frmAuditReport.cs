using System.Globalization;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Audit Report: the history of every stock movement (stock in, sales, refunds, damaged /
    /// expired write-offs, adjustments) with who did it and when, plus the system activity log
    /// (sales, refunds and their approvals, user changes). Filter by date/month, type or text and
    /// export either view to CSV. Read-only.
    /// </summary>
    public partial class frmAuditReport : Form
    {
        private readonly IAuditReportService _service;
        private List<StockMovement> _stock = new();
        private List<AuditLogEntry> _log = new();

        public frmAuditReport(IAuditReportService service)
        {
            _service = service;
            InitializeComponent();
            _cmbType.SelectedIndex = 0;

            _btnRun.Click += async (s, e) => await RunAsync();
            _range.RangeChanged += async (s, e) => await RunAsync();
            _cmbType.SelectedIndexChanged += async (s, e) => await RunAsync();
            _txtSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await RunAsync(); } };
            _btnExport.Click += (s, e) => Export();
            _tabs.SelectedIndexChanged += (s, e) => UpdateSummary();
            Load += async (s, e) => await RunAsync();

            ModernTheme.Apply(this);
            ModernTheme.WhitenHeader(pnlHeader, lblTitle, lblSubtitle);
            lblSubtitle.ForeColor = ModernTheme.TextSecondary;
            DialogTheme.StyleGrid(_gridStock, this);
            DialogTheme.StyleGrid(_gridLog, this);
        }

        private async Task RunAsync()
        {
            try
            {
                var (start, end) = _range.Window;
                var type = _cmbType.SelectedIndex <= 0 ? null : _cmbType.SelectedItem as string;
                var search = _txtSearch.Text;

                _stock = await _service.GetStockMovementsAsync(start, end, type, search);
                _log = await _service.GetAuditLogsAsync(start, end, search);

                _gridStock.Rows.Clear();
                foreach (var m in _stock)
                {
                    int i = _gridStock.Rows.Add(
                        m.MovementDate.ToString("yyyy-MM-dd HH:mm"), m.ProductName, m.MovementType,
                        m.Quantity > 0 ? "+" + m.Quantity : m.Quantity.ToString(), m.BalanceAfter, m.Reason, m.Reference, m.UserName);
                    var cell = _gridStock.Rows[i].Cells["Qty"];
                    cell.Style.ForeColor = m.Quantity > 0 ? ModernTheme.SuccessGreen : m.Quantity < 0 ? ModernTheme.ErrorRed : ModernTheme.TextSecondary;
                }

                _gridLog.Rows.Clear();
                foreach (var a in _log)
                    _gridLog.Rows.Add(a.Timestamp.ToString("yyyy-MM-dd HH:mm"), a.UserName, a.Action, a.TableName, a.Details);

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load the audit report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            if (_tabs.SelectedIndex == 0)
            {
                int inQty = _stock.Where(m => m.Quantity > 0).Sum(m => m.Quantity);
                int outQty = -_stock.Where(m => m.Quantity < 0).Sum(m => m.Quantity);
                _lblSummary.Text = $"{_range.Description}   ·   {_stock.Count} movement(s)   ·   +{inQty} in   ·   -{outQty} out";
            }
            else
            {
                _lblSummary.Text = $"{_range.Description}   ·   {_log.Count} event(s)";
            }
        }

        private void Export()
        {
            bool stockTab = _tabs.SelectedIndex == 0;
            if ((stockTab ? _stock.Count : _log.Count) == 0)
            {
                MessageBox.Show("There is nothing to export for this filter.", "Nothing to export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"{(stockTab ? "stock-history" : "activity-log")}-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string csv = stockTab
                    ? CsvExporter.BuildCsv(
                        new[] { "Date", "Product", "Movement", "Qty change", "Balance after", "Reason", "Reference", "By" },
                        _stock.Select(m => new[] { m.MovementDate.ToString("yyyy-MM-dd HH:mm"), m.ProductName, m.MovementType,
                            m.Quantity.ToString(CultureInfo.InvariantCulture), m.BalanceAfter.ToString(CultureInfo.InvariantCulture), m.Reason, m.Reference, m.UserName }))
                    : CsvExporter.BuildCsv(
                        new[] { "Date", "User", "Action", "Area", "Details" },
                        _log.Select(a => new[] { a.Timestamp.ToString("yyyy-MM-dd HH:mm"), a.UserName, a.Action, a.TableName, a.Details }));
                File.WriteAllText(dialog.FileName, csv, System.Text.Encoding.UTF8);
                MessageBox.Show($"Exported to:\n{dialog.FileName}", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
