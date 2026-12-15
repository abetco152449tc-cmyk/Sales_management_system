-- 02_CreateTables.sql
USE InventoryDB;
GO

-- =============================================
-- Table: Users (UAC Module)
-- =============================================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    PasswordSalt NVARCHAR(128) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN ('Administrator', 'Manager', 'Inventory Analyst', 'Cashier')),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    IsActive BIT DEFAULT 1,
    FailedLoginAttempts INT DEFAULT 0,
    LastLoginDate DATETIME2,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    CreatedBy INT,
    ModifiedDate DATETIME2,
    ModifiedBy INT
);
GO

-- Index for fast username lookup
CREATE NONCLUSTERED INDEX IX_Users_Username ON Users(Username);
GO

-- =============================================
-- Table: Categories
-- =============================================
CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- =============================================
-- Table: Suppliers
-- =============================================
CREATE TABLE Suppliers (
    SupplierID INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(200) NOT NULL,
    ContactPerson NVARCHAR(100),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- =============================================
-- Table: Products (Inventory Module)
-- =============================================
CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductCode NVARCHAR(50) UNIQUE NOT NULL,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    SupplierID INT FOREIGN KEY REFERENCES Suppliers(SupplierID),
    CostPrice DECIMAL(18,2) NOT NULL,
    SellingPrice DECIMAL(18,2) NOT NULL,
    CurrentStock INT DEFAULT 0,
    ReorderLevel INT DEFAULT 0,
    MaxStockLevel INT,
    UnitOfMeasure NVARCHAR(20),
    Barcode NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    IsFlaggedForReview BIT DEFAULT 0,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    CreatedBy INT,
    ModifiedDate DATETIME2,
    ModifiedBy INT
);
GO

-- Indexes for fast product lookup
CREATE NONCLUSTERED INDEX IX_Products_Barcode ON Products(Barcode);
CREATE NONCLUSTERED INDEX IX_Products_ProductCode ON Products(ProductCode);
CREATE NONCLUSTERED INDEX IX_Products_ProductName ON Products(ProductName);
GO

-- =============================================
-- Table: Sales (POS Module)
-- =============================================
CREATE TABLE Sales (
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    TransactionCode NVARCHAR(50) UNIQUE NOT NULL,
    SaleDate DATETIME2 DEFAULT GETDATE(),
    CashierID INT FOREIGN KEY REFERENCES Users(UserID),
    SubTotal DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(20) NOT NULL CHECK (PaymentMethod IN ('Cash', 'MobileMoney', 'Card')),
    MoMoReference NVARCHAR(100),
    AmountReceived DECIMAL(18,2),
    ChangeAmount DECIMAL(18,2),
    Status NVARCHAR(20) DEFAULT 'Completed' CHECK (Status IN ('Completed', 'Suspended', 'Voided', 'Refunded')),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    DiscountType NVARCHAR(20) NULL,          -- 'Senior Citizen' | 'PWD'
    DiscountIdNumber NVARCHAR(50) NULL,      -- customer's Senior/PWD ID number
    DiscountHolderName NVARCHAR(100) NULL,
    RefundReason NVARCHAR(50) NULL,          -- refunds: Damaged | Expired | ...
    ApprovedByUserID INT NULL,               -- refunds: manager who approved
    OriginalSaleID INT NULL,
    Notes NVARCHAR(500) NULL
);
GO

-- Index for fast date-based queries
CREATE NONCLUSTERED INDEX IX_Sales_SaleDate ON Sales(SaleDate);
CREATE NONCLUSTERED INDEX IX_Sales_CashierID ON Sales(CashierID);
GO

-- =============================================
-- Table: SaleItems
-- =============================================
CREATE TABLE SaleItems (
    SaleItemID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT FOREIGN KEY REFERENCES Sales(SaleID),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- =============================================
-- Table: ExpenseCategories
-- =============================================
CREATE TABLE ExpenseCategories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1
);
GO

