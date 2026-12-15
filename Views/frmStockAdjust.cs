using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Stock In (receiving) and stock removal (Damaged / Expired write-off / count correction) for
    /// one product. Every change is saved to the stock history, which the Audit Report shows.
    /// </summary>
    public partial class frmStockAdjust : Form
    {
        private const string ActIn = "Stock In — goods received";
        private const string ActDamaged = "Write-off — Damaged";
        private const string ActExpired = "Write-off — Expired";
        private const string ActAdjust = "Adjustment — stock count correction (remove)";

        private readonly IInventoryService _inventory;
        private readonly ICurrentUserSession _session;
        private readonly Product _product;

        public frmStockAdjust(IInventoryService inventory, ICurrentUserSession session, Product product)
        {
            _inventory = inventory;
            _session = session;
            _product = product;

            InitializeComponent();

            lblProductName.Text = product.ProductName;
            lblProductInfo.Text = $"Code {product.ProductCode}   ·   Current stock: {product.CurrentStock} {product.UnitOfMeasure}";
            lblProductInfo.ForeColor = ModernTheme.TextSecondary;
            lblAction.ForeColor = lblQuantity.ForeColor = _lblNote.ForeColor = ModernTheme.TextSecondary;
            _lblError.ForeColor = ModernTheme.ErrorRed;
            _cmbAction.Items.AddRange(new object[] { ActIn, ActDamaged, ActExpired, ActAdjust });

            _cmbAction.SelectedIndexChanged += (s, e) => UpdateHints();
            _numQty.ValueChanged += (s, e) => UpdateHints();
            _btnSave.Click += async (s, e) => await SaveAsync();
            _cmbAction.SelectedIndex = 0;

            ModernTheme.Apply(this);
            BackColor = Color.White;
            _btnSave.BackColor = ModernTheme.PrimaryButton;
            _btnSave.ForeColor = Color.White;
            _btnSave.FlatAppearance.BorderSize = 0;
        }

        private bool IsStockIn => _cmbAction.SelectedItem as string == ActIn;

        private void UpdateHints()
        {
            _lblNote.Text = IsStockIn ? "Supplier invoice / delivery reference (optional)" : "Note (what happened) *";
            int after = _product.CurrentStock + (IsStockIn ? 1 : -1) * (int)_numQty.Value;
            _lblResult.Text = $"Stock after this change: {after} {_product.UnitOfMeasure}";
            _lblResult.ForeColor = after < 0 ? ModernTheme.ErrorRed : ModernTheme.TextPrimary;
        }

        private async Task SaveAsync()
        {
            _lblError.Text = string.Empty;
            int qty = (int)_numQty.Value;
            string note = _txtNote.Text.Trim();
            var action = _cmbAction.SelectedItem as string;

            if (!IsStockIn && note.Length == 0) { _lblError.Text = "Please add a note explaining the write-off / adjustment."; return; }
            if (!IsStockIn && qty > _product.CurrentStock) { _lblError.Text = $"Only {_product.CurrentStock} in stock — cannot remove {qty}."; return; }

            _btnSave.Enabled = false;
            try
            {
                bool ok = action switch
                {
                    ActIn => await _inventory.StockInAsync(_product.ProductID, qty, _session.UserId, "Stock received", note),
                    ActDamaged => await _inventory.AdjustStockAsync(_product.ProductID, qty, "Damaged", note, _session.UserId),
                    ActExpired => await _inventory.AdjustStockAsync(_product.ProductID, qty, "Expired", note, _session.UserId),
                    _ => await _inventory.AdjustStockAsync(_product.ProductID, qty, "Adjustment", note, _session.UserId)
                };
                if (!ok) { _lblError.Text = "The stock change could not be saved (stock may have changed). Refresh and try again."; return; }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = $"Error: {ex.Message}";
            }
            finally
            {
                _btnSave.Enabled = true;
            }
        }
    }
}
