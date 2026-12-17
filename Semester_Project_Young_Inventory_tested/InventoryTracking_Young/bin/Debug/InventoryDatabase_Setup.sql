IF DB_ID('InventoryTrackingDB') IS NULL
BEGIN
    CREATE DATABASE InventoryTrackingDB;
END
GO
USE InventoryTrackingDB;
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(300) NOT NULL
    );
END
GO
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        SKU NVARCHAR(30) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(250) NOT NULL,
        Category NVARCHAR(80) NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0)
    );
END
GO
IF OBJECT_ID('dbo.Locations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Locations (
        LocationID INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Address NVARCHAR(200) NOT NULL,
        Type NVARCHAR(50) NOT NULL
    );
END
GO
IF OBJECT_ID('dbo.StockOnHand', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockOnHand (
        ProductID NVARCHAR(30) NOT NULL,
        LocationID INT NOT NULL,
        Quantity INT NOT NULL CHECK (Quantity >= 0),
        CONSTRAINT PK_Stock PRIMARY KEY (ProductID, LocationID),
        CONSTRAINT FK_StockProduct FOREIGN KEY (ProductID) REFERENCES dbo.Products(SKU) ON DELETE CASCADE,
        CONSTRAINT FK_StockLocation FOREIGN KEY (LocationID) REFERENCES dbo.Locations(LocationID)
    );
END
GO
-- Orders are kept only to protect products that are referenced by an order.
IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        ProductID NVARCHAR(30) NOT NULL,
        CONSTRAINT FK_OrderProduct FOREIGN KEY (ProductID) REFERENCES dbo.Products(SKU)
    );
END
GO
SELECT 'Inventory database ready.' AS Result;
