using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem.Services
{
    /// <summary>
    /// Persists the store profile as key/value rows in an <c>AppSettings</c> table (Phase 9).
    ///
    /// The table is also declared in <c>02_CreateTables.sql</c> for fresh installs, but is created
    /// on demand here too so a database created before this phase keeps working without a manual
    /// migration. A tiny key/value store is deliberately used instead of a wide typed table — the
    /// prototype only needs a handful of scalar settings.
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private const string KeyStoreName = "StoreName";
        private const string KeyStoreAddress = "StoreAddress";
        private const string KeyStorePhone = "StorePhone";

        private readonly string _connectionString;

        public SettingsService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        private sealed class SettingRow
        {
            public string SettingKey { get; set; } = string.Empty;
            public string? SettingValue { get; set; }
        }

        private static async Task EnsureTableAsync(SqlConnection connection)
        {
            await connection.ExecuteAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AppSettings')
                CREATE TABLE AppSettings (
                    SettingKey   NVARCHAR(100) PRIMARY KEY,
                    SettingValue NVARCHAR(500) NULL
                );");
        }

        public async Task<StoreProfile> GetStoreProfileAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await EnsureTableAsync(connection);

            var rows = await connection.QueryAsync<SettingRow>(
                "SELECT SettingKey, SettingValue FROM AppSettings WHERE SettingKey IN (@Name, @Address, @Phone)",
                new { Name = KeyStoreName, Address = KeyStoreAddress, Phone = KeyStorePhone });

            var map = rows.ToDictionary(r => r.SettingKey, r => r.SettingValue ?? string.Empty);

            return new StoreProfile
            {
                StoreName = map.GetValueOrDefault(KeyStoreName, string.Empty),
                Address = map.GetValueOrDefault(KeyStoreAddress, string.Empty),
                Phone = map.GetValueOrDefault(KeyStorePhone, string.Empty),
            };
        }

        public async Task SaveStoreProfileAsync(StoreProfile profile)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await EnsureTableAsync(connection);

            await UpsertAsync(connection, KeyStoreName, profile.StoreName?.Trim() ?? string.Empty);
            await UpsertAsync(connection, KeyStoreAddress, profile.Address?.Trim() ?? string.Empty);
            await UpsertAsync(connection, KeyStorePhone, profile.Phone?.Trim() ?? string.Empty);
        }

        // Plain UPDATE-then-INSERT upsert (avoids MERGE's edge cases; the prototype's write volume
        // here is a single Save click, so the extra round-trip is irrelevant).
        private static async Task UpsertAsync(SqlConnection connection, string key, string value)
        {
            var updated = await connection.ExecuteAsync(
                "UPDATE AppSettings SET SettingValue = @Value WHERE SettingKey = @Key",
                new { Key = key, Value = value });

            if (updated == 0)
            {
                await connection.ExecuteAsync(
                    "INSERT INTO AppSettings (SettingKey, SettingValue) VALUES (@Key, @Value)",
                    new { Key = key, Value = value });
            }
        }
    }
}