-- =============================================
-- Table: Expenses (Expense Module)
-- =============================================
CREATE TABLE Expenses (
    ExpenseID INT PRIMARY KEY IDENTITY(1,1),
    ExpenseDate DATE NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES ExpenseCategories(CategoryID),
    Description NVARCHAR(500) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(20),
    InvoiceNumber NVARCHAR(50),
    SupplierID INT FOREIGN KEY REFERENCES Suppliers(SupplierID),
    IsRecurring BIT DEFAULT 0,
    RecurringFrequency NVARCHAR(20),
    ReceiptPath NVARCHAR(500),
    ApprovalStatus NVARCHAR(20) DEFAULT 'Pending',
    RecordedBy INT FOREIGN KEY REFERENCES Users(UserID),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- =============================================
-- Table: AuditLogs (UAC Module)
-- =============================================
CREATE TABLE AuditLogs (
    AuditID BIGINT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Action NVARCHAR(100) NOT NULL,
    TableName NVARCHAR(100),
    RecordID INT,
    OldValue NVARCHAR(MAX),
    NewValue NVARCHAR(MAX),
    IPAddress NVARCHAR(50),
    Timestamp DATETIME2 DEFAULT GETDATE()
);
GO

-- Index for audit queries
CREATE NONCLUSTERED INDEX IX_AuditLogs_Timestamp ON AuditLogs(Timestamp);
GO

-- =============================================
-- Table: StockMovements (stock history used by the Audit Report)
-- =============================================
CREATE TABLE StockMovements (
    MovementID   BIGINT IDENTITY(1,1) PRIMARY KEY,
    MovementDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ProductID    INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID),
    MovementType NVARCHAR(30) NOT NULL,   -- Stock In, Sale, Refund Restock, Damaged, Expired, Adjustment
    Quantity     INT NOT NULL,            -- signed: + adds stock, - removes it
    BalanceAfter INT NULL,
    Reason       NVARCHAR(200) NULL,
    Reference    NVARCHAR(100) NULL,
    UserID       INT NULL
);
CREATE NONCLUSTERED INDEX IX_StockMovements_Date ON StockMovements(MovementDate);
CREATE NONCLUSTERED INDEX IX_StockMovements_Product ON StockMovements(ProductID);
GO

-- =============================================
-- Table: BackupHistory
-- =============================================
CREATE TABLE BackupHistory (
    BackupID INT PRIMARY KEY IDENTITY(1,1),
    BackupDate DATETIME2 NOT NULL,
    BackupType NVARCHAR(20) NOT NULL,
    FilePath NVARCHAR(500) NOT NULL,
    FileSize BIGINT,
    Checksum NVARCHAR(64),
    Duration DECIMAL(10,2),
    Status NVARCHAR(20) NOT NULL,
    TriggeredBy INT FOREIGN KEY REFERENCES Users(UserID)
);
GO

-- =============================================
-- Table: AppSettings (System Settings module - Phase 9)
-- =============================================
-- Small key/value store for editable application settings (e.g. the store profile shown on the
-- Settings screen). SettingsService also creates this table on demand, so databases created before
-- Phase 9 keep working without a manual migration; it is declared here for fresh installs.
CREATE TABLE AppSettings (
    SettingKey   NVARCHAR(100) PRIMARY KEY,
    SettingValue NVARCHAR(500) NULL
);
GO

-- =============================================
-- Reporting Views for Finance Realtime Service
-- =============================================
-- NOTE: These were originally declared as INDEXED (materialised) views. An
-- indexed view cannot reference a non-deterministic function such as GETDATE(),
-- cannot contain sub-queries, and cannot use a filtering WHERE clause of this
-- shape, so the CREATE UNIQUE CLUSTERED INDEX steps failed and aborted setup.
-- For an offline prototype the query volume is trivial, so these are plain
-- (non-indexed) views. The application queries them exactly the same way.

-- View: Today's Sales (completed sales for the current calendar day)
CREATE VIEW vw_TodaysSales
AS
SELECT
    CAST(GETDATE() AS DATE) AS SaleDate,
    COUNT_BIG(*) AS TransactionCount,
    ISNULL(SUM(TotalAmount), 0) AS TotalSales,
    ISNULL(SUM(TotalAmount - DiscountAmount), 0) AS NetSales
FROM dbo.Sales
WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)
    AND Status = 'Completed';
GO

-- View: Today's Net Profit (today's completed sales minus today's expenses)
CREATE VIEW vw_TodaysProfit
AS
SELECT
    CAST(GETDATE() AS DATE) AS ProfitDate,
    (SELECT ISNULL(SUM(TotalAmount), 0)
     FROM dbo.Sales
     WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)
       AND Status = 'Completed') -
    (SELECT ISNULL(SUM(Amount), 0)
     FROM dbo.Expenses
     WHERE ExpenseDate = CAST(GETDATE() AS DATE)) AS NetProfit;
GO

PRINT 'All tables and views created successfully!';