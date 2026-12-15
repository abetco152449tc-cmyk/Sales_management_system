# Setup & Technical Notes

How to stand up the **Sales Management System** on a fresh Windows machine, what the
seed data contains, and how a few of the moving parts (connection string, `AppSettings`, logs) fit
together.

- [Prerequisites](#prerequisites)
- [1. Create & seed the database](#1-create--seed-the-database)
- [2. Configure the connection string](#2-configure-the-connection-string)
- [3. Build & run](#3-build--run)
- [4. Demo credentials](#4-demo-credentials)
- [5. What the seed contains](#5-what-the-seed-contains)
- [6. How the `AppSettings` table works](#6-how-the-appsettings-table-works)
- [7. Logs](#7-logs)
- [8. Running the tests](#8-running-the-tests)
- [9. Troubleshooting](#9-troubleshooting)

---

## Prerequisites

| Requirement | Notes |
|---|---|
| **Windows 10 / 11** | Windows Forms app; not cross-platform |
| **.NET 8 SDK** | `dotnet --version` should report 8.x |
| **SQL Server Express** | Default instance name assumed: `localhost\SQLEXPRESS` |
| **SQL Server Management Studio (SSMS)** | Recommended for running the setup scripts |
| **Visual Studio 2022** | Optional — the .NET 8 CLI also works |

## 1. Create & seed the database

Run the three scripts in [`Database/`](../Database) **in order**. They are written to run
top-to-bottom with **no manual steps**, and `01_CreateDatabase.sql` drops and recreates the
database so setup is **repeatable**.

**Option A — SSMS:** open each file, make sure you are connected to your Express instance, and
execute in this order:

```
1. Database/01_CreateDatabase.sql   -- creates the InventoryDB database
2. Database/02_CreateTables.sql     -- 11 tables, indexes, and the two reporting views
3. Database/03_SeedData.sql         -- demo users, catalog, ~3 weeks of sales & expenses
```

**Option B — `sqlcmd`** from a terminal (adjust the instance name if needed):

```bash
sqlcmd -S localhost\SQLEXPRESS -E -i Database/01_CreateDatabase.sql
sqlcmd -S localhost\SQLEXPRESS -E -i Database/02_CreateTables.sql
sqlcmd -S localhost\SQLEXPRESS -E -i Database/03_SeedData.sql
```

> `-E` uses Windows (integrated) authentication, matching the default connection string.

The seed generates historical sales and expenses **relative to the current date**, so the
dashboard always shows plausible "today" figures no matter when you run it.

## 2. Configure the connection string

The app reads its connection string from [`appsettings.json`](../appsettings.json):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InventoryDB;Integrated Security=true;TrustServerCertificate=true;"
}
```

Change **only** if your setup differs:

- **Different instance name** — replace `localhost\SQLEXPRESS` (e.g. `.\SQLEXPRESS`, `(local)`, or a
  named machine\instance).
- **SQL authentication instead of Windows auth** — replace `Integrated Security=true` with
  `User Id=<user>;Password=<pwd>`.
- `TrustServerCertificate=true` avoids a local dev certificate-trust prompt; keep it for local use.

At startup the app **tests the connection** and shows a clear error dialog (and logs it) if the
database is unreachable — so a misconfigured string fails loudly, not silently.

## 3. Build & run

**Visual Studio 2022:** open `InventoryAndSalesManagementSystem.sln`, set
`InventoryAndSalesManagementSystem` as the startup project, press **F5**.

**CLI:**

```bash
dotnet run --project InventoryAndSalesManagementSystem.csproj
```

## 4. Demo credentials

| Role | Username | Password |
|---|---|---|
| Administrator | `admin` | `admin123` |
| Manager | `manager` | `manager123` |
| Inventory Analyst | `analyst` | `analyst123` |
| Cashier | `cashier` | `cashier123` |

Passwords are **BCrypt-hashed** in the seed (work factor 12); the plaintext above is only valid
against the seeded hashes. Administrators and Managers land on the dashboard, an **Inventory Analyst** on the Inventory screen, and a
**Cashier** goes straight to POS. Every screen has a **Logout** button.

## 5. What the seed contains

`03_SeedData.sql` populates a realistic Ghanaian market so no screen looks empty:

- **2 users** — `admin` (System Administrator) and `cashier` (Ama Mensah).
- **6 product categories** — Groceries, Beverages, Fresh Produce, Household, Personal Care, Snacks & Confectionery.
- **7 expense categories** — Rent, Utilities, Salaries, Supplies, Marketing, Maintenance, Other.
- **Five Ghanaian market wholesalers and distributors** as suppliers.
- **~29 products** with realistic Peso cost/selling prices, a few deliberately **below reorder
  level** so the low-stock alert has something to show.
- **~3 weeks of generated Sales / SaleItems** (a mix of Cash and Mobile Money) and **Expenses**,
  all dated relative to today so the dashboard KPIs and trends are alive.

All money values are **Philippine Pesos (₱ / PHP)**.

## 6. How the `AppSettings` table works

The Settings screen stores an editable **store profile** (name / address / phone) in a small
key/value table:

```sql
AppSettings ( SettingKey NVARCHAR(100) PRIMARY KEY, SettingValue NVARCHAR(500) NULL )
```

Two things make it robust:

1. It is declared in `02_CreateTables.sql` for **fresh installs**.
2. `SettingsService` also **creates the table on demand at runtime** if it is missing, so a
   database created before this feature existed keeps working with **no manual migration**.

Reads/writes are simple key lookups (e.g. `StoreName`, `StoreAddress`, `StorePhone`). The currency
/ locale is shown **read-only** because this build is a fixed **Philippine-Peso** deployment.

## 7. Logs

The app logs to **rolling daily files** via Serilog. The path comes from `appsettings.json`:

```json
"Logging": { "File": { "Path": "Logs/app-.log", "RollingInterval": "Day" } }
```

Logs are written next to the running executable (e.g. `bin/Debug/net8.0-windows/Logs/`). Startup,
login success/failure, sale completion/rollback, and swallowed-then-logged service errors all land
here — useful when diagnosing a bad connection string or a failed login.

## 8. Running the tests

```bash
dotnet test
```

This runs the **xUnit** project (`InventoryAndSalesManagementSystem.Tests`) — **71 tests** over the
pure logic (role policy, sale/change math, validators, report calculations, CSV, the KPI mapping
fix, and the checkout connection guard). The tests do **not** require a database.

## 9. Troubleshooting

| Symptom | Likely cause / fix |
|---|---|
| **"Failed to connect to the database"** at startup | SQL Express not running, or wrong instance name. Confirm the service is up and that `Server=...` in `appsettings.json` matches your instance (`localhost\SQLEXPRESS`, `.\SQLEXPRESS`, `(local)`, …). |
| **Login fails with the demo credentials** | The seed script didn't run, or ran against a different database. Re-run `03_SeedData.sql` against `InventoryDB`. |
| **Setup script errors on re-run** | Run them in order; `01_CreateDatabase.sql` drops and recreates the DB, so start from script 1 for a clean slate. |
| **Certificate / SSL trust error** | Keep `TrustServerCertificate=true` in the connection string for local development. |
| **Dashboard shows all ₱0** | The seed wasn't applied, or there are genuinely no sales dated today — the seed dates data relative to *now*, so re-running the seed refreshes "today." |
| **App builds but the test project seems to compile into it** | The main `.csproj` deliberately excludes `InventoryAndSalesManagementSystem.Tests\**`; don't remove those `Remove` items. |

---

*For architecture and the data model, see [`ARCHITECTURE.md`](ARCHITECTURE.md).*
