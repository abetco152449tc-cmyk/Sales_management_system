using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Light CRUD over the pre-existing <c>Expenses</c> / <c>ExpenseCategories</c> tables (Phase 9).
    /// Follows the same thin direct-Dapper shape as <see cref="IInventoryService"/>'s category CRUD.
    /// </summary>
    public interface IExpenseService
    {
        Task<List<Expense>> GetAllExpensesAsync();
        Task<List<ExpenseCategory>> GetExpenseCategoriesAsync();
        Task<int> CreateExpenseAsync(Expense expense);
        Task<bool> UpdateExpenseAsync(Expense expense);
        Task<bool> DeleteExpenseAsync(int expenseId);
    }
}
