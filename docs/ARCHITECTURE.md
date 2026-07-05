# System Design & Architecture

**Inventory and Sales Management System** — KNUST Diploma in IT final-year project.

This document is the design centrepiece of the project. It describes the architecture as
**built**, maps it to the actual codebase, presents the data model, explains the role-based
access design and the offline-first rationale, and — most importantly — records the **genuine
engineering problems solved** during development as root-cause → fix → verification narratives.

- [1. Architectural style](#1-architectural-style)
- [2. Layers, mapped to the codebase](#2-layers-mapped-to-the-codebase)
- [3. Composition & runtime flow](#3-composition--runtime-flow)
- [4. Data model](#4-data-model)
- [5. Role-based access control (RBAC)](#5-role-based-access-control-rbac)
- [6. Offline / local-database design rationale](#6-offline--local-database-design-rationale)
- [7. Notable engineering problems solved](#7-notable-engineering-problems-solved)
- [8. Implemented vs. designed-not-implemented](#8-implemented-vs-designed-not-implemented)
- [9. Testing strategy](#9-testing-strategy)

---

## 1. Architectural style

The system is a **three-tier desktop application** with a **Model–View–Presenter (MVP)** pattern
on the presentation tier:

- **Presentation Layer** — Windows Forms screens, split by role (Admin vs. Cashier), with
  presenters mediating between views and services on the core screens.
- **Business Logic Layer** — a set of services (POS, Inventory, Authentication, Expenses,
  Settings, Finance-realtime, audit) plus a `Common` folder of pure, testable helpers (role
  policy, sale/change math, currency formatting, validators, CSV export).
- **Data Access Layer** — **Dapper** micro-ORM over `System.Data.SqlClient`, issuing
  parameterized, hand-written SQL against a single **SQL Server Express** database.

This is the three-tier structure described in the project's Chapter 3 methodology, realised
pragmatically for an offline single-instance prototype: the methodology's separate *transactional*
and *reporting* databases, ETL service, and realtime cache are **designed but not implemented**
(see [§8](#8-implemented-vs-designed-not-implemented)) — the single transactional database with
plain views is sufficient at prototype scale.

### MVP vs. direct-service dialogs (an honest distinction)

Not every screen is a full MVP triad, and the docs should not pretend otherwise:

- **Core screens** — `frmLogin`, `frmAdminDashboard`, `frmInventory`, `frmPOS` — follow
  **View ↔ Presenter ↔ Service**, with a view interface (`ILoginView`, `IPOSView`, …) and a
  presenter (`LoginPresenter`, `POSPresenter`, …).
- **Lighter dialogs** — `frmCategories`, `frmSuppliers`, `frmExpenses`, `frmUsers`, `frmReports`,
  `frmSettings`, `frmProductEditor`, `frmQuickAdd`, `frmAdminAuthorization` — follow a
  **direct-service dialog pattern**: the dialog is constructed with the service(s) and session it
  needs and calls them directly. This keeps small CRUD dialogs simple without ceremony, while the
  busy core screens get the testability and separation MVP buys.

## 2. Layers, mapped to the codebase

The folder layout mirrors the tiers:

```
InventoryAndSalesManagementSystem/
├── Views/            # Presentation: frm*.cs (+ .Designer.cs), Views/Interfaces/*
├── Presenters/       # MVP presenters for the core screens (+ Presenters/Interfaces/*)
├── Services/         # Business logic (+ Services/Interfaces/*)
├── Models/           # Plain data holders (User, Product, Sale, Transaction, Expense, ...)
├── Common/           # Pure, UI-free, unit-tested helpers
├── Database/         # 01_CreateDatabase / 02_CreateTables / 03_SeedData SQL scripts
├── Program.cs        # Composition root: DI container + startup
└── appsettings.json  # Connection string, security, logging config
```

**Key services (Business Logic Layer)**

| Service | Responsibility |
|---|---|
| `AuthenticationService` | BCrypt credential check, lockout, role verification |
| `DataAccessService` | Shared reads (users, connection test) |
| `POSService` | Transactional sales, suspend/resume, refunds, sales reporting |
| `InventoryService` | Product/category/supplier CRUD and stock |
| `ExpenseService` | Expense CRUD |
| `SettingsService` | Store-profile key/value persistence (`AppSettings`) |
| `FinanceRealtimeService` | Dashboard KPIs, alerts, recent activity |
| `AuditService` | Writes `AuditLogs` entries |
| `CurrentUserSession` | Holds the logged-in identity for the session (singleton) |
| `BulkOperationsService` | Bulk import/update helpers |

**Key `Common` helpers (pure, tested)**

`RolePolicy` · `SaleCalculator` · `CurrencyFormatter` · `KpiMapping` · `SuspendedSaleMapper` ·
`ProductValidator` · `ExpenseValidator` · `SalesReportCalculator` · `CsvExporter` ·
`DisabledControlTooltip`.

## 3. Composition & runtime flow

There is a single **composition root** in `Program.cs`. It builds configuration from
`appsettings.json`, configures Serilog (rolling file sink), registers services / presenters /
forms in a `Microsoft.Extensions.DependencyInjection` container, tests the database connection,
and launches `frmLogin`. Services are **singletons** (including `CurrentUserSession`, which is how
identity persists for the whole session); presenters and forms are **transient**.

A representative flow — completing a sale:

```mermaid
sequenceDiagram
    actor Cashier
    participant POS as frmPOS (View)
    participant Pres as POSPresenter
    participant Svc as POSService
    participant Sess as CurrentUserSession
    participant DB as SQL Server Express

    Cashier->>POS: add items, choose payment, click Process Sale
    POS->>Pres: ProcessSale(cart, method, amountReceived)
    Pres->>Sess: read CurrentUser (id, name, role)
    Pres->>Svc: ProcessTransactionAsync(sale, items, cashierId)
    Svc->>DB: OPEN connection, BEGIN TRAN
    Svc->>DB: INSERT Sales + SaleItems, decrement stock
    Svc->>DB: COMMIT
    Svc-->>Pres: saved sale (code, change)
    Pres-->>POS: show change + receipt summary
    Svc->>DB: INSERT AuditLogs ("Sale Completed")
```

## 4. Data model

The transactional database `PharmacyInventoryDB` has eleven tables. Products hang off Categories
and Suppliers; Sales belong to a cashier (a User) and own their SaleItems; Expenses are
categorized and attributed to a User; AuditLogs, BackupHistory, and the `AppSettings` key/value
store round out the system.

```mermaid
erDiagram
    Users ||--o{ Sales : "rings up (CashierID)"
    Users ||--o{ Expenses : "records (RecordedBy)"
    Users ||--o{ AuditLogs : "acts (UserID)"
    Users ||--o{ BackupHistory : "triggers (TriggeredBy)"
    Categories ||--o{ Products : classifies
    Suppliers ||--o{ Products : supplies
    Suppliers ||--o{ Expenses : "billed by"
    Products ||--o{ SaleItems : "sold as"
    Sales ||--o{ SaleItems : contains
    ExpenseCategories ||--o{ Expenses : categorizes

    Users {
        int UserID PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar FullName
        nvarchar Role "Administrator | Cashier"
        bit IsActive
        int FailedLoginAttempts
        datetime2 LastLoginDate
    }
    Categories {
        int CategoryID PK
        nvarchar CategoryName
        bit IsActive
    }
    Suppliers {
        int SupplierID PK
        nvarchar SupplierName
        nvarchar ContactPerson
        nvarchar Phone
    }
    Products {
        int ProductID PK
        nvarchar ProductCode UK
        nvarchar ProductName
        int CategoryID FK
        int SupplierID FK
        decimal CostPrice
        decimal SellingPrice
        int CurrentStock
        int ReorderLevel
        bit IsFlaggedForReview
    }
    Sales {
        int SaleID PK
        nvarchar TransactionCode UK
        datetime2 SaleDate
        int CashierID FK
        decimal TotalAmount
        nvarchar PaymentMethod "Cash | MobileMoney | Card"
        nvarchar MoMoReference
        decimal AmountReceived
        decimal ChangeAmount
        nvarchar Status "Completed | Suspended | Voided | Refunded"
    }
    SaleItems {
        int SaleItemID PK
        int SaleID FK
        int ProductID FK
        int Quantity
        decimal UnitPrice
        decimal LineTotal
    }
    ExpenseCategories {
        int CategoryID PK
        nvarchar CategoryName
    }
    Expenses {
        int ExpenseID PK
        date ExpenseDate
        int CategoryID FK
        nvarchar Description
        decimal Amount
        nvarchar PaymentMethod
        int SupplierID FK
        int RecordedBy FK
    }
    AuditLogs {
        bigint AuditID PK
        int UserID FK
        nvarchar Action
        nvarchar TableName
        datetime2 Timestamp
    }
    BackupHistory {
        int BackupID PK
        datetime2 BackupDate
        nvarchar Status
        int TriggeredBy FK
    }
    AppSettings {
        nvarchar SettingKey PK
        nvarchar SettingValue
    }
```

**Notes on the model**

- **Constraints do real work.** `Sales.PaymentMethod` and `Sales.Status` carry `CHECK`
  constraints; `Users.Role` is constrained to `Administrator | Cashier`; `Products.ProductCode`,
  `Sales.TransactionCode`, and `Users.Username` are `UNIQUE`. Several of these constraints
  surfaced latent bugs once checkout actually started running (see [§7](#7-notable-engineering-problems-solved)).
- **Reporting views.** `vw_TodaysSales` and `vw_TodaysProfit` back the dashboard KPIs. They were
  originally written as *indexed* (materialised) views, but an indexed view cannot reference
  `GETDATE()` or contain sub-queries of this shape, so they are **plain** views — which is exactly
  right for the offline query volume.
- **`AppSettings`** is created by the setup script *and* created-if-missing at runtime by
  `SettingsService`, so databases created before the Settings feature existed keep working without
  a manual migration.
- **`BackupHistory`** exists for the designed (not implemented) backup feature; no rows are
  written yet.

## 5. Role-based access control (RBAC)

There are two roles: **Administrator** and **Cashier**. RBAC is enforced at three levels, chosen
proportionately for an academic prototype rather than as a full permissions framework.

### 5.1 Session model

Identity is captured at login into a single **`CurrentUserSession`** (a DI singleton implementing
`ICurrentUserSession`), set by `LoginPresenter` on a successful authentication and read everywhere
the current user matters. This is deliberate history: before this existed, identity was **lost
after login** — `CashierID` / `CreatedBy` were hard-coded to `1` across the app and the audit log
was never written. Fixing that (flowing the real session into POS, refunds, expenses, audit) was a
foundational correctness step.

### 5.2 Routing

The base routing is by role at login: **Administrator → full dashboard (including POS)**;
**Cashier → POS only**. A cashier never sees the admin dashboard; the dashboard's admin-only
modules are simply not on the cashier's path.

### 5.3 `RolePolicy` — one tested source of truth

Rather than scatter `if (role == "Administrator")` checks, the higher-risk decisions live in one
pure, unit-tested class, `Common/RolePolicy`. Only `"Administrator"` is privileged (compared
case- and whitespace-insensitively); anything else is unprivileged.

| Predicate | Gates | Why |
|---|---|---|
| `CanCreateProduct` | POS **Quick Add** (create product) | Creating inventory is a **management** task, not a till task. A cashier ringing up sales shouldn't be minting catalog entries. |
| `CanDeleteSuspendedSale` | **Delete** a suspended sale | Deleting a held sale **irreversibly discards a record**. Cashiers can still *suspend and resume* their own sales — they just can't destroy them. |
| `CanIssueRefundWithoutAuthorization` | **Refund** at the till | A refund **immediately returns money and restores stock**. An admin may issue one directly; a cashier must have an admin **authenticate at the till** first. |

### 5.4 Enforcement in the UI

- **Quick Add** and **Delete-suspended** are *disabled* (not hidden) for cashiers, with an
  explanatory tooltip — so the capability is visible but clearly gated. WinForms does not raise
  mouse events for disabled controls, so a small helper, `DisabledControlTooltip`, watches the
  *parent's* mouse movement and hit-tests the disabled child to show the tip manually.
- **Refund by a cashier** raises `frmAdminAuthorization`, a small dialog that reuses the existing
  `AuthenticationService` admin-role check; only on a valid admin credential does the refund run,
  and the authorizing admin is recorded on the refund.
- **Suspended-sales visibility** defaults to *role-aware*: a cashier lands on "show only mine";
  an admin sees all held sales.

This is intentionally **light**: it secures the actions that carry real business risk without
pretending to be an enterprise authorization system, which would be over-engineering for the
project's scope.

## 6. Offline / local-database design rationale

The offline-first choice is not incidental — it is the thesis's central argument made concrete.
Chapter 2's comparative analysis found that the capable commercial options either assume stable
internet (Odoo cloud, EasyBill) or cost/complexity a corner shop cannot justify, while Ghana's
target retail environment has **unreliable connectivity**. So:

- **SQL Server Express, local, single-instance.** Free, runs entirely offline, familiar to the
  Windows/.NET stack, and its 10 GB ceiling is far beyond what a single shop's transactional data
  needs. `appsettings.json` points at `localhost\SQLEXPRESS` with Windows (Integrated Security)
  authentication — no server to stand up, no credentials to distribute.
- **No network dependency in the hot path.** POS, inventory, expenses, and reporting all read and
  write the local database; the app is usable with the network cable unplugged, which is the whole
  point for the target user.
- **Security at rest that fits the platform.** Passwords are **BCrypt-hashed (work factor 12)** in
  the `Users` table. Full transparent data encryption (TDE) was intentionally *omitted*: it needs a
  database master key + certificate and is not well-supported on Express, so a setup script that
  tried to `SET ENCRYPTION ON` actually *failed and aborted* on a clean instance. Encryption-at-rest
  is documented as future scope rather than faked. (Note: the implementation's BCrypt hashing is
  **stronger** than the SHA-256 mentioned in one place in the thesis, and matches the
  "bcrypt/argon2" option in the non-functional security requirements.)
- **Injection-resistant access.** All SQL goes through Dapper with **parameterized queries**,
  satisfying the methodology's SQL-injection-prevention requirement.

## 7. Notable engineering problems solved

This is the strongest evidence of engineering judgement in the project. Each item below is a real
bug found during development, diagnosed to root cause, fixed, and verified — not a feature.

### 7.1 Checkout that never worked — a transaction on an unopened connection

- **Symptom.** The development database had *zero* completed sales, and the dashboard was
  permanently empty. Every attempt to check out failed.
- **Root cause.** `POSService`'s four transactional methods (`ProcessTransactionAsync`,
  `SuspendTransactionAsync`, `SubmitRefundRequestAsync`, `DeleteSuspendedTransactionAsync`) called
  `connection.BeginTransaction()` on a `SqlConnection` **that had never been opened** — throwing
  *"the connection is closed"* every single time. It had gone unnoticed precisely because checkout
  had, in effect, never once succeeded, so the empty database looked like "no test data yet"
  rather than "the feature is broken."
- **Fix.** `await connection.OpenAsync()` before `BeginTransaction()` in each method.
- **Secondary bugs this exposed.** Because the code had never actually run, latent constraint
  violations were lurking: the suspend and refund paths never set `PaymentMethod`, which violates
  the `Sales.PaymentMethod NOT NULL + CHECK` constraint. Fixed by setting the appropriate method.
- **Verification.** A throwaway harness drove the *real* `POSService` against the live database,
  confirmed a real sale row, a correctly computed change of ₵6.20, and an `AuditLogs` entry — then
  the database was restored to baseline.

### 7.2 A suspended-sales list corrupted by a Dapper multi-mapping bug

- **Symptom.** Resuming a suspended sale showed duplicated rows, each reading "0 items" with a
  blank cashier — even though the underlying data was intact (a real held sale had 7 items and a
  valid cashier persisted correctly).
- **Root cause.** The read query, `GetSuspendedTransactionsAsync`, did a flat
  `LEFT JOIN SaleItems` and mapped **one `Transaction` per item row**. A 7-line held sale therefore
  materialised as seven broken "transactions." This was a **read-path** defect; the write path was
  never at fault — a classic case of blaming the wrong layer until the data is inspected directly.
- **Fix.** Split into a **header query** (with a `Users` join for the cashier name) and a separate
  **item query**, then re-associate them in a new pure helper, `Common/SuspendedSaleMapper`
  (`AttachItems`), which is unit-tested. Separately, `ResumeTransactionAsync` was changed from
  returning `bool` to returning the held `Transaction?` **and deleting the draft** — the old code
  had flipped the suspended sale's status straight to `Completed`, inventing a **phantom sale** with
  no payment and no stock movement.
- **Verification.** An end-to-end integration test drove the real service against a genuine held
  sale, confirmed the items and cashier re-attached correctly, then was removed and the database
  cleaned.

### 7.3 A refund screen that claimed "awaiting approval" while executing unrestricted

- **Symptom.** A cashier could complete a refund and be shown *"your refund is awaiting admin
  approval."*
- **Root cause.** Two problems in one screen. First, the message was **fiction**:
  `SubmitRefundRequestAsync` **executed the refund immediately** — inserting a `Refunded` sale and
  adding stock back — with no approval step anywhere. Second, there was **no authorization gate at
  all**, so a cashier could unilaterally return money.
- **Fix.** The message was corrected to reflect what actually happens, and a genuine gate was
  added: a cashier-initiated refund now raises `frmAdminAuthorization` and requires an
  **administrator to authenticate at the till** (reusing the existing admin-role check in
  `AuthenticationService`) before the refund runs. The authorizing administrator is recorded in the
  refund notes. An administrator can still refund directly. The rule lives in
  `RolePolicy.CanIssueRefundWithoutAuthorization`.
- **Verification.** Logic verified by unit tests over `RolePolicy` plus wiring confirmation on the
  real forms (Quick Add / Delete disabled for cashier, enabled for admin).

### 7.4 A correct value the screen still drew wrong — DPI/scaling truncation

- **Symptom.** The POS "Change" amount appeared blank or truncated. QA reported it *twice*, and a
  first fix to the event wiring did not resolve it.
- **Root cause.** The event wiring and logic were **correct** — the change label *was* being set to
  the right string, e.g. `"Change: ₵29.20"`. The defect was purely visual: `lblChange` was a
  **fixed-width (118 px) label that clipped its own text**, and font/DPI scaling made it worse,
  drawing only `"Change: ₵29.2"` or less. The screenshot looked broken while the code was right.
- **Fix.** `AutoSize = true` on `lblChange` (and the identically-clipped `lblAmountReceived`), plus
  a small reposition so the full value renders at any scaling; `UpdateCartSummary` also refreshes
  the change display when the total changes after an amount has been entered.
- **Verification.** A throwaway probe instantiated the **real** form with stub dependencies, drove
  the controls via reflection, and used `DrawToBitmap` to capture the **actual rendered pixels**
  before and after — proving the handler set the full string while the old label physically clipped
  it. The reusable lesson: *for "logic is right but the UI is wrong" WinForms bugs, capture the
  rendered pixels; a fixed-size `Label` silently clips and DPI scaling amplifies it.*

### 7.5 A product-code collision under same-second creates

- **Symptom.** Creating a product by **Duplicate immediately after Add** (or a rapid
  Save-&-New) sometimes silently refused to save the second product.
- **Root cause.** `GenerateProductCode()` used **second precision** (`PRD-{yyyyMMddHHmmss}`). Two
  creates within the same second produced the **same code**, colliding on the
  `Products.ProductCode UNIQUE` constraint; the second insert threw and the save was quietly lost.
- **Fix.** Move to millisecond precision plus a random suffix
  (`PRD-{yyyyMMddHHmmssfff}{random}`), making same-moment collisions effectively impossible.
- **Verification.** The real product editor was driven against the live `InventoryService` across
  repeated deterministic runs (Add / Edit / Duplicate all persisting, validation blocking
  incomplete input), then test rows were removed.
- **Tracked follow-up.** The POS `frmQuickAdd` still generates codes with second precision
  (`QA-{yyyyMMdd-HHmmss}`) and carries the same latent risk; it is recorded as a known issue in
  `docs/ROADMAP.md` for a later pass.

### 7.6 The KPI zero-display bug — and the exception swallow that hid it

- **Symptom.** Every dashboard KPI card read ₵0 even though the seeded sales data was correct and
  the raw view SQL returned real figures.
- **Root cause.** `vw_TodaysSales.TransactionCount` is `COUNT_BIG(*)` → SQL `bigint` → a boxed
  `long`. Assigning it into `KpiData.TransactionsToday` (an `int`) through Dapper's `dynamic`
  threw a `RuntimeBinderException` — and a **catch block that only wrote to the console** swallowed
  it, returning an all-zero `KpiData`. The real defect was hidden by silent exception handling.
- **Fix.** A pure, tested `Common/KpiMapping.ToTransactionCount(object?)` (null/`DBNull` → 0, else
  `Convert.ToInt32`) does the narrowing safely. Just as important, the three console-only catches in
  `FinanceRealtimeService` (KPIs, alerts, activity) were changed to **log the exception via
  Serilog** instead of swallowing it, so a future failure of this kind is visible rather than
  masquerading as "zero."
- **Verification.** A unit test reproduces that the boxed-`long`→`int` cast via `dynamic` throws
  while the helper does not; the seeded view was confirmed to return real ₵ figures.

## 8. Implemented vs. designed-not-implemented

The project is an **honestly-scoped prototype**: a coherent, working core, with oversized modules
documented as future work rather than half-built. This matrix reconciles the original design (nine
modules in the thesis) with what actually ships.

### Implemented

| Capability | State | Notes |
|---|---|---|
| Login + roles (BCrypt, lockout) | ✅ Working | Real DB auth, session identity |
| RBAC (routing + `RolePolicy` gates) | ✅ Working | Admin/Cashier; Quick Add / Delete / Refund gated |
| POS (cart, payments, change, suspend/resume, refund) | ✅ Working | Cash / MoMo / Card; records true cashier & amounts |
| Inventory (grid, search, Add/Edit/Duplicate, CSV) | ✅ Working | Real product editor with validation |
| Categories / Suppliers CRUD | ✅ Working | Dedicated dialogs |
| Expenses CRUD | ✅ Working | Categorized, ₵ totals, attributed to user |
| Reports (sales history + line items + CSV) | ✅ Working | Date-range, master–detail, live summary |
| Users (read-only list) | ✅ Working | No password material exposed |
| Settings (store profile) | ✅ Working | Stored `AppSettings`; fixed ₵ locale |
| Dashboard KPIs / alerts / activity | ✅ Working | Real data + day-over-day trends |
| Audit logging + Serilog file logs | ✅ Working | Key actions recorded |

### Designed, not implemented (documented future work)

| Capability | Status | Rationale |
|---|---|---|
| Barcode **hardware** scanning | Designed | Manual name / code search covers the workflow; printing shows an honest message |
| ETL pipeline + separate reporting DB (ReadDB) | Designed | Single transactional DB + plain views suffice at prototype scale |
| Real-time indexed-view cache | Designed | Plain views are fast enough offline |
| Encrypted backup / restore | Designed | Not surfaced in UI (no dead-end); manual `.bak` is the path |
| Full user management (create / reset password) | Out of scope | Users screen intentionally read-only |
| Business valuation + standalone P&L module | Designed | Net-profit KPI shown; full valuation is future scope |
| Advanced search / pagination / batch-expiry | Designed | Honest "coming soon"; grid loads in full at prototype scale |
| Excel / PDF export | Partial | **CSV delivered**; Excel/PDF fall back to CSV honestly |
| Twi/English bilingual UI, receipt printing | Designed | English UI shipped; bilingual + printing future scope |

See `docs/ROADMAP.md` §6–§7 for the full phase-by-phase decision record.

## 9. Testing strategy

The suite is **targeted, not comprehensive** — a philosophy applied consistently across the
project. WinForms UI plumbing and database integration are hard to unit-test meaningfully (the seed
dates relative to "today," and the GUI can't be driven headlessly), so those were verified instead
via **throwaway harnesses that drove the real forms/services against a live database and were then
deleted** (with the database restored). What *is* unit-tested is the **pure logic that is easy to
get wrong and cheap to pin down** — the layer where correctness actually lives.

**71 tests** across ten files (xUnit, `net8.0-windows`):

| Test file | Covers |
|---|---|
| `RolePolicyTests` | Admin-only gating for Quick Add / Delete / Refund; case/whitespace handling |
| `SaleCalculatorTests` | Subtotal / total / change arithmetic |
| `KpiMappingTests` | The `bigint`→`int` narrowing fix (incl. the repro that `dynamic` throws) |
| `SuspendedSaleMapperTests` | Re-associating held-sale headers with their line items |
| `ProductValidatorTests` | Product editor validation rules (14 cases) |
| `ExpenseValidatorTests` | Expense validation rules |
| `SalesReportCalculatorTests` | Report date-window filtering + summary totals |
| `CsvExporterTests` | RFC-4180 CSV escaping/formatting |
| `DisabledControlTooltipTests` | Pure hit-test for the disabled-control tooltip |
| `PosConnectionFixTests` | Guards the "open before BeginTransaction" checkout fix |

Run with `dotnet test`.

---

*For the narrative history of how the system reached this state — every phase, decision, and
verification — see [`docs/ROADMAP.md`](ROADMAP.md).*
