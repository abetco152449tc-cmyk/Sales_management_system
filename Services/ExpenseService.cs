using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <summary>
    /// Data access for the Expenses module (Phase 9). The <c>Expenses</c> and
    /// <c>ExpenseCategories</c> tables already exist and are seeded (Phase 3), so this is a plain
    /// CRUD service in the established Dapper style — no schema changes.
    /// </summary>
    public class ExpenseService : IExpenseService
    {
        private readonly string _connectionString;

        public ExpenseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<List<Expense>> GetAllExpensesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                SELECT e.ExpenseID, e.ExpenseDate, e.CategoryID, ec.CategoryName, e.Description,
                       e.Amount, e.PaymentMethod, e.RecordedBy, u.FullName AS RecordedByName, e.CreatedDate
                FROM Expenses e
                LEFT JOIN ExpenseCategories ec ON e.CategoryID = ec.CategoryID
                LEFT JOIN Users u ON e.RecordedBy = u.UserID
                ORDER BY e.ExpenseDate DESC, e.ExpenseID DESC";

            var expenses = await connection.QueryAsync<Expense>(query);
            return expenses.ToList();
        }

        public async Task<List<ExpenseCategory>> GetExpenseCategoriesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var categories = await connection.QueryAsync<ExpenseCategory>(
                "SELECT CategoryID, CategoryName, Description, IsActive FROM ExpenseCategories WHERE IsActive = 1 ORDER BY CategoryName");
            return categories.ToList();
        }

        public async Task<int> CreateExpenseAsync(Expense expense)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                INSERT INTO Expenses (ExpenseDate, CategoryID, Description, Amount, PaymentMethod, RecordedBy)
                VALUES (@ExpenseDate, @CategoryID, @Description, @Amount, @PaymentMethod, @RecordedBy);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            return await connection.ExecuteScalarAsync<int>(query, expense);
        }

        public async Task<bool> UpdateExpenseAsync(Expense expense)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = @"
                UPDATE Expenses SET
                    ExpenseDate = @ExpenseDate, CategoryID = @CategoryID, Description = @Description,
                    Amount = @Amount, PaymentMethod = @PaymentMethod
                WHERE ExpenseID = @ExpenseID";
            var rows = await connection.ExecuteAsync(query, expense);
            return rows > 0;
        }

        public async Task<bool> DeleteExpenseAsync(int expenseId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(
                "DELETE FROM Expenses WHERE ExpenseID = @ExpenseID", new { ExpenseID = expenseId });
            return rows > 0;
        }
    }
}
