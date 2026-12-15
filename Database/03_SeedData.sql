-- 03_SeedData.sql
-- Realistic Ghanaian market / supermarket seed data for the Sales Management System.
-- All money values are Philippine Pesos (PHP / ₱).
-- Historical Sales and Expenses are generated RELATIVE to the current date, so the
-- Dashboard always shows plausible "today" figures no matter when this script runs.
USE InventoryDB;
GO

-- =============================================
-- Seed Users (UAC)
--   admin  / admin123    (Administrator)
--   cashier / cashier123 (Cashier)
-- Passwords are BCrypt-hashed.
-- =============================================
INSERT INTO Users (Username, PasswordHash, PasswordSalt, FullName, Role, Email, Phone, IsActive)
VALUES
('admin',
 '$2a$12$gdylPdg2Ynj8AoSugiFP/elW.w7Px.2PvsN7wfnpLXgbIq5sX0qdi', -- admin123 (BCrypt, work factor 12)
 '',
 'System Administrator',
 'Administrator',
 'admin@market.local',
 '+233-24-000-0001',
 1),
('cashier',
 '$2a$12$hfiHkuKBeMP63CzuCeCdW.FqEqtyX459V699zPiq9gbKwgi9AqyT6', -- cashier123 (BCrypt, work factor 12)
 '',
 'Ama Mensah',
 'Cashier',
 'cashier@market.local',
 '+233-24-000-0002',
 1);
GO

-- =============================================
-- Seed Categories
-- =============================================
INSERT INTO Categories (CategoryName, Description) VALUES
('Groceries', 'Staple foods, tinned and packaged goods'),
('Beverages', 'Water, soft drinks, juices and hot drinks'),
('Fresh Produce', 'Fruits, vegetables, tubers and eggs'),
('Household', 'Cleaning and everyday household items'),
('Personal Care', 'Soap, toothpaste and body care'),
('Snacks & Confectionery', 'Biscuits, chocolate, nuts and sweets');
GO

-- =============================================
-- Seed Expense Categories
-- =============================================
INSERT INTO ExpenseCategories (CategoryName, Description) VALUES
('Rent', 'Store rent payments'),
('Utilities', 'Electricity, water, internet'),
('Salaries', 'Employee salaries'),
('Supplies', 'Restocking and store supplies'),
('Marketing', 'Advertising and promotions'),
('Maintenance', 'Equipment and facility maintenance'),
('Other', 'Miscellaneous expenses');
GO

-- =============================================
-- Seed Suppliers (market wholesalers and distributors)
-- =============================================
INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address) VALUES
('Makola Wholesale Traders',              'Kwame Boateng',   '+233-30-222-1010', 'sales@makolawholesale.com.gh', 'Makola Market, Accra'),
('Kantamanto Fresh Produce Co-op',        'Akosua Adjei',    '+233-30-222-2020', 'orders@kantamantofresh.com',   'Kantamanto Market, Accra'),
('Accra Beverages Distribution',          'Yaw Osei',        '+233-30-222-3030', 'info@accrabeverages.com',      'Spintex Road, Accra'),
('Tema Household Supplies',               'Efua Sarpong',    '+233-30-222-4040', 'sales@temahousehold.com',      'Tema Industrial Area'),
('Kumasi Central Market Suppliers',       'Kofi Owusu',      '+233-32-202-5050', 'orders@kcmsuppliers.com',      'Adum, Kumasi');
GO

