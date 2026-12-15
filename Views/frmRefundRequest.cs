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
        private Transaction? _loadedSale;

        // Why the goods came back. Damaged / Expired items are written off, not restocked.
        private static readonly string[] Reasons = { "Damaged", "Expired", "Wrong item", "Customer changed mind", "Other" };

        public frmRefundRequest(IPOSService posService, ICurrentUserSession session)
        {
            InitializeComponent();
            _posService = posService;
            _session = session;
            BuildReasonUi();
            WireUpEventHandlers();
            ModernTheme.Apply(this);
            ModernTheme.MakePrimary(btnSubmitRequest);
        }

        // Fills the reason list and says up front who will approve the refund.
        private void BuildReasonUi()
        {
            _cmbReason.Items.Add("-- Select reason --");
            _cmbReason.Items.AddRange(Reasons);
            _cmbReason.SelectedIndex = 0;

            bool selfApprove = RolePolicy.CanIssueRefundWithoutAuthorization(_session.Role);
            _lblApproval.Text = selfApprove
                ? $"  ✔ Manager approval: you ({_session.FullName}) will be recorded as the approver."
                : "  ⚠ A Manager or Administrator must sign in to approve this refund.";
        }

        private void WireUpEventHandlers()
        {
            this.Load += FrmRefundRequest_Load;
            btnLoadTransaction.Click += BtnLoadTransaction_Click;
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
                MessageBox.Show("Please enter the sale code printed on the receipt.", "Validation Error",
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

                if (sale.Status != "Completed")
                {
                    MessageBox.Show($"Only completed sales can be refunded. This one is marked \"{sale.Status}\".",
                        "Cannot Refund", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var returned = await _posService.GetRefundedQuantitiesAsync(sale.TransactionID);
                DisplayTransactionDetails(sale, returned);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transaction: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTransactionItems_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colRefund.Index) return;

            _refundItems = dgvTransactionItems.Rows.Cast<DataGridViewRow>()
                .Where(r => r.Cells[colRefund.Index].Value is true)
                .Select(r => (CartItem)r.Tag!)
                .ToList();
            UpdateRefundAmount();
        }

        private void DgvTransactionItems_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvTransactionItems.IsCurrentCellDirty)
                dgvTransactionItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // The customer gets back what they actually paid for the ticked lines, so any discount and
        // the VAT on the original sale are taken into account.
        private void UpdateRefundAmount()
        {
            decimal amount = _loadedSale == null ? 0m : SaleCalculator.ComputeRefund(
                _refundItems.Sum(i => i.Subtotal), _loadedSale.Subtotal, _loadedSale.TotalAmount);
            numRefundAmount.Value = Math.Clamp(amount, numRefundAmount.Minimum, numRefundAmount.Maximum);
        }

        private async void BtnSubmitRequest_Click(object? sender, EventArgs e)
        {
            if (!ValidateRefundRequest())
            {
                return;
            }

            // Every refund needs Manager approval. A Manager/Administrator issuing it is the approver;
            // otherwise a Manager must authorise it with their own credentials at the till.
            // Phase 8 (RBAC): SubmitRefundRequestAsync executes the refund immediately — it returns
            // the money and adds the stock back — so it is not a request that an admin approves
            // later. An administrator may issue one directly; a cashier must have an administrator
            // authorise it at the till first. This is a single credential prompt, not a new
            // permissions framework. See RolePolicy for the single source of truth.
            string? authorizedBy = _session.FullName;
            int approverId = _session.UserId;
            if (!RolePolicy.CanIssueRefundWithoutAuthorization(_session.Role))
            {
                var authService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<IAuthenticationService>(Program.ServiceProvider!);
                using var authDialog = new frmAdminAuthorization(authService,
                    "Refunds need Manager approval. Ask a Manager or Administrator to sign in to approve this refund.");
                if (authDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return; // no valid administrator authorization — abort without processing
                }
                authorizedBy = authDialog.AuthorizedByFullName;
                approverId = authDialog.AuthorizedByUserId;
            }

            try
            {
                var refundTransaction = new Transaction
                {
                    TransactionNumber = $"REF-{DateTime.Now:yyyyMMdd-HHmmssfff}",
                    TransactionDate = DateTime.Now,
                    CashierID = _session.UserId,
                    CashierName = _session.FullName,
                    Subtotal = numRefundAmount.Value,
                    TotalAmount = numRefundAmount.Value,
                    // Sales.PaymentMethod is NOT NULL with a CHECK constraint; a refund returns
                    // cash by default, so record "Cash" rather than an empty (invalid) value.
                    PaymentMethod = "Cash",
                    Status = "Refunded",
                    Items = _refundItems,
                    RefundReason = (string)_cmbReason.SelectedItem!,
                    ApprovedByUserID = approverId,
                    ApprovedByName = authorizedBy ?? string.Empty,
                    OriginalSaleID = _loadedSale?.TransactionID,
                    Notes = $"{(string)_cmbReason.SelectedItem!}" +
                            (string.IsNullOrWhiteSpace(txtRefundReason.Text) ? "" : $" - {txtRefundReason.Text.Trim()}") +
                            CustomerNote() +
                            $" [Approved by {authorizedBy}]" +
                            (_loadedSale != null ? $" [Original sale {_loadedSale.TransactionNumber}]" : "")
                };

                var success = await _posService.SubmitRefundRequestAsync(refundTransaction);
                if (success)
                {
                    bool writeOff = refundTransaction.RefundReason is "Damaged" or "Expired";
                    MessageBox.Show(
                        writeOff
                            ? $"Refund processed. Approved by {authorizedBy}.\nThe returned goods are {refundTransaction.RefundReason.ToLowerInvariant()}, so they were NOT added back to sellable stock."
                            : $"Refund processed. Approved by {authorizedBy}.\nThe stock was restored.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to process refund.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing refund: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private string CustomerNote()
        {
            var parts = new[] { txtCustomerName.Text.Trim(), txtCustomerContact.Text.Trim() }.Where(p => p.Length > 0).ToArray();
            return parts.Length == 0 ? "" : $" [Customer: {string.Join(", ", parts)}]";
        }

        private bool ValidateRefundRequest()
        {
            if (_refundItems.Count == 0)
            {
                MessageBox.Show("Please select items to refund.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_cmbReason.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a refund reason (Damaged, Expired, ...).", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cmbReason.Focus();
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
            _cmbReason.SelectedIndex = 0;
            _loadedSale = null;
            txtCustomerName.Clear();
            txtCustomerContact.Clear();
            numRefundAmount.Value = 0;
            dgvTransactionItems.Rows.Clear();
            _refundItems.Clear();
        }

        private void DisplayTransactionDetails(Transaction sale, Dictionary<int, int> returned)
        {
            _loadedSale = sale;
            _refundItems.Clear();
            numRefundAmount.Value = 0;

            lblTransactionDate.Text = $"Date: {sale.TransactionDate:yyyy-MM-dd HH:mm}";
            lblTransactionCashier.Text = $"Cashier: {sale.CashierName}";
            lblTransactionTotal.Text = $"Total paid: {CurrencyFormatter.Format(sale.TotalAmount)}";

            // Units already refunded come off the matching lines, so nothing can be returned twice.
            var alreadyReturned = new Dictionary<int, int>(returned);
            dgvTransactionItems.Rows.Clear();
            foreach (var item in sale.Items)
            {
                int back = Math.Min(item.Quantity, alreadyReturned.GetValueOrDefault(item.ProductID));
                if (back > 0) alreadyReturned[item.ProductID] -= back;
                int left = item.Quantity - back;

                var row = new DataGridViewRow
                {
                    Tag = new CartItem
                    {
                        ProductID = item.ProductID,
                        ProductName = item.ProductName,
                        ProductCode = item.ProductCode,
                        UnitPrice = item.UnitPrice,
                        Quantity = left
                    }
                };
                row.CreateCells(dgvTransactionItems,
                    item.ProductName,
                    item.Quantity,
                    CurrencyFormatter.Format(item.UnitPrice),
                    CurrencyFormatter.Format(item.Subtotal),
                    back,
                    false);
                dgvTransactionItems.Rows.Add(row);

                if (left == 0)
                {
                    row.ReadOnly = true;
                    row.DefaultCellStyle.ForeColor = ModernTheme.TextLight;
                }
            }
            dgvTransactionItems.ClearSelection();

            if (dgvTransactionItems.Rows.Cast<DataGridViewRow>().All(r => r.ReadOnly))
                MessageBox.Show("Everything on this sale has already been refunded.", "Nothing to Refund",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
