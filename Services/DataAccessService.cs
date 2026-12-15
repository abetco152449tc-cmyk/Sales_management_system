using System.Data;
using System.Data.SqlClient;
using Dapper;
using Serilog;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    public class DataAccessService : IDataAccessService
    {
        private readonly string _connectionString;

        public DataAccessService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Database errors are left to the caller: swallowing them here made an unreachable
        // database look like a wrong password.
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            using var connection = CreateConnection();
            const string query = @"
                    SELECT UserID, Username, PasswordHash, PasswordSalt, FullName, 
                           Role, Email, Phone, IsActive, FailedLoginAttempts, 
                           LastLoginDate, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
                    FROM Users 
                    WHERE Username = @Username";

            return await connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                using var connection = CreateConnection();
                // Read-only listing for the Users screen. Deliberately omits PasswordHash/Salt.
                const string query = @"
                    SELECT UserID, Username, FullName, Role, Email, Phone,
                           IsActive, FailedLoginAttempts, LastLoginDate, CreatedDate
                    FROM Users
                    ORDER BY Role, FullName";

                var users = await connection.QueryAsync<User>(query);
                return users.ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllUsersAsync");
                return new List<User>();
            }
        }

        public async Task<bool> UpdateLastLoginAsync(int userId)
        {
            try
            {
                using var connection = CreateConnection();
                const string query = @"
                    UPDATE Users 
                    SET LastLoginDate = GETDATE() 
                    WHERE UserID = @UserId";

                var rowsAffected = await connection.ExecuteAsync(query, new { UserId = userId });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in UpdateLastLoginAsync");
                return false;
            }
        }

        public async Task<bool> IncrementFailedLoginAttemptsAsync(int userId)
        {
            try
            {
                using var connection = CreateConnection();
                const string query = @"
                    UPDATE Users 
                    SET FailedLoginAttempts = FailedLoginAttempts + 1 
                    WHERE UserID = @UserId";

                var rowsAffected = await connection.ExecuteAsync(query, new { UserId = userId });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in IncrementFailedLoginAttemptsAsync");
                return false;
            }
        }

        public async Task<bool> ResetFailedLoginAttemptsAsync(int userId)
        {
            try
            {
                using var connection = CreateConnection();
                const string query = @"
                    UPDATE Users 
                    SET FailedLoginAttempts = 0 
                    WHERE UserID = @UserId";

                var rowsAffected = await connection.ExecuteAsync(query, new { UserId = userId });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in ResetFailedLoginAttemptsAsync");
                return false;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = CreateConnection();
                // SqlConnection supports OpenAsync, but IDbConnection does not.
                // Cast to SqlConnection to access OpenAsync.
                if (connection is SqlConnection sqlConnection)
                {
                    await sqlConnection.OpenAsync();
                    return sqlConnection.State == ConnectionState.Open;
                }
                else
                {
                    // Fallback for other IDbConnection implementations
                    connection.Open();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database connection failed");
                return false;
            }
        }
    }
}