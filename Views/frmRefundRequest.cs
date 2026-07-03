using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmRefundRequest : Form
    {
        private readonly IPOSService _posService;
        private readonly ICurrentUserSession _session;
        private List<CartItem> _refundItems = new();

        public frmRefundRequest(IPOSService posService, ICurrentUserSession session)
        {
            InitializeComponent();
            _posService = posService;
            _session = session;
            WireUpEventHandlers();
        }

        private void WireUpEventHandlers()
        {
            this.Load += FrmRefundRequest_Load;
            btnLoadTransaction.Click += BtnLoadTransaction_Click;
            btnSearchByReceipt.Click += BtnSearchByReceipt_Click;
            dgvTransactionItems.CellValueChanged += DgvTransactionItems_CellValueChanged;
            // Commit the "Refund" checkbox as soon as it is clicked, otherwise CellValueChanged only
            // fires after the cell loses focus, so the first click on a checkbox appeared to do nothing.
            dgvTransactionItems.CurrentCellDirtyStateChanged += DgvTransactionItems_CurrentCellDirtyStateChanged;
            btnSubmitRequest.Click += BtnSubmitRequest_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void FrmRefundRequest_Load(object? sender, EventArgs e)
        {
            // Initialize form
            ClearForm();
        }

        private async void BtnLoadTransaction_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTransactionID.Text))
            {
                MessageBox.Show("Please enter a transaction ID.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Transaction? sale = null;
                if (int.TryParse(txtTransactionID.Text.Trim(), out var saleId))
                {
                    sale = await _posService.GetSaleByIdAsync(saleId);
                }
                if (sale == null)
                {
                    sale = await _posService.GetSaleByCodeAsync(txtTransactionID.Text.Trim());
                }

                if (sale == null)
                {
                    MessageBox.Show("Sale not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DisplayTransactionDetails(sale);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transaction: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearchByReceipt_Click(object? sender, EventArgs e)
        {
            // TODO: Implement receipt barcode scanning
            MessageBox.Show("Receipt scanning feature coming soon!", "Information", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvTransactionItems_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 4) // Refund checkbox column
            {
                var isChecked = (bool)dgvTransactionItems.Rows[e.RowIndex].Cells[4].Value;
                var item = dgvTransactionItems.Rows[e.RowIndex].Tag as CartItem;
                
                if (item != null)
                {
                    if (isChecked)
                    {
                        if (!_refundItems.Any(i => i.ProductID == item.ProductID))
                        {
                            _refundItems.Add(item);
                        }
                    }
                    else
                    {
                        _refundItems.RemoveAll(i => i.ProductID == item.ProductID);
                    }
                }
                
                UpdateRefundAmount();
            }
        }

        private void DgvTransactionItems_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvTransactionItems.IsCurrentCellDirty)
                dgvTransactionItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void UpdateRefundAmount()
        {
            // Refund the full line value of each ticked item (unit price x quantity sold). The refund
            // amount is derived, not typed, so it always matches the selected items.
            decimal totalRefund = _refundItems.Sum(item => item.Subtotal);
            numRefundAmount.Value = Math.Min(totalRefund, numRefundAmount.Maximum);
        }

        private async void BtnSubmitRequest_Click(object? sender, EventArgs e)
        {
            if (ValidateRefundRequest())
            {
                try
                {
                    var refundTransaction = new Transaction
                    {
                        TransactionNumber = $"REF-{DateTime.Now:yyyyMMdd-HHmmss}",
                        TransactionDate = DateTime.Now,
                        CashierID = _session.UserId,
                        CashierName = _session.FullName,
                        TotalAmount = (decimal)numRefundAmount.Value,
                        // Sales.PaymentMethod is NOT NULL with a CHECK constraint; a refund returns
                        // cash by default, so record "Cash" rather than an empty (invalid) value.
                        PaymentMethod = "Cash",
                        Status = "RefundRequested",
                        Items = _refundItems,
                        Notes = txtRefundReason.Text.Trim()
                    };

                    var success = await _posService.SubmitRefundRequestAsync(refundTransaction);
                    if (success)
                    {
                        MessageBox.Show("Refund request submitted successfully! Awaiting admin approval.", 
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to submit refund request.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error submitting refund request: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateRefundRequest()
        {
            if (_refundItems.Count == 0)
            {
                MessageBox.Show("Please select items to refund.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRefundReason.Text))
            {
                MessageBox.Show("Refund reason is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRefundReason.Focus();
                return false;
            }

            if (numRefundAmount.Value <= 0)
            {
                MessageBox.Show("Refund amount must be greater than 0.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numRefundAmount.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtTransactionID.Clear();
            txtRefundReason.Clear();
            txtCustomerName.Clear();
            txtCustomerContact.Clear();
            numRefundAmount.Value = 0;
            dgvTransactionItems.Rows.Clear();
            _refundItems.Clear();
        }

        private void DisplayTransactionDetails(Transaction transaction)
        {
            // Display transaction info
            lblTransactionDate.Text = $"Date: {transaction.TransactionDate:yyyy-MM-dd HH:mm}";
            lblTransactionCashier.Text = $"Cashier: {transaction.CashierName}";
            lblTransactionTotal.Text = $"Total: {CurrencyFormatter.Format(transaction.TotalAmount)}";

            // Display transaction items
            dgvTransactionItems.Rows.Clear();
            foreach (var item in transaction.Items)
            {
                var row = new DataGridViewRow();
                row.Tag = item;
                row.CreateCells(dgvTransactionItems,
                    item.ProductName,
                    item.Quantity,
                    CurrencyFormatter.Format(item.UnitPrice),
                    CurrencyFormatter.Format(item.Subtotal),
                    false); // Refund checkbox

                dgvTransactionItems.Rows.Add(row);
            }
        }
    }
}
