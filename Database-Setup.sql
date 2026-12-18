/* ============================================================
   OffTheGrid - local database setup
   Creates the Database1 schema with harmless sample data.

   Run once against your LocalDB instance, e.g.:
     sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i Database-Setup.sql

   No real customer data is included. The two demo accounts
   below both use the password:  00000000
   ============================================================ */

IF DB_ID('Database1') IS NULL
    CREATE DATABASE Database1;
GO

USE Database1;
GO

/* ---- drop existing objects (safe to re-run) ---- */
IF OBJECT_ID('dbo.Invoiceline','U') IS NOT NULL DROP TABLE dbo.Invoiceline;
IF OBJECT_ID('dbo.[Order]','U')    IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Invoice','U')    IS NOT NULL DROP TABLE dbo.Invoice;
IF OBJECT_ID('dbo.Product','U')    IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.Category','U')   IS NOT NULL DROP TABLE dbo.Category;
IF OBJECT_ID('dbo.Card','U')       IS NOT NULL DROP TABLE dbo.Card;
IF OBJECT_ID('dbo.Address','U')    IS NOT NULL DROP TABLE dbo.Address;
IF OBJECT_ID('dbo.Admin','U')      IS NOT NULL DROP TABLE dbo.Admin;
IF OBJECT_ID('dbo.[User]','U')     IS NOT NULL DROP TABLE dbo.[User];
GO

/* ---- schema ---- */
CREATE TABLE dbo.[User] (
    User_ID                INT IDENTITY(1,1) PRIMARY KEY,
    User_Name              VARCHAR(100) NOT NULL,
    User_Surname           VARCHAR(100) NOT NULL,
    User_Phone_Number      VARCHAR(10)  NULL,
    User_Email             VARCHAR(255) NOT NULL,
    User_Password_Hash     VARCHAR(255) NOT NULL,
    User_Type              CHAR(1)      NOT NULL,
    User_Acc_Creation_Date DATE         NOT NULL,
    User_Activity          BIT          NOT NULL,
    User_isOnline          BIT          NOT NULL,
    User_Address           VARCHAR(200) NULL,
    User_Card_No           VARCHAR(16)  NULL,
    User_Security_Code     VARCHAR(3)   NULL,
    User_Valid_Thru        VARCHAR(10)  NULL,
    User_Card_Name         VARCHAR(50)  NULL
);

