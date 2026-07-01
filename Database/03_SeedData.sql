-- 03_SeedData.sql
-- Realistic Ghanaian pharmacy seed data for the Inventory and Sales Management System.
-- All money values are Ghana Cedis (GHS / ₵).
-- Historical Sales and Expenses are generated RELATIVE to the current date, so the
-- Dashboard always shows plausible "today" figures no matter when this script runs.
USE PharmacyInventoryDB;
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
 'admin@pharmacy.local',
 '+233-24-000-0001',
 1),
('cashier',
 '$2a$12$hfiHkuKBeMP63CzuCeCdW.FqEqtyX459V699zPiq9gbKwgi9AqyT6', -- cashier123 (BCrypt, work factor 12)
 '',
 'Ama Mensah',
 'Cashier',
 'cashier@pharmacy.local',
 '+233-24-000-0002',
 1);
GO

-- =============================================
-- Seed Categories
-- =============================================
INSERT INTO Categories (CategoryName, Description) VALUES
('Medicine', 'Pharmaceutical products'),
('Supplements', 'Health supplements and vitamins'),
('Personal Care', 'Personal hygiene products'),
('Medical Equipment', 'Medical devices and equipment'),
('Other', 'Miscellaneous items');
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
-- Seed Suppliers (real Ghanaian pharmaceutical distributors / manufacturers)
-- =============================================
INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address) VALUES
('Ernest Chemists Ltd',                   'Kwame Boateng',   '+233-30-222-1010', 'sales@ernestchemists.com.gh', 'Spintex Road, Accra'),
('Kinapharma Ltd',                        'Akosua Adjei',    '+233-30-222-2020', 'orders@kinapharma.com',       'North Industrial Area, Accra'),
('Danadams Pharmaceutical Industries',    'Yaw Osei',        '+233-30-222-3030', 'info@danadams.com',           'Spintex, Accra'),
('Ayrton Drug Manufacturing Ltd',         'Efua Sarpong',    '+233-30-222-4040', 'sales@ayrtongroup.com',       'Spintex Road, Accra'),
('Tobinco Pharmaceuticals',               'Kofi Owusu',      '+233-32-202-5050', 'orders@tobinco.com',          'Adum, Kumasi');
GO

