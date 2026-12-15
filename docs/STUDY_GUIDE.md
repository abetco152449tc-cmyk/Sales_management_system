# Presentation Study Guide

## 1. The 30-second pitch
An **offline** Sales / Inventory management desktop app for small shops (Ghana, unreliable internet).
C# / .NET 8 **Windows Forms**, **SQL Server Express** (local), **Dapper** for data access,
**BCrypt** password hashing, **Serilog** logging, **xUnit** tests (136 passing).

## 2. Architecture in one picture
```
View (frm*.cs)  ->  Presenter (core screens)  ->  Service (business logic)  ->  Dapper + SQL Server
   Windows Forms        POSPresenter, etc.         POSService, InventoryService      InventoryDB
```
- **Three-tier + MVP.** Core screens (Login, Dashboard, Inventory, POS) use View <-> Presenter <-> Service.
  Small dialogs (Users, Reports, Categories...) call services directly.
- **Program.cs** = composition root. Dependency Injection: services are *singletons*, forms/presenters *transient*.
- **Common/** = pure helpers with no UI (RolePolicy, SaleCalculator, CsvExporter...). Easy to unit test.
- **Why MVP?** The view is dumb, so logic can be tested without opening a window.
- **Why Dapper?** Fast, simple, hand-written parameterized SQL (blocks SQL injection).
- **Why offline / SQL Express?** Free, local, works with the network cable unplugged.

## 3. Roles (4) - know this table
| Role | Can do |
|---|---|
| Administrator | Everything; the ONLY one who adds users, assigns roles, changes settings |
| Manager | Dashboard, POS, Inventory, Reports, Expenses, Audit; approves refunds |
| Inventory Analyst | Inventory, stock in / write-offs, Reports, Audit. No POS |
| Cashier | POS only; refunds need a Manager/Admin to type their credentials |

All rules live in `Common/RolePolicy.cs` (one tested place, not scattered `if`s).

## 4. Database
Tables: Users, Categories, Suppliers, Products, Sales, SaleItems, Expenses, ExpenseCategories,
AuditLogs, BackupHistory, AppSettings. Stock history is in the stock-movement table used by the Audit Report.
- Products -> Category + Supplier (foreign keys). Sales -> SaleItems (one sale, many lines).
- UNIQUE: ProductCode, TransactionCode, Username. CHECK constraints on payment method and status.
- Passwords: BCrypt work factor 12. Account locks after 3 failed logins (admin can Unlock).
- Scripts run in order: `01_CreateDatabase`, `02_CreateTables`, `03_SeedData`.

## 5. Demo script (about 5 minutes) - rehearse this
1. Log in as `admin` / `admin123` -> dashboard KPIs.
2. Inventory: add a product, then Stock In / Write-off (frmStockAdjust).
3. Users (admin only): add a user, change role, reset password, deactivate.
4. Log out, log in as `cashier` / `cashier123` -> POS only. Ring up a sale, show change + receipt.
5. As cashier, request a refund -> manager approval dialog appears -> approve with admin login.
6. Back as admin: Reports (Sales + Top Products, Export CSV) and Audit Report (shows the stock movement + who did it).

Run the app once tonight, start to finish, on the machine you will present on. Check SQL Server Express is running.

## 6. Questions the teacher will probably ask
- **Why can't a cashier refund alone?** A refund returns money and restores stock immediately, so it needs approval.
- **How do you stop SQL injection?** Dapper parameterized queries only.
- **How are passwords stored?** BCrypt hash, never plain text.
- **What if two things must succeed together?** The sale is saved in one SQL *transaction* (sale, items, stock decrease commit or roll back together).
- **How do you know it works?** 136 unit tests over the pure logic (roles, sale math, validators, CSV, scanning...).
- **What is NOT done?** Separate reporting database / ETL, backups (table exists, feature not built), disk encryption. Say so honestly; the docs call these "designed, not implemented".
- **Drag-and-drop forms?** Every form now has a `.Designer.cs`, so it is editable in the Visual Studio designer.

## 7. Real bugs you solved (great to mention)
Full write-ups are in `docs/ARCHITECTURE.md` section 7. One line each:
1. Checkout never worked: transaction began on an unopened connection. Fix: `OpenAsync()` first.
2. Suspended sales showed duplicates: a join mapped one sale per item row. Fix: separate header/item queries.
3. Refund said "awaiting approval" but ran instantly. Fix: real approval gate.
4. "Change" label clipped by a fixed-width label + DPI scaling. Fix: AutoSize.
5. Product code collision on rapid creates (second-precision timestamp). Fix: milliseconds + random suffix.
6. Dashboard KPIs showed 0: `bigint` -> `int` mapping threw, and a catch block hid it. Fix: safe converter + log exceptions.

## 8. Debugging checklist (if something breaks during the demo)
| Problem | Check |
|---|---|
| App won't start / "cannot connect" | SQL Server Express service running? Connection string in `appsettings.json` (`localhost\SQLEXPRESS`) |
| Login fails with demo account | Seed script not run, or run against a different database. Re-run `03_SeedData.sql` |
| Account locked | Log in as admin -> Users -> Unlock |
| Something silently does nothing | Read the newest file in `Logs/` (Serilog). Errors are logged there |
| Designer shows an error page | Build first (Ctrl+Shift+B), then reopen the form |
| Build errors | `dotnet build` in the project folder and read the first error only |

## 9. Known loose ends (be ready, don't hide them)
- `docs/ARCHITECTURE.md` section 5 still says **two roles**; the code has **four**. Update before presenting or just mention it.
- The data-model section says Users role is `Administrator | Cashier`; same story.
- `frmQuickAdd` still builds product codes with second precision (same collision risk as bug 5).
- Build warnings (harmless): unused `btnBulkExport`, `px`, two unused POS events, one unreachable-code line in `frmLogin.cs`.