CREATE TABLE dbo.Category (
    Category_ID   INT IDENTITY(1,1) PRIMARY KEY,
    Category_Name VARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Product (
    Product_ID           INT IDENTITY(1,1) PRIMARY KEY,
    Category_ID          INT NULL REFERENCES dbo.Category(Category_ID),
    Product_Name         VARCHAR(100)  NOT NULL,
    Product_Image        VARCHAR(150)  NOT NULL,
    Product_Price        DECIMAL(10,2) NOT NULL,
    Product_Description  VARCHAR(750)  NOT NULL,
    Product_Quantity     INT NOT NULL,
    Product_Availability BIT NOT NULL,
    Product_Updated_At   DATETIME NULL
);

CREATE TABLE dbo.Invoice (
    Invoice_ID           INT IDENTITY(1,1) PRIMARY KEY,
    Customer_ID          INT NOT NULL,
    Invoice_Created_Date DATETIME NOT NULL
);

CREATE TABLE dbo.Invoiceline (
    Invoiceline_ID       INT IDENTITY(1,1) PRIMARY KEY,
    Invoice_ID           INT NULL REFERENCES dbo.Invoice(Invoice_ID),
    Product_ID           INT NULL REFERENCES dbo.Product(Product_ID),
    Invoiceline_Quantity INT NULL
);

CREATE TABLE dbo.[Order] (
    Order_ID              INT IDENTITY(1,1) PRIMARY KEY,
    Customer_ID           INT NOT NULL REFERENCES dbo.[User](User_ID),
    Order_Date            DATE NOT NULL,
    Order_Delivery_Status VARCHAR(100) NOT NULL,
    Invoice_ID            INT NOT NULL REFERENCES dbo.Invoice(Invoice_ID)
);

CREATE TABLE dbo.Address (
    Address_ID          INT IDENTITY(1,1) PRIMARY KEY,
    Address_House_No    INT NOT NULL,
    Address_Street_Name VARCHAR(100) NOT NULL,
    Address_City        VARCHAR(100) NOT NULL,
    Address_Postal_Code VARCHAR(4) NULL
);

CREATE TABLE dbo.Card (
    Card_Acc_Number VARCHAR(11) PRIMARY KEY,
    Customer_ID     INT NOT NULL,
    Card_Number     VARCHAR(16) NOT NULL,
    Card_Sec_Code   VARCHAR(3)  NOT NULL,
    Card_Exp_date   DATE        NOT NULL,
    Card_IsActive   BIT         NOT NULL
);

CREATE TABLE dbo.Admin (
    Admin_ID INT PRIMARY KEY
);
GO

/* ---- demo users (password for both = 00000000) ---- */
SET IDENTITY_INSERT dbo.[User] ON;
INSERT INTO dbo.[User]
    (User_ID, User_Name, User_Surname, User_Phone_Number, User_Email,
     User_Password_Hash, User_Type, User_Acc_Creation_Date, User_Activity, User_isOnline)
VALUES
    (1, 'Demo', 'Customer', '0000000000', 'customer@example.com',
     '70352f41061eda4ff3c322094af068ba70c3b38b', 'C', '2025-01-01', 1, 0),
    (2, 'Demo', 'Manager',  '0000000000', 'admin@example.com',
     '70352f41061eda4ff3c322094af068ba70c3b38b', 'M', '2025-01-01', 1, 0);
SET IDENTITY_INSERT dbo.[User] OFF;
GO

/* ---- categories ---- */
SET IDENTITY_INSERT dbo.Category ON;
INSERT INTO dbo.Category (Category_ID, Category_Name) VALUES
    (1, 'Solar Solutions'),
    (2, 'Water Purification'),
    (3, 'Security');
SET IDENTITY_INSERT dbo.Category OFF;
GO

/* ---- product catalogue ---- */
SET IDENTITY_INSERT dbo.Product ON;
INSERT INTO dbo.Product
    (Product_ID, Category_ID, Product_Name, Product_Image, Product_Price, Product_Description, Product_Quantity, Product_Availability, Product_Updated_At)
VALUES
    (5, 1, 'Byd LVS - battery management system with base', 'images/battery.png', 520.00, 'Battery management system with base.', 700, 1, GETDATE()),
    (6, 1, '6mm PV cable black', 'images/Cables.png', 520.00, '6mm photovoltaic cable, black.', 600, 1, GETDATE()),
    (7, 3, 'IDS X64 Serial - 8 Zone Alarm Panel Expandable to 64 Zones 24VDC', 'images/Control panel.png', 1995.95, '8 zone alarm panel expandable to 64 zones.', 540, 1, GETDATE()),
    (8, 3, 'Google Nest Doorbell (battery)', 'images/nav.png', 5000.00, 'Battery powered smart video doorbell.', 500, 1, GETDATE()),
    (9, 3, 'Optex PIR FlipX 12m-18m Quad Bracket Included', 'images/sensor.jpg', 270.00, 'PIR motion sensor, bracket included.', 890, 1, GETDATE()),
    (10, 1, 'Growcol: 50KW solar storage hybrid inverter', 'images/hybrid-inverter.png', 252000.00, '50KW solar storage hybrid inverter.', 600, 1, GETDATE()),
    (11, 2, 'Portable Reverse Osmosis Hydrogen Water Purifier', 'images/hydrogen-water-purifyer.png', 5400.00, 'Portable reverse osmosis hydrogen water purifier.', 550, 1, GETDATE()),
    (15, 2, 'BMB-1000 Hydra Whole House Water Filtration System', 'images/POE.png', 7300.00, 'Whole house point-of-entry water filtration system.', 200, 1, GETDATE()),
    (16, 3, 'IDS XSeries - LCD keypad', 'images/Keypad.png', 1362.00, 'LCD keypad for IDS XSeries alarm.', 100, 1, GETDATE()),
    (17, 1, 'Mounting structure', 'images/Mounting-Structure.png', 1320.00, 'Solar panel mounting structure.', 100, 1, GETDATE()),
    (18, 2, 'Arsenic Under-Counter Point Of Use System', 'images/POU.png', 5500.00, 'Under-counter point of use filtration system.', 100, 1, GETDATE()),
    (21, 2, 'Doulton HCS Countertop Waterfilter', 'images/Portable-countertop-units.png', 706.00, 'Countertop water filter.', 100, 1, GETDATE()),
    (22, 1, 'Growcol 5kW all-in-one hybrid inverter', 'images/Growcol-5kw_all_in_one-Hybrid-Inverter-GC-Solar.jpg', 57477.00, '5kW all-in-one hybrid inverter.', 100, 1, GETDATE()),
    (23, 3, 'Paradox Smoke Detector Wireless SD360', 'images/smoke detector.jpg', 2710.00, 'Wireless smoke detector.', 100, 1, GETDATE()),
    (24, 1, 'Canadian Solar 460W mono', 'images/solar-panels.png', 2116.00, '460W monocrystalline solar panel.', 100, 1, GETDATE()),
    (30, 2, 'Atlas Filtri SANIC Antimicrobial Housing Big Blue System', 'images/Filter.jpg', 10495.00, 'Antimicrobial big blue filtration housing.', 100, 1, GETDATE()),
    (32, 3, 'Vigilant Vision LED CCTV Monitor', 'images/vigilant-vision.jpeg', 4000.00, 'LED CCTV monitor.', 100, 1, GETDATE()),
    (33, 3, 'Reolink CCTV digital video recorder', 'images/reolink.jpeg', 4350.00, 'Digital video recorder for CCTV.', 123, 1, GETDATE()),
    (34, 3, 'Direct drive CCTV lens', 'images/direct-drive.jpeg', 1880.00, 'Direct drive CCTV lens.', 150, 1, GETDATE()),
    (35, 3, 'RS PRO Aluminium Wall Mount Bracket', 'images/rs-pro.jpeg', 550.00, 'Aluminium wall mount bracket.', 63, 1, GETDATE()),
    (36, 1, 'Lithium 5.12kW solar inverter battery', 'images/lithium.jpeg', 8050.00, '5.12kW lithium solar inverter battery.', 46, 1, GETDATE()),
    (37, 1, 'Dyness 6KW Hybrid Inverter Single Phase With WIFI Dongle', 'images/single-phase.jpeg', 6890.00, '6kW single phase hybrid inverter with WiFi.', 34, 1, GETDATE()),
    (38, 1, 'Kool Energy 1kVA CFE Lithium Pure Sine Wave Inverter', 'images/kool-energy.jpeg', 10455.00, '1kVA pure sine wave inverter with lithium battery.', 54, 1, GETDATE()),
    (39, 1, 'Installation Pack 2 For 3-Phase Inverter Backup', 'images/installation-pack.jpeg', 3689.00, 'Installation pack for 3-phase inverter backup.', 56, 1, GETDATE()),
    (40, 2, 'Portable UV Water Purifier', 'images/portable-uv.jpeg', 6500.00, 'Portable UV water purifier.', 45, 1, GETDATE()),
    (41, 2, 'Countertop Water Purifier', 'images/countertop.jpeg', 400.00, 'Countertop water purifier.', 87, 1, GETDATE());
SET IDENTITY_INSERT dbo.Product OFF;
GO

PRINT 'OffTheGrid sample database ready.';
GO
