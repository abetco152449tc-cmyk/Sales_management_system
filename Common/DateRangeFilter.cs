using System.Drawing;
using System.Windows.Forms;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Reusable Date / Month filter bar: a preset dropdown (Today, Last 7 days, This month, Last
    /// month, Specific month, Custom range) plus the pickers that mode needs. Raises
    /// <see cref="RangeChanged"/> when the user changes anything.
    /// </summary>
    public class DateRangeFilter : Panel
    {
        private readonly ComboBox _mode = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly DateTimePicker _month = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", Width = 130, ShowUpDown = true };
        private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Width = 105 };
        private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Width = 105 };
        private readonly Label _lblPeriod = new() { AutoSize = true, Text = "Period:", ForeColor = ModernTheme.TextSecondary, Margin = new Padding(0, 7, 6, 0) };
        private readonly Label _lblFrom = new() { AutoSize = true, Text = "From", ForeColor = ModernTheme.TextSecondary, Margin = new Padding(10, 7, 4, 0) };
        private readonly Label _lblTo = new() { AutoSize = true, Text = "To", ForeColor = ModernTheme.TextSecondary, Margin = new Padding(8, 7, 4, 0) };
        private readonly FlowLayoutPanel _flow = new() { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, FlowDirection = FlowDirection.LeftToRight };
        private bool _suppress;

        public event EventHandler? RangeChanged;

        public DateRangeFilter(string defaultMode = ReportPeriod.Last7Days)
        {
            Height = 36;
            Dock = DockStyle.None;
            Font = new Font("Segoe UI", 9.5F);
            _mode.Items.AddRange(ReportPeriod.Modes);
            _month.Margin = new Padding(8, 3, 0, 0);
            _from.Margin = new Padding(0, 3, 0, 0);
            _to.Margin = new Padding(0, 3, 0, 0);
            _mode.Margin = new Padding(0, 3, 0, 0);

            _flow.Controls.AddRange(new Control[] { _lblPeriod, _mode, _month, _lblFrom, _from, _lblTo, _to });
            Controls.Add(_flow);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            _mode.SelectedItem = defaultMode;
            UpdateVisibility();

            _mode.SelectedIndexChanged += (s, e) => { UpdateVisibility(); Raise(); };
            _month.ValueChanged += (s, e) => Raise();
            _from.ValueChanged += (s, e) => Raise();
            _to.ValueChanged += (s, e) => Raise();
        }

        public (DateTime From, DateTime To) Range => ReportPeriod.Resolve(
            _mode.SelectedItem as string ?? ReportPeriod.Last7Days, DateTime.Today, _month.Value, _from.Value, _to.Value);

        /// <summary>Half-open [start, end) window for SQL queries.</summary>
        public (DateTime StartInclusive, DateTime EndExclusive) Window
        {
            get { var r = Range; return SalesReportCalculator.DateWindow(r.From, r.To); }
        }

        public string Description { get { var r = Range; return ReportPeriod.Describe(r.From, r.To); } }

        private void UpdateVisibility()
        {
            var m = _mode.SelectedItem as string;
            _month.Visible = m == ReportPeriod.SpecificMonth;
            _lblFrom.Visible = _from.Visible = _lblTo.Visible = _to.Visible = m == ReportPeriod.CustomRange;
        }

        private void Raise()
        {
            if (_suppress) return;
            RangeChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