-- =============================================
-- Seed Products (~29 everyday market items, PHP prices)
-- Category IDs:  1=Groceries  2=Beverages  3=Fresh Produce  4=Household  5=Personal Care  6=Snacks & Confectionery
-- A few items are intentionally at/below reorder level to populate the Low-Stock KPI.
-- NOTE: CurrentStock values are the realistic "today" stock. The historical seed
-- sales below do NOT deduct stock (they are records, not live transactions), so
-- low-stock figures stay deterministic for the demo.
-- =============================================
INSERT INTO Products (ProductCode, ProductName, CategoryID, SupplierID, CostPrice, SellingPrice, CurrentStock, ReorderLevel, MaxStockLevel, UnitOfMeasure, Barcode, CreatedBy)
VALUES
('GRO-001', 'Rice (Jasmine) 5kg', 1, 1, 38, 52, 80, 20, 200, 'Bags', '6002000000001', 1),
('GRO-002', 'Cooking Oil 1L', 1, 1, 14, 19, 120, 30, 300, 'Bottles', '6002000000002', 1),
('GRO-003', 'Sugar 1kg', 1, 1, 6, 9, 150, 40, 400, 'Packs', '6002000000003', 1),
('GRO-004', 'Iodised Salt 500g', 1, 1, 1.5, 3, 200, 50, 500, 'Packs', '6002000000004', 1),
('GRO-005', 'Spaghetti 500g', 1, 1, 3.5, 6.5, 9, 25, 250, 'Packs', '6002000000005', 1),
('GRO-006', 'Tomato Paste 400g', 1, 1, 4, 7, 95, 25, 300, 'Tins', '6002000000006', 1),
('GRO-007', 'Sardines in Oil 125g', 1, 1, 3, 5.5, 140, 30, 400, 'Tins', '6002000000007', 1),
('GRO-008', 'Wheat Flour 1kg', 1, 1, 5, 8, 7, 20, 200, 'Packs', '6002000000008', 1),
('BEV-001', 'Bottled Water 1.5L', 2, 3, 1.2, 2.5, 300, 60, 600, 'Bottles', '6002000000009', 1),
('BEV-002', 'Soft Drink 500ml', 2, 3, 2, 4, 240, 60, 500, 'Bottles', '6002000000010', 1),
('BEV-003', 'Fruit Juice 1L', 2, 3, 6, 10, 85, 20, 200, 'Cartons', '6002000000011', 1),
('BEV-004', 'Malted Drink 400g', 2, 3, 14, 22, 60, 15, 150, 'Tins', '6002000000012', 1),
('BEV-005', 'Instant Coffee 100g', 2, 3, 12, 19, 5, 12, 100, 'Jars', '6002000000013', 1),
('PRO-001', 'Tomatoes (basket)', 3, 2, 18, 28, 45, 10, 100, 'Baskets', '6002000000014', 1),
('PRO-002', 'Onions 1kg', 3, 2, 4, 7, 110, 25, 250, 'Kg', '6002000000015', 1),
('PRO-003', 'Plantain (bunch)', 3, 2, 12, 20, 35, 10, 80, 'Bunches', '6002000000016', 1),
('PRO-004', 'Yam (tuber)', 3, 2, 8, 14, 70, 15, 150, 'Tubers', '6002000000017', 1),
('PRO-005', 'Eggs (tray of 30)', 3, 2, 28, 38, 8, 10, 80, 'Trays', '6002000000018', 1),
('HOU-001', 'Laundry Detergent 1kg', 4, 4, 9, 15, 90, 20, 200, 'Packs', '6002000000019', 1),
('HOU-002', 'Dish Soap 500ml', 4, 4, 4, 7.5, 120, 25, 250, 'Bottles', '6002000000020', 1),
('HOU-003', 'Toilet Tissue (4 rolls)', 4, 4, 5, 9, 150, 30, 300, 'Packs', '6002000000021', 1),
('HOU-004', 'Candles (pack of 6)', 4, 4, 3, 6, 180, 30, 400, 'Packs', '6002000000022', 1),
('PC-001', 'Bathing Soap', 5, 4, 2.5, 5, 200, 40, 400, 'Bars', '6002000000023', 1),
('PC-002', 'Toothpaste 100ml', 5, 4, 5, 9.5, 110, 25, 250, 'Tubes', '6002000000024', 1),
('PC-003', 'Body Lotion 400ml', 5, 4, 11, 19, 60, 15, 150, 'Bottles', '6002000000025', 1),
('SNK-001', 'Biscuits (pack)', 6, 5, 2, 4, 220, 50, 500, 'Packs', '6002000000026', 1),
('SNK-002', 'Chocolate Bar', 6, 5, 3, 6, 130, 30, 300, 'Bars', '6002000000027', 1),
('SNK-003', 'Groundnuts 250g', 6, 5, 3.5, 6.5, 100, 25, 250, 'Packs', '6002000000028', 1),
('SNK-004', 'Chewing Gum', 6, 5, 0.8, 1.5, 400, 80, 800, 'Packs', '6002000000029', 1);
GO

-- =============================================
-- Generate ~3 weeks (21 days incl. today) of realistic historical Sales + SaleItems.
--   * 4-9 sales per day, 1-4 line items each, quantities 1-6.
--   * Payment mix ~65% Cash, ~35% MobileMoney (MoMo) - MoMo is a stated objective,
--     so the seed includes MoMo sales for Phase 5's checkout fix to display.
--   * All sales attributed to the seeded cashier during business hours (08:00-19:59).
--   * Cash sales get a rounded-up AmountReceived + Change; MoMo sales get a reference.
-- =============================================
DECLARE @cashierId INT = (SELECT UserID FROM Users WHERE Username = 'cashier');

