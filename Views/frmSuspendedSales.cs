using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmSuspendedSales : Form
    {
        private readonly IPOSService _posService;
        private readonly ICurrentUserSession _session;
        private List<Transaction> _suspendedTransactions = new();
        private Transaction? _selectedTransaction;
        private readonly ToolTip _roleToolTip = new ToolTip(); // explains role-gated (disabled) controls

        // Set when the user resumes a held sale. The POS reads this after the dialog closes with OK
        // and repopulates the cart with these items.
        public Transaction? ResumedTransaction { get; private set; }

        public frmSuspendedSales(IPOSService posService, ICurrentUserSession session)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakePrimary(btnResume);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakeDanger(btnDelete);
            _posService = posService;
            _session = session;

            // Role-aware default for the filter: a cashier lands seeing only their own held sales,
            // an administrator lands seeing everyone's. Set before wiring events so it doesn't
            // trigger a redundant reload. (The checkbox stays toggleable either way.)
            chkShowOnlyMine.Checked = !RolePolicy.IsAdministrator(_session.Role);

            ApplyRolePermissions();
            WireUpEventHandlers();
        }

        // Phase 8 (RBAC): permanently deleting a suspended sale is irreversible, so it is
        // restricted to administrators. Cashiers can still suspend/resume their own sales; the
        // Delete button is disabled (layout preserved) with a tooltip explaining why.
        private void ApplyRolePermissions()
        {
            if (!RolePolicy.CanDeleteSuspendedSale(_session.Role))
            {
                btnDelete.Enabled = false;
                const string reason = "Deleting a suspended sale is restricted to administrators.";
                _roleToolTip.SetToolTip(btnDelete, reason);
                // A disabled control never fires the mouse events SetToolTip relies on, so the tip
                // above would never actually appear on hover. Attach the fallback that shows it
                // manually by hit-testing on the parent. (Phase 9, Task 0.)
                DisabledControlTooltip.Attach(_roleToolTip, btnDelete, reason);
            }
        }

        private void WireUpEventHandlers()
        {
            this.Load += FrmSuspendedSales_Load;
            dgvSuspendedSales.SelectionChanged += DgvSuspendedSales_SelectionChanged;
            btnResume.Click += BtnResume_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            chkShowOnlyMine.CheckedChanged += ChkShowOnlyMine_CheckedChanged;
        }

        private async void FrmSuspendedSales_Load(object? sender, EventArgs e)
        {
            await LoadSuspendedSalesAsync();
        }

        private async Task LoadSuspendedSalesAsync()
        {
            try
            {
                var cashierId = chkShowOnlyMine.Checked ? (int?)_session.UserId : null;
                _suspendedTransactions = await _posService.GetSuspendedTransactionsAsync(cashierId);
                DisplaySuspendedSales();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading suspended sales: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplaySuspendedSales()
        {
            dgvSuspendedSales.Rows.Clear();
            
            foreach (var transaction in _suspendedTransactions)
            {
                var row = new DataGridViewRow();
                row.Tag = transaction;
                row.CreateCells(dgvSuspendedSales,
                    transaction.TransactionNumber,
                    transaction.TransactionDate.ToString("yyyy-MM-dd HH:mm"),
                    CurrencyFormatter.Format(transaction.TotalAmount),
                    transaction.Items.Count.ToString(),
                    transaction.CashierName);

                dgvSuspendedSales.Rows.Add(row);
            }
        }

        private void DgvSuspendedSales_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSuspendedSales.SelectedRows.Count > 0)
            {
                _selectedTransaction = dgvSuspendedSales.SelectedRows[0].Tag as Transaction;
                DisplayTransactionPreview();
            }
            else
            {
                _selectedTransaction = null;
                dgvSuspendedCartPreview.Rows.Clear();
            }
        }

        private void DisplayTransactionPreview()
        {
            if (_selectedTransaction == null) return;

            dgvSuspendedCartPreview.Rows.Clear();
            
            foreach (var item in _selectedTransaction.Items)
            {
                var row = new DataGridViewRow();
                row.CreateCells(dgvSuspendedCartPreview,
                    item.ProductName,
                    item.Quantity,
                    CurrencyFormatter.Format(item.UnitPrice),
                    CurrencyFormatter.Format(item.Subtotal));

                dgvSuspendedCartPreview.Rows.Add(row);
            }
        }

        private async void BtnResume_Click(object? sender, EventArgs e)
        {
            if (_selectedTransaction == null)
            {
                MessageBox.Show("Please select a suspended sale to resume.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Pulls the held sale back (with its items) and consumes the draft. The POS reloads
                // the returned items into the cart when we close with DialogResult.OK.
                var resumed = await _posService.ResumeTransactionAsync(_selectedTransaction.TransactionID);
                if (resumed != null)
                {
                    ResumedTransaction = resumed;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to resume suspended sale.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resuming suspended sale: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedTransaction == null)
            {
                MessageBox.Show("Please select a suspended sale to delete.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to delete suspended sale {_selectedTransaction.TransactionNumber}?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var success = await _posService.DeleteSuspendedTransactionAsync(_selectedTransaction.TransactionID);
                    if (success)
                    {
                        MessageBox.Show("Suspended sale deleted successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadSuspendedSalesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete suspended sale.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting suspended sale: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void ChkShowOnlyMine_CheckedChanged(object? sender, EventArgs e)
        {
            await LoadSuspendedSalesAsync();
        }
    }
}