-- =============================================
-- Seed Products (~20 realistic pharmacy items, GHS prices)
-- Category IDs:  1=Medicine  2=Supplements  3=Personal Care  4=Medical Equipment
-- A few items are intentionally at/below reorder level to populate the Low-Stock KPI.
-- NOTE: CurrentStock values are the realistic "today" stock. The historical seed
-- sales below do NOT deduct stock (they are records, not live transactions), so
-- low-stock figures stay deterministic for the demo.
-- =============================================
INSERT INTO Products (ProductCode, ProductName, CategoryID, SupplierID, CostPrice, SellingPrice, CurrentStock, ReorderLevel, MaxStockLevel, UnitOfMeasure, Barcode, CreatedBy)
VALUES
-- Medicine
('MED-001', 'Paracetamol 500mg',                     1, 1,   0.40,   1.00, 620, 100, 1000, 'Tablets',  '6001000000011', 1),
('MED-002', 'Amoxicillin 250mg',                     1, 1,   2.00,   4.50, 180,  40,  400, 'Capsules', '6001000000028', 1),
('MED-003', 'Ibuprofen 400mg',                       1, 3,   1.20,   3.00, 240,  50,  500, 'Tablets',  '6001000000035', 1),
('MED-004', 'Artemether/Lumefantrine (Coartem)',     1, 4,   8.00,  15.00,  35,  40,  200, 'Packs',    '6001000000042', 1),
('MED-005', 'Metronidazole 500mg (Flagyl)',          1, 2,   1.50,   3.50, 300,  50,  600, 'Tablets',  '6001000000059', 1),
('MED-006', 'Cetirizine 10mg',                       1, 2,   0.80,   2.00, 160,  30,  400, 'Tablets',  '6001000000066', 1),
('MED-007', 'ORS Sachets (Oral Rehydration Salts)',  1, 5,   1.00,   2.50,   8,  20,  200, 'Sachets',  '6001000000073', 1),
('MED-008', 'Diclofenac 50mg',                       1, 3,   1.00,   2.50, 210,  40,  400, 'Tablets',  '6001000000080', 1),
('MED-009', 'Chloramphenicol Eye Drops',             1, 4,   4.00,   9.00,  25,  15,  120, 'Bottles',  '6001000000097', 1),
('MED-010', 'Cough Syrup 100ml',                     1, 1,   6.00,  12.00,  90,  20,  200, 'Bottles',  '6001000000103', 1),
-- Supplements
('SUP-001', 'Vitamin C 1000mg',                      2, 2,   5.00,  10.00, 130,  25,  300, 'Tablets',  '6001000000110', 1),
('SUP-002', 'Multivitamin Tablets (30s)',            2, 5,   9.00,  18.00,  70,  20,  200, 'Bottles',  '6001000000127', 1),
('SUP-003', 'B-Complex Tablets',                     2, 2,   4.50,   9.50,  12,  20,  200, 'Tablets',  '6001000000134', 1),
('SUP-004', 'Ferrous/Folic Acid (Blood Tonic)',      2, 5,   7.00,  14.00,  60,  15,  200, 'Bottles',  '6001000000141', 1),
-- Personal Care
('PC-001',  'Hand Sanitizer 500ml',                  3, 1,   8.00,  15.00, 110,  20,  250, 'Bottles',  '6001000000158', 1),
('PC-002',  'Medicated Soap',                        3, 3,   3.50,   7.00, 200,  40,  400, 'Bars',     '6001000000165', 1),
('PC-003',  'Sanitary Pads (pack)',                  3, 4,   4.00,   8.50, 140,  30,  300, 'Packs',    '6001000000172', 1),
-- Medical Equipment
('EQP-001', 'Digital BP Monitor',                    4, 4, 120.00, 220.00,   6,   5,   30, 'Units',    '6001000000189', 1),
('EQP-002', 'Digital Thermometer',                   4, 4,  15.00,  30.00,  45,  10,  100, 'Units',    '6001000000196', 1),
('EQP-003', 'Glucometer Test Strips (25s)',          4, 2,  40.00,  75.00,   4,  10,   60, 'Boxes',    '6001000000202', 1);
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
            SET @amtRecv = CEILING(@sub / 5.0) * 5;       -- round up to next ₵5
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
-- Seed Expenses (~3 weeks, GHS), across the existing ExpenseCategories.
-- Dates are relative to today; a couple are dated TODAY so Net Profit reflects them.
-- ExpenseCategory IDs: 1=Rent 2=Utilities 3=Salaries 4=Supplies 5=Marketing 6=Maintenance 7=Other
-- =============================================
DECLARE @adminId INT = (SELECT UserID FROM Users WHERE Username = 'admin');

INSERT INTO Expenses (ExpenseDate, CategoryID, Description, Amount, PaymentMethod, InvoiceNumber, SupplierID, ApprovalStatus, RecordedBy)
VALUES
(DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), 3, 'Cashier monthly salary',                    1200.00, 'Bank',        NULL,        NULL, 'Approved', @adminId),
(DATEADD(DAY, -18, CAST(GETDATE() AS DATE)), 1, 'Shop rent - monthly',                        2500.00, 'Bank',        'RENT-0725',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -16, CAST(GETDATE() AS DATE)), 4, 'Restock order - Ernest Chemists',            3200.00, 'Bank',        'EC-10432',      1, 'Approved', @adminId),
(DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), 2, 'ECG electricity bill',                        420.00, 'MobileMoney', 'ECG-88213',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -14, CAST(GETDATE() AS DATE)), 2, 'Ghana Water bill',                            180.00, 'MobileMoney', 'GWCL-4471',  NULL, 'Approved', @adminId),
(DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), 2, 'Internet subscription (Telecel)',            250.00, 'MobileMoney', NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 4, 'Cleaning & packaging supplies',               85.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)), 4, 'Restock order - Kinapharma',                 2750.00, 'Bank',        'KIN-77210',     2, 'Approved', @adminId),
(DATEADD(DAY,  -7, CAST(GETDATE() AS DATE)), 5, 'Promotional flyers & signage',                300.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)), 6, 'Refrigerator servicing (cold-chain meds)',    220.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -4, CAST(GETDATE() AS DATE)), 4, 'Restock order - Tobinco',                    1900.00, 'Bank',        'TOB-55190',     5, 'Approved', @adminId),
(DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), 7, 'Fuel for delivery run',                       150.00, 'Cash',        NULL,         NULL, 'Approved', @adminId),
(DATEADD(DAY,  -1, CAST(GETDATE() AS DATE)), 4, 'Restock top-up - Danadams',                   480.00, 'Bank',        'DAN-31007',     3, 'Approved', @adminId),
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
