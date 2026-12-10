
USE PerfintDB;
GO

-- =============================================
-- PERFINT HEALTHCARE - SAMPLE TEST DATA
-- =============================================

-- 1. Insert P001
IF NOT EXISTS (
    SELECT 1 FROM dbo.Products
    WHERE ProductCode = 'P001'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductCode, ProductName, Description, IsActive)
    VALUES
        ('P001', 'Test Product P001',
         'Product used for component cost calculation testing', 1);
END;
GO

-- 2. Insert P002
IF NOT EXISTS (
    SELECT 1 FROM dbo.Products
    WHERE ProductCode = 'P002'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductCode, ProductName, Description, IsActive)
    VALUES
        ('P002', 'Test Product P002',
         'Product used for search and refresh testing', 1);
END;
GO

-- 3. Get P001 ProductId
DECLARE @P001 INT;

SELECT @P001 = ProductId
FROM dbo.Products
WHERE ProductCode = 'P001';

-- 4. Insert Sensor component
IF NOT EXISTS (
    SELECT 1 FROM dbo.Components
    WHERE ProductId = @P001
      AND ComponentName = 'Sensor'
)
BEGIN
    INSERT INTO dbo.Components
        (ProductId, ComponentName, Quantity, UnitCost)
    VALUES
        (@P001, 'Sensor', 2, 500.00);
END;

-- 5. Insert Display component
IF NOT EXISTS (
    SELECT 1 FROM dbo.Components
    WHERE ProductId = @P001
      AND ComponentName = 'Display'
)
BEGIN
    INSERT INTO dbo.Components
        (ProductId, ComponentName, Quantity, UnitCost)
    VALUES
        (@P001, 'Display', 1, 1000.00);
END;
GO

-- 6. Verify products
SELECT *
FROM dbo.Products
ORDER BY ProductId;

-- 7. Verify components and calculated costs
SELECT
    p.ProductCode,
    p.ProductName,
    c.ComponentName,
    c.Quantity,
    c.UnitCost,
    c.Quantity * c.UnitCost AS TotalCost
FROM dbo.Components c
INNER JOIN dbo.Products p
    ON c.ProductId = p.ProductId
ORDER BY p.ProductCode;

-- 8. Verify total cost per product
SELECT
    p.ProductCode,
    p.ProductName,
    COALESCE(SUM(c.Quantity * c.UnitCost), 0)
        AS ProductTotalCost
FROM dbo.Products p
LEFT JOIN dbo.Components c
    ON p.ProductId = c.ProductId
GROUP BY p.ProductCode, p.ProductName;
GO
