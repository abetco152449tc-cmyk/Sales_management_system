using System.Globalization;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Phase 9 (Task 1): light Expenses CRUD over the pre-existing, already-seeded
    /// <c>Expenses</c> / <c>ExpenseCategories</c> tables. Follows the established sibling-dialog
    /// pattern (frmCategories / frmSuppliers): it takes its services in the constructor and talks to
    /// <see cref="IExpenseService"/> directly. Amounts use <see cref="CurrencyFormatter"/>; the
    /// recording user is attributed from <see cref="ICurrentUserSession"/>.
    /// </summary>
    public partial class frmExpenses : Form
    {
        private readonly IExpenseService _expenseService;
        private readonly ICurrentUserSession _session;
        private List<ExpenseCategory> _categories = new();

        public frmExpenses(IExpenseService expenseService, ICurrentUserSession session)
        {
            InitializeComponent();
            InventoryAndSalesManagementSystem.Common.ModernTheme.Apply(this);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakePrimary(btnAdd);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakeSecondary(btnEdit);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakeDanger(btnDelete);
            InventoryAndSalesManagementSystem.Common.ModernTheme.MakeSecondary(btnClear);
            _expenseService = expenseService;
            _session = session;

            this.Load += FrmExpenses_Load;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();
            dgvExpenses.SelectionChanged += DgvExpenses_SelectionChanged;
        }

        private async void FrmExpenses_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadExpensesAsync();
            ClearInputs();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                _categories = await _expenseService.GetExpenseCategoriesAsync();
                cmbCategory.Items.Clear();
                foreach (var c in _categories) cmbCategory.Items.Add(c);
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading expense categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadExpensesAsync()
        {
            try
            {
                var expenses = await _expenseService.GetAllExpensesAsync();
                dgvExpenses.Rows.Clear();
                foreach (var expense in expenses)
                {
                    var row = new DataGridViewRow();
                    row.Tag = expense;
                    row.CreateCells(dgvExpenses,
                        expense.ExpenseDate.ToString("yyyy-MM-dd"),
                        expense.CategoryName,
                        expense.Description,
                        CurrencyFormatter.Format(expense.Amount),
                        expense.PaymentMethod ?? string.Empty,
                        expense.RecordedByName);
                    dgvExpenses.Rows.Add(row);
                }

                var total = expenses.Sum(x => x.Amount);
                lblTotal.Text = $"{expenses.Count} expense(s)   ·   Total: {CurrencyFormatter.Format(total)}";
                dgvExpenses.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading expenses: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvExpenses_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0) return;
            if (dgvExpenses.SelectedRows[0].Tag is not Expense expense) return;

            dtpDate.Value = expense.ExpenseDate == default ? DateTime.Today : expense.ExpenseDate;
            SelectCategory(expense.CategoryID);
            txtAmount.Text = expense.Amount.ToString("0.00", CultureInfo.InvariantCulture);
            txtDescription.Text = expense.Description;
            SelectPayment(expense.PaymentMethod);
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryBuildExpenseFromInputs(out var expense)) return;
            try
            {
                await _expenseService.CreateExpenseAsync(expense);
                await LoadExpensesAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding expense: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0 || dgvExpenses.SelectedRows[0].Tag is not Expense selected)
            {
                MessageBox.Show("Select an expense to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryBuildExpenseFromInputs(out var expense)) return;
            expense.ExpenseID = selected.ExpenseID;

            try
            {
                await _expenseService.UpdateExpenseAsync(expense);
                await LoadExpensesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating expense: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0 || dgvExpenses.SelectedRows[0].Tag is not Expense selected)
            {
                MessageBox.Show("Select an expense to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Delete this expense ({CurrencyFormatter.Format(selected.Amount)} — {selected.Description})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _expenseService.DeleteExpenseAsync(selected.ExpenseID);
                await LoadExpensesAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting expense: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Builds an Expense from the input controls, validating via the pure ExpenseValidator so the
        // same rules cover Add and Update. Returns false (after showing why) if invalid.
        private bool TryBuildExpenseFromInputs(out Expense expense)
        {
            expense = new Expense();

            int? categoryId = (cmbCategory.SelectedItem as ExpenseCategory)?.CategoryID;

            decimal amount = 0m;
            if (!string.IsNullOrWhiteSpace(txtAmount.Text) &&
                !decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                MessageBox.Show("Amount must be a valid number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var error = ExpenseValidator.Validate(categoryId, txtDescription.Text, amount);
            if (error != null)
            {
                MessageBox.Show(error, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            expense.ExpenseDate = dtpDate.Value.Date;
            expense.CategoryID = categoryId!.Value;
            expense.Description = txtDescription.Text.Trim();
            expense.Amount = amount;
            expense.PaymentMethod = cmbPayment.SelectedItem?.ToString();
            expense.RecordedBy = _session.UserId > 0 ? _session.UserId : null;
            return true;
        }

        private void SelectCategory(int categoryId)
        {
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (cmbCategory.Items[i] is ExpenseCategory c && c.CategoryID == categoryId)
                {
                    cmbCategory.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SelectPayment(string? paymentMethod)
        {
            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                cmbPayment.SelectedIndex = -1;
                return;
            }
            if (!cmbPayment.Items.Contains(paymentMethod)) cmbPayment.Items.Add(paymentMethod);
            cmbPayment.SelectedItem = paymentMethod;
        }

        private void ClearInputs()
        {
            dtpDate.Value = DateTime.Today;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            txtAmount.Clear();
            txtDescription.Clear();
            cmbPayment.SelectedIndex = -1;
            dgvExpenses.ClearSelection();
        }
    }
}
