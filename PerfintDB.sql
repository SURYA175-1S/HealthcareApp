
-- =============================================
-- Perfint Healthcare Application
-- Database Creation Script
-- SQL Server 2022
-- =============================================

IF DB_ID('PerfintDB') IS NULL
BEGIN
    CREATE DATABASE PerfintDB;
END
GO

USE PerfintDB;
GO

-- Products Table
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductId INT IDENTITY(1,1) PRIMARY KEY,
        ProductCode NVARCHAR(50) NOT NULL UNIQUE,
        ProductName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(250) NULL,
        IsActive BIT NOT NULL
            CONSTRAINT DF_Products_IsActive DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_Products_CreatedAt DEFAULT GETDATE()
    );
END
GO

-- Components Table
IF OBJECT_ID('dbo.Components', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Components
    (
        ComponentId INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        ComponentName NVARCHAR(100) NOT NULL,
        Quantity INT NOT NULL,
        UnitCost DECIMAL(18,2) NOT NULL,

        CONSTRAINT FK_Components_Products
            FOREIGN KEY (ProductId)
            REFERENCES dbo.Products(ProductId),

        CONSTRAINT CK_Components_Quantity
            CHECK (Quantity > 0),

        CONSTRAINT CK_Components_UnitCost
            CHECK (UnitCost >= 0)
    );
END
GO

-- Verify tables
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Components;
GO
