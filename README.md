<p align="center"><img src="Assets/logo.png" alt="Closewise - Sales Management" width="320"></p>

# Closewise - Sales Management System

> An offline, role-based Point-of-Sale, inventory, and finance desktop application for Ghanaian SME retail — built with C#, WinForms, and SQL Server Express.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Language](https://img.shields.io/badge/language-C%23-239120)
![Database](https://img.shields.io/badge/database-SQL%20Server%20Express-CC2927)
![Tests](https://img.shields.io/badge/tests-113%20passing-brightgreen)
![License](https://img.shields.io/badge/license-All%20Rights%20Reserved-lightgrey)

**KNUST — Diploma in Information Technology · Final-Year Project (Distinction).**
A working prototype of an offline desktop system that lets a small market, supermarket or retail shop
log in by role, ring up sales (cash / Mobile Money / card), track stock, record expenses,
and read back real financial figures — all without an internet connection.

---

## Table of contents

- [Problem & research context](#problem--research-context)
- [Objectives](#objectives-stated-aims)
- [Features implemented](#features-implemented)
- [Screenshots](#screenshots)
- [Designed, not implemented (honest scope)](#designed-not-implemented-honest-scope)
- [Tech stack](#tech-stack)
- [Architecture overview](#architecture-overview)
- [Engineering highlights](#engineering-highlights)
- [Build & run](#build--run)
- [Testing](#testing)
- [Team & credits](#team--credits)
- [License](#license)

---

## Problem & research context

Small and medium enterprises (SMEs) are the backbone of Ghana's economy — by the figures
cited in this project's research, they contribute roughly **70% of GDP and make up ~92% of
businesses** (Ministry of Finance, 2024). Yet in retail hubs like Kumasi, Tamale, and Accra,
a great many shops still run on **manual, paper record-keeping**; one study found **over 75%
of small-scale businesses keep no proper accounting records** (Dawuda & Azeko, 2015). The
result is familiar: stock-outs, transcription errors, slow checkout, and finances that are
impossible to reason about at the end of a day.

The project's **Chapter 2 comparative analysis** looked at three representative systems and
found a consistent gap for the Ghanaian SME that is moving off paper:

| System | Strengths | Gaps for a Ghanaian SME |
|---|---|---|
| **TallyPrime** | Mature, offline, strong financial reporting, non-technical friendly | No barcode integration; limited role-based access; no Mobile Money |
| **EasyBill** (local) | Multi-branch, Mobile Money, real-time reports | No confirmed offline mode; basic financial reporting; no batch management |
| **Odoo Inventory** | Barcode, role-based security, comprehensive modules | High cost, complex, internet-dependent, resource-heavy for a small shop |

The conclusion that motivates this system: an SME graduating from paper needs something
**low-cost, genuinely offline-first, role-secure, and Ghana-aware** (Peso formatting, Mobile
Money as a first-class payment method) — a niche that the mature commercial options either
miss or over-serve at a price and complexity a small market stall cannot justify. The
**Chapter 3 methodology** frames the answer as a **three-tier** desktop application (WinForms
presentation → business-logic services → local SQL Server database), built incrementally with
user-centred design.

> The full research — Chapter 2 (Review of Related Systems), Chapter 3 (Methodology), and the
> project proposal — is the team's own scholarly work. See the note under
> [Team & credits](#team--credits) about how these documents are handled in this public repo.

## Objectives (stated aims)

These are the project's **stated aims**, drawn from the proposal. They describe what the system
set out to do — **not** measured outcomes:

- Build a **new offline desktop** Sales Management System from scratch in C# and
  SQL Server for shops moving off manual/semi-digital record-keeping.
- **Reduce transaction errors by ~30%** and **transaction time by ~50%** versus manual methods
  *(target figures from the proposal, not benchmarked results)*.
- Provide **real-time financial visibility** — revenue, expenses, and profit at a glance.
- Provide **secure, role-based access control** (Administrator vs. Cashier).
- Record **Mobile Money** payments separately from cash, reflecting Ghanaian retail reality.
- Run **offline on low-cost hardware**, with **Philippine Peso (₱ / PHP)** as the native currency.

## Features implemented

Everything in this section is **built and working** against the seeded database:

- **Authentication & sessions** — real database login with **BCrypt-hashed** passwords
  (work factor 12), role radio selection, input validation, and failed-attempt lockout. The
  logged-in user's identity and role flow through the app for the rest of the session.
- **Role-based access control** — Administrator gets the full dashboard (including POS);
  Cashier logs straight into POS. A small, unit-tested `RolePolicy` gates the handful of
  higher-risk actions (see [Engineering highlights](#engineering-highlights)).
- **Point of Sale (POS)** — product search, cart management, live totals and **change
  calculation**, **Cash / Mobile Money / Card** payment with a MoMo reference field,
  **suspend & resume** sales, and **refunds** (which return money and restore stock). Every
  completed sale records the true cashier, method, amounts, and change.
- **Inventory** — full-width product grid with search/filter, a read-only **Product Details**
  card, and a real **Add / Edit / Duplicate** product editor (with validation). CSV export of
  the grid.
- **Categories & Suppliers** — full CRUD via dedicated dialogs.
- **Expenses** — CRUD over categorized expenses (rent, utilities, salaries, …) with Peso totals,
  recorded against the logged-in user.
- **Reports** — a date-range **Sales report** with a master–detail line-item drill-down, a live
  summary (transaction count + revenue), and **CSV export**. This is also the completed-sale
  history view.
- **Users** — a read-only listing (name, role, status, last login) that deliberately exposes
  **no** password material.
- **Settings** — a genuinely stored, admin-editable **store profile** (name / address / phone),
  with the fixed Philippine-Peso locale shown read-only.
- **Admin dashboard** — KPIs (today's sales, transactions, low-stock count, net profit) computed
  from real data, day-over-day trend chips, a live low-stock alert list, and a recent-activity
  feed sourced from the audit log.
- **Auditing & logging** — key actions write to an `AuditLogs` table; the app logs to rolling
  files via **Serilog**.

### Screenshots

> Screenshots live in [`docs/images/`](docs/images/). Add the captures below to complete this
> section (see [`docs/images/README.md`](docs/images/README.md) for the suggested shot list).

| Login | Admin Dashboard |
|---|---|
| ![Login screen](docs/images/login.png) | ![Admin dashboard](docs/images/dashboard.png) |

| Point of Sale | Inventory |
|---|---|
| ![POS screen](docs/images/pos.png) | ![Inventory screen](docs/images/inventory.png) |

| Reports (sales history) | Expenses |
|---|---|
| ![Reports screen](docs/images/reports.png) | ![Expenses screen](docs/images/expenses.png) |

## Designed, not implemented (honest scope)

This is an **academic prototype, honestly scoped**. Several modules from the original design were
deliberately **documented as future work rather than half-built**, so that nothing in the UI is a
dead end. Each item below is either an honest "coming soon" message in the app or simply not
surfaced:

| Area | Status | Notes |
|---|---|---|
| **Barcode hardware scanning** | Designed, not implemented | Manual name / transaction-code search works everywhere a scanner would; barcode *printing* shows an honest message. |
| **ETL pipeline + separate reporting DB** | Designed, not implemented | Plain SQL queries and views are used directly at prototype scale. |
| **Real-time indexed-view cache** | Designed, not implemented | Plain (non-indexed) views suffice for the offline query volume. |
| **Encrypted backup / restore** | Designed, not implemented | No dead-end surfaced in the UI; local SQL `.bak` is the manual path. |
| **Full user management** (create user / reset password) | Out of scope by design | The Users screen is intentionally read-only. |
| **Business valuation & standalone P&L module** | Designed, not implemented | Net-profit KPI is shown on the dashboard; full valuation is future scope. |
| **Advanced product search, pagination, batch/expiry management** | Designed, not implemented | Honest "coming soon" messages; the grid loads in full at prototype scale. |
| **Excel / PDF report export** | Partial | **CSV export is delivered**; Excel/PDF fall back to CSV honestly. |

The full implemented-vs-designed matrix is in [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

## Tech stack

| Layer | Technology | Notes |
|---|---|---|
| Language / runtime | **C# on .NET 8** (`net8.0-windows`) | Nullable reference types + implicit usings enabled |
| UI | **Windows Forms** | MVP pattern on the core screens |
| Data access | **Dapper 2.1.35** over **System.Data.SqlClient** | Parameterized queries; hand-written SQL |
| Database | **SQL Server Express** | Offline, single-instance; DB `InventoryDB` |
| Security | **BCrypt.Net-Next 4.0.3** | Password hashing, work factor 12 |
| DI / config | **Microsoft.Extensions.DependencyInjection / Configuration(.Json) 8.0** | Composition root in `Program.cs`; `appsettings.json` |
| Logging | **Serilog 3.1.1** + **Serilog.Sinks.File** | Rolling daily log files |
| Testing | **xUnit** (`net8.0-windows`) | 71 unit tests over the pure logic |
| Tooling | **Visual Studio 2022** | Solution: `InventoryAndSalesManagementSystem.sln` |

## Architecture overview

The system follows a **three-tier / MVP** design. The four core screens (Login, Admin Dashboard,
Inventory, POS) use a **View ↔ Presenter ↔ Service** triad; the lighter dialogs (Categories,
Suppliers, Expenses, Users, Reports, Settings, Product Editor) talk to their service directly.
All database access is funneled through the service layer, which uses **Dapper** against
**SQL Server Express**.

```mermaid
flowchart TD
    subgraph Presentation["Presentation Layer — WinForms"]
        V["Views (frm*.cs)"]
        P["Presenters"]
    end
    subgraph Business["Business Logic Layer"]
        S["Services (POS, Inventory, Auth,<br/>Expenses, Settings, FinanceRealtime, ...)"]
        C["Common (RolePolicy, SaleCalculator,<br/>CurrencyFormatter, validators, CSV)"]
    end
    subgraph Data["Data Access Layer"]
        D["Dapper + SqlClient"]
        DB[("SQL Server Express<br/>InventoryDB")]
    end

    V <-->|events / view interface| P
    P --> S
    V -.->|lighter dialogs call services directly| S
    S --> C
    S --> D
    D --> DB
```

The folder layout mirrors the tiers: `Views/`, `Presenters/`, `Services/` (+ `Interfaces/`),
`Models/`, `Common/`, and `Database/`. Full detail — including the ER diagram, RBAC design, and
root-cause write-ups of the notable bugs solved — is in **[`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md)**.

## Engineering highlights

This project's strongest story is not its feature list — it's the set of **genuine bugs found
and fixed through root-cause analysis** during development. Four of the best, as short
before/after narratives (the full write-ups are in [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md)):

### 1. Checkout that never worked — a transaction on an unopened connection

**Symptom:** the database had *zero* real sales; every checkout failed.
**Root cause:** `POSService` called `connection.BeginTransaction()` on a `SqlConnection` that was
never opened, so every sale (and suspend, and refund) threw *"the connection is closed"* — a
failure that had gone unnoticed because the checkout path had, in effect, never once succeeded.
**Fix:** `await connection.OpenAsync()` before `BeginTransaction()`. Verified end-to-end by
driving the real service against a live database, confirming the sale row, computed change, and
audit entry, then restoring the database.

### 2. A suspended-sales list corrupted by a Dapper multi-mapping bug

**Symptom:** resuming a held sale showed duplicated rows, each reading "0 items" with a blank
cashier — even though the data in the database was perfectly intact.
**Root cause:** the read query did a flat `LEFT JOIN` of sales to their items and mapped **one
transaction per item row**, so a 7-line held sale became seven broken "transactions." The write
side was never at fault.
**Fix:** split into a header query (with the cashier join) and a separate item query, then
re-associate them in a small **pure, unit-tested** mapper. `Resume` now returns the real held
sale *and deletes the draft* (the old code silently flipped it to "Completed," inventing a
phantom sale with no payment).

### 3. A refund screen that claimed "awaiting approval" while executing unrestricted

**Symptom:** a cashier could issue a refund that popped *"your refund is awaiting admin
approval"* — reassuring, and false.
**Root cause:** the refund method **executed immediately** (returned money, restored stock) with
no authorization gate at all; the "awaiting approval" message was fiction.
**Fix:** the honest message now reflects reality, and a cashier-initiated refund requires an
**administrator to authenticate at the till** before it runs (a small authorization dialog that
reuses the existing admin-role check). The authorizing admin is recorded on the refund.

### 4. A correct value that the screen still drew wrong — DPI/scaling truncation

**Symptom:** the POS "Change" amount looked blank or truncated, reported twice by QA even after
the event wiring was confirmed correct.
**Root cause:** the logic *was* right — the label was being set to the correct `"Change: ₱29.20"`.
The defect was purely visual: `lblChange` was a **fixed-width label that clipped its own text**,
and font/DPI scaling made it worse (drawing only `"Change: ₱29.2"` or less).
**Fix:** `AutoSize = true` on the affected labels so the full value renders at any scaling. The
lesson — *for "logic is right but the UI is wrong" WinForms bugs, capture the actual rendered
pixels* — was proven by rendering the real control to a bitmap before and after.

## Build & run

**Prerequisites**

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- **SQL Server Express** (with SQL Server Management Studio recommended)
- Visual Studio 2022 (or the .NET 8 CLI)

**1. Create and seed the database.** Run the three scripts in `Database/` **in order** against
your SQL Server Express instance (via SSMS or `sqlcmd`):

```
Database/01_CreateDatabase.sql   -- creates InventoryDB
Database/02_CreateTables.sql     -- tables, indexes, views
Database/03_SeedData.sql         -- demo users, catalog, ~3 weeks of sales & expenses
```

**2. Check the connection string** in [`appsettings.json`](appsettings.json). The default targets
a local Express instance with Windows authentication:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InventoryDB;Integrated Security=true;TrustServerCertificate=true;"
```

**3. Build and run** — open `InventoryAndSalesManagementSystem.sln` in Visual Studio 2022 and press
**F5**, or from the CLI:

```bash
dotnet run --project InventoryAndSalesManagementSystem.csproj
```

**Demo credentials** (from the seed):

| Role | Username | Password |
|---|---|---|
| Administrator | `admin` | `admin123` |
| Cashier | `cashier` | `cashier123` |

A more detailed setup guide — troubleshooting, how the `AppSettings` table works, and what the
seed contains — is in **[`docs/SETUP.md`](docs/SETUP.md)**.

## Testing

The solution ships an **xUnit** test project (`InventoryAndSalesManagementSystem.Tests`) with
**71 passing tests**. The philosophy is **targeted, not exhaustive**: the tests concentrate on the
**pure logic** that is easy to get wrong and cheap to verify — role policy, sale/change
calculation, the suspended-sale mapper, product and expense validation, the sales-report
date-window and summary math, CSV formatting, and the KPI type-mapping fix — rather than trying
to unit-test WinForms plumbing. Run them with:

```bash
dotnet test
```

## Team & credits

- **Albert Owusu** — developer; owner of the system design, architecture, and research.
- **Samuel Opoku Kontoh** — co-developer; co-author of the research.
- **Supervisor:** Prof. Frimpong Twum.

**Honest note on authorship.** The **system design, architecture, and research** (the thesis
chapters and proposal) are the team's own scholarly work and are the intellectual centrepiece of
this project. The **application code was largely AI-assisted** (developed with Cursor); a
deliberate goal of the later project phases was to make that code clean, coherent, correct, and
fully understood — the genuine bugs surfaced and fixed along the way (see
[Engineering highlights](#engineering-highlights)) are documented as the real engineering record.

> **A note on the research documents:** the full thesis chapters are **co-authored** with Samuel
> Opoku Kontoh. Their inclusion in this public repository is a shared decision; the research
> context above is summarized from them, and the full documents are handled per the authors' joint
> agreement.

## License

**All rights reserved — evaluation only.** This project is published for academic assessment and
portfolio demonstration. You may view, clone, and read it for personal, non-commercial evaluation;
all other uses require the authors' written permission. See [`LICENSE`](LICENSE) for the full terms.

---

## Roles, access and new workflow rules

There is **no public sign-up**. Only an Administrator can add users (Users screen), assign a role,
deactivate/unlock accounts and reset passwords. Everyone signs in with just a username and password;
their role decides what opens.

| Role | Opens to | Can use |
|---|---|---|
| Administrator | Dashboard | Everything, incl. Users and Settings |
| Manager | Dashboard | POS, Inventory, Reports, Expenses, Audit Report; **approves refunds** |
| Inventory Analyst | Inventory | Inventory, stock in / write-offs, Reports, Audit Report |
| Cashier | POS | Point of Sale only (refunds need a Manager's login) |

Seeded accounts (change these passwords from **Users → Reset password** before real use):
`admin/admin123`, `manager/manager123`, `analyst/analyst123`, `cashier/cashier123`.

- **Inventory** — Unit of Measure is a dropdown (Bottle, Sachet, Tablet, …); categories can be added
  from the product editor ("+ New"); placeholder names like "test" / "Product 1" are rejected.
  *Stock In / Write-off* records every stock change.
- **POS & receipt** — Senior Citizen / PWD discount (20%) requires the customer's ID number, which is
  stored with the sale and printed on the receipt. After each sale a receipt window shows with
  Print / Copy / Close (buttons are in their own footer, never over the receipt). Past receipts can be
  opened from Reports.
- **Returns** — a reason dropdown (Damaged, Expired, Wrong item, …) is required and every refund needs
  Manager approval (a Manager issuing it is recorded as the approver). Damaged/Expired returns are
  **not** put back into sellable stock.
- **Audit Report** — stock history (stock in, sales, refund restocks, damaged/expired, adjustments) with
  user and balance, plus the activity log; filter by date/month, type, search; export CSV.
- **Reports** — Date / Month filter; Top Products can be ranked by **sales amount** or by **quantity
  sold** (the basis is stated on screen). Only completed sales count; refunds are shown separately.

Existing databases are upgraded automatically at startup (new roles, discount/refund columns,
`StockMovements` table); no manual migration is needed.