-- Working list of active products with a contiguous row number for random selection
IF OBJECT_ID('tempdb..#Prod') IS NOT NULL DROP TABLE #Prod;
SELECT ROW_NUMBER() OVER (ORDER BY ProductID) AS rn, ProductID, SellingPrice
INTO #Prod
FROM Products
WHERE IsActive = 1;
DECLARE @pn INT = (SELECT COUNT(*) FROM #Prod);

-- Declare all loop variables once (T-SQL DECLARE is batch-scoped)
DECLARE @d INT = 20;                 -- days back from today
DECLARE @seq INT = 0;                -- global sequence for unique transaction codes
DECLARE @saleDate DATE;
DECLARE @salesToday INT;
DECLARE @s INT;
DECLARE @hh INT, @mi INT;
DECLARE @saleDT DATETIME2;
DECLARE @pay NVARCHAR(20);
DECLARE @txn NVARCHAR(50);
DECLARE @momoRef NVARCHAR(100);
DECLARE @saleId INT;
DECLARE @items INT, @i INT;
DECLARE @rn INT, @pid INT, @qty INT;
DECLARE @price DECIMAL(18,2);
DECLARE @sub DECIMAL(18,2), @amtRecv DECIMAL(18,2), @change DECIMAL(18,2);

WHILE @d >= 0
BEGIN
    SET @saleDate = DATEADD(DAY, -@d, CAST(GETDATE() AS DATE));
    SET @salesToday = 4 + ABS(CHECKSUM(NEWID())) % 6;   -- 4..9 sales
    SET @s = 0;

    WHILE @s < @salesToday
    BEGIN
        SET @seq += 1;
        SET @hh = 8 + ABS(CHECKSUM(NEWID())) % 12;       -- 08..19
        SET @mi = ABS(CHECKSUM(NEWID())) % 60;
        SET @saleDT = DATEADD(MINUTE, (@hh * 60) + @mi, CAST(@saleDate AS DATETIME2));

        SET @pay = CASE WHEN ABS(CHECKSUM(NEWID())) % 100 < 35 THEN 'MobileMoney' ELSE 'Cash' END;
        SET @momoRef = CASE WHEN @pay = 'MobileMoney'
                            THEN 'MOMO-' + RIGHT('000000' + CAST(ABS(CHECKSUM(NEWID())) % 1000000 AS NVARCHAR(10)), 6)
                            ELSE NULL END;
        SET @txn = 'TXN-' + CONVERT(NVARCHAR(8), @saleDate, 112) + '-' + RIGHT('0000' + CAST(@seq AS NVARCHAR(10)), 4);

        -- Insert sale header (totals filled after items are known)
        INSERT INTO Sales (TransactionCode, SaleDate, CashierID, SubTotal, DiscountAmount, TaxAmount,
                           TotalAmount, PaymentMethod, MoMoReference, AmountReceived, ChangeAmount, Status)
        VALUES (@txn, @saleDT, @cashierId, 0, 0, 0, 0, @pay, @momoRef, 0, 0, 'Completed');
        SET @saleId = SCOPE_IDENTITY();

        -- Add 1..4 line items (first item always inserts, so every sale has >= 1 item)
        SET @items = 1 + ABS(CHECKSUM(NEWID())) % 4;
        SET @i = 0;
        WHILE @i < @items
        BEGIN
            SET @rn = 1 + ABS(CHECKSUM(NEWID())) % @pn;
            SELECT @pid = ProductID, @price = SellingPrice FROM #Prod WHERE rn = @rn;
            SET @qty = 1 + ABS(CHECKSUM(NEWID())) % 6;

            IF NOT EXISTS (SELECT 1 FROM SaleItems WHERE SaleID = @saleId AND ProductID = @pid)
            BEGIN
                INSERT INTO SaleItems (SaleID, ProductID, Quantity, UnitPrice, LineTotal)
                VALUES (@saleId, @pid, @qty, @price, @price * @qty);
            END
            SET @i += 1;
        END

        -- Recompute totals from the actual line items
        SET @sub = (SELECT ISNULL(SUM(LineTotal), 0) FROM SaleItems WHERE SaleID = @saleId);
        IF @pay = 'Cash'
        BEGIN
            SET @amtRecv = CEILING(@sub / 5.0) * 5;       -- round up to next ₱5
            IF @amtRecv < @sub SET @amtRecv = @sub;
            SET @change = @amtRecv - @sub;
        END
        ELSE
        BEGIN
            SET @amtRecv = @sub;
            SET @change = 0;
        END

        UPDATE Sales
        SET SubTotal = @sub, TotalAmount = @sub, AmountReceived = @amtRecv, ChangeAmount = @change
        WHERE SaleID = @saleId;

        SET @s += 1;
    END

    SET @d -= 1;
END

DROP TABLE #Prod;
GO

-- =============================================
-- Seed Expenses (~3 weeks, PHP), across the existing ExpenseCategories.
-- Dates are relative to today; a couple are dated TODAY so Net Profit reflects them.
-- ExpenseCategory IDs: 1=Rent 2=Utilities 3=Salaries 4=Supplies 5=Marketing 6=Maintenance 7=Other
-- =============================================
DECLARE @adminId INT = (SELECT UserID FROM Users WHERE Username = 'admin');

INSERT INTO Expenses (ExpenseDate, CategoryID, Description, Amount, PaymentMethod, InvoiceNumber, SupplierID, ApprovalStatus, RecordedBy)
VALUES
(DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), 3, 'Cashier monthly salary',                    1200.00, 'Bank',        NULL,        NULL, 'Approved', @adminId),
(DATEADD(DAY, -18, CAST(GETDATE() AS DATE)), 1, 'Shop rent - monthly',                        2500.00, 'Bank',        'RENT-0725',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -16, CAST(GETDATE() AS DATE)), 4, 'Restock order - Makola Wholesale Traders',            3200.00, 'Bank',        'MWT-10432',      1, 'Approved', @adminId),
(DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), 2, 'ECG electricity bill',                        420.00, 'MobileMoney', 'ECG-88213',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -14, CAST(GETDATE() AS DATE)), 2, 'Ghana Water bill',                            180.00, 'MobileMoney', 'GWCL-4471',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), 2, 'Internet subscription (Telecel)',            250.00, 'MobileMoney', NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 4, 'Cleaning & packaging supplies',               85.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)), 4, 'Restock order - Kantamanto Fresh Produce',                 2750.00, 'Bank',        'KFP-77210',     2, 'Approved', @adminId),
(DATEADD(DAY,  -7, CAST(GETDATE() AS DATE)), 5, 'Promotional flyers & signage',                300.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)), 6, 'Cold storage servicing (fresh produce)',    220.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -4, CAST(GETDATE() AS DATE)), 4, 'Restock order - Kumasi Central Market',                    1900.00, 'Bank',        'KCM-55190',     5, 'Approved', @adminId),
(DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), 7, 'Fuel for delivery run',                       150.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -1, CAST(GETDATE() AS DATE)), 4, 'Restock top-up - Accra Beverages',                   480.00, 'Bank',        'ABD-31007',     3, 'Approved', @adminId),
(CAST(GETDATE() AS DATE),                    2, 'Airtime & mobile data top-up',                 60.00, 'MobileMoney', NULL,         NULL, 'Approved', @adminId);
GO

PRINT '';
PRINT '===========================================';
PRINT 'Seed complete.';
PRINT '-------------------------------------------';
DECLARE @p INT = (SELECT COUNT(*) FROM Products);
DECLARE @su INT = (SELECT COUNT(*) FROM Suppliers);
DECLARE @sa INT = (SELECT COUNT(*) FROM Sales);
DECLARE @si INT = (SELECT COUNT(*) FROM SaleItems);
DECLARE @ex INT = (SELECT COUNT(*) FROM Expenses);
PRINT 'Products : ' + CAST(@p AS NVARCHAR(10));
PRINT 'Suppliers: ' + CAST(@su AS NVARCHAR(10));
PRINT 'Sales    : ' + CAST(@sa AS NVARCHAR(10));
PRINT 'SaleItems: ' + CAST(@si AS NVARCHAR(10));
PRINT 'Expenses : ' + CAST(@ex AS NVARCHAR(10));
PRINT '-------------------------------------------';
PRINT 'DEFAULT LOGIN CREDENTIALS:';
PRINT '  Admin   -> username: admin    password: admin123';
PRINT '  Cashier -> username: cashier  password: cashier123';
PRINT '===========================================';
GO
