using System.Drawing.Printing;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// View / Print Receipt. The receipt sits in a scrollable "paper" area that fills the window;
    /// the action buttons live in their own docked footer, so they can never overlap the receipt
    /// text no matter how long the sale is.
    /// </summary>
    public partial class frmReceipt : Form
    {
        private readonly List<string> _lines;
        private readonly Transaction _sale;
        private int _printLineIndex;
        private static readonly Font PrintFont = new("Consolas", 9F);

        /// <summary>Parameterless constructor so the Visual Studio designer can open this form.</summary>
        public frmReceipt()
        {
            _lines = new List<string>();
            _sale = new Transaction();
            InitializeComponent();
        }

        public frmReceipt(Transaction sale, StoreProfile? store) : this()
        {
            _sale = sale;
            _lines.AddRange(ReceiptBuilder.Build(sale, store));

            Text = $"Receipt {sale.TransactionNumber}";
            txtPaper.Text = string.Join(Environment.NewLine, _lines);

            btnPrint.Click += (s, e) => Print();
            btnCopy.Click += (s, e) => { Clipboard.SetText(txtPaper.Text); btnCopy.Text = "Copied ✓"; };

            ModernTheme.Apply(this);
            DialogTheme.ScaleForDpi(this);
            txtPaper.Select(0, 0);
        }

        private void Print()
        {
            try
            {
                using var doc = new PrintDocument { DocumentName = $"Receipt {_sale.TransactionNumber}" };
                doc.PrintPage += Doc_PrintPage;
                using var dlg = new PrintDialog { Document = doc, UseEXDialog = true };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _printLineIndex = 0;
                doc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not print the receipt: {ex.Message}", "Print error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Doc_PrintPage(object? sender, PrintPageEventArgs e)
        {
            float y = e.MarginBounds.Top;
            float lineHeight = PrintFont.GetHeight(e.Graphics!) + 1;
            while (_printLineIndex < _lines.Count && y + lineHeight <= e.MarginBounds.Bottom)
            {
                e.Graphics!.DrawString(_lines[_printLineIndex], PrintFont, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                _printLineIndex++;
            }
            e.HasMorePages = _printLineIndex < _lines.Count;
        }
    }
}
