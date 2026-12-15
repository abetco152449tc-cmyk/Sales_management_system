using System.Data.SqlClient;
using Dapper;
using Serilog;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <summary>
    /// Idempotent schema upgrade run at startup so databases created from the original scripts
    /// pick up the new features (4 roles, PWD/Senior discount, refund approval, stock history)
    /// without a manual migration. Fresh installs get the same objects from 02_CreateTables.sql.
    /// </summary>
    public static class DatabaseUpgrader
    {
        private static readonly string[] Steps =
        {
            // ---- Users: allow the four roles --------------------------------------------------
            @"IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Users_Role' AND parent_object_id = OBJECT_ID('Users'))
              BEGIN
                  DECLARE @sql NVARCHAR(MAX) = N'';
                  SELECT @sql += 'ALTER TABLE Users DROP CONSTRAINT ' + QUOTENAME(name) + ';'
                  FROM sys.check_constraints
                  WHERE parent_object_id = OBJECT_ID('Users') AND definition LIKE '%Role%';
                  IF LEN(@sql) > 0 EXEC (@sql);
                  ALTER TABLE Users ADD CONSTRAINT CK_Users_Role
                      CHECK (Role IN ('Administrator', 'Manager', 'Inventory Analyst', 'Cashier'));
              END",

            // ---- Sales: discount ID, refund reason/approval, notes ---------------------------
            "IF COL_LENGTH('Sales', 'DiscountType') IS NULL ALTER TABLE Sales ADD DiscountType NVARCHAR(20) NULL",
            "IF COL_LENGTH('Sales', 'DiscountIdNumber') IS NULL ALTER TABLE Sales ADD DiscountIdNumber NVARCHAR(50) NULL",
            "IF COL_LENGTH('Sales', 'DiscountHolderName') IS NULL ALTER TABLE Sales ADD DiscountHolderName NVARCHAR(100) NULL",
            "IF COL_LENGTH('Sales', 'RefundReason') IS NULL ALTER TABLE Sales ADD RefundReason NVARCHAR(50) NULL",
            "IF COL_LENGTH('Sales', 'ApprovedByUserID') IS NULL ALTER TABLE Sales ADD ApprovedByUserID INT NULL",
            "IF COL_LENGTH('Sales', 'OriginalSaleID') IS NULL ALTER TABLE Sales ADD OriginalSaleID INT NULL",
            "IF COL_LENGTH('Sales', 'Notes') IS NULL ALTER TABLE Sales ADD Notes NVARCHAR(500) NULL",

            // ---- Stock history ---------------------------------------------------------------
            @"IF OBJECT_ID('StockMovements', 'U') IS NULL
              BEGIN
                  CREATE TABLE StockMovements (
                      MovementID   BIGINT IDENTITY(1,1) PRIMARY KEY,
                      MovementDate DATETIME2 NOT NULL DEFAULT GETDATE(),
                      ProductID    INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID),
                      MovementType NVARCHAR(30) NOT NULL,
                      Quantity     INT NOT NULL,
                      BalanceAfter INT NULL,
                      Reason       NVARCHAR(200) NULL,
                      Reference    NVARCHAR(100) NULL,
                      UserID       INT NULL
                  );
                  CREATE NONCLUSTERED INDEX IX_StockMovements_Date ON StockMovements(MovementDate);
                  CREATE NONCLUSTERED INDEX IX_StockMovements_Product ON StockMovements(ProductID);
              END"
        };

        public static async Task EnsureAsync(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                foreach (var sql in Steps)
                    await connection.ExecuteAsync(sql);

                await EnsureDemoStaffAsync(connection);
                Log.Information("Database schema is up to date.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database upgrade failed");
                throw;
            }
        }

        // One sample account per new role so each access level can be tried right away.
        // The administrator should change these passwords (Users screen -> Reset Password).
        private static async Task EnsureDemoStaffAsync(SqlConnection connection)
        {
            await SeedIfRoleMissing(connection, "Manager", "manager", "manager123", "Store Manager");
            await SeedIfRoleMissing(connection, "Inventory Analyst", "analyst", "analyst123", "Inventory Analyst");
        }

        private static async Task SeedIfRoleMissing(SqlConnection c, string role, string username, string password, string fullName)
        {
            var exists = await c.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Users WHERE Role = @Role OR Username = @Username", new { Role = role, Username = username });
            if (exists > 0) return;

            var hash = BCrypt.Net.BCrypt.HashPassword(password, 12);
            await c.ExecuteAsync(@"INSERT INTO Users (Username, PasswordHash, PasswordSalt, FullName, Role, IsActive)
                                   VALUES (@Username, @Hash, '', @FullName, @Role, 1)",
                new { Username = username, Hash = hash, FullName = fullName, Role = role });
        }
    }
}
