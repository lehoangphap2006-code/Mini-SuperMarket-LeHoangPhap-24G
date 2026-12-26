USE [ZenMartDb];
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
	THROW 51000, 'Required table dbo.Orders does not exist in ZenMartDb.', 1;
IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
	THROW 51000, 'Required table dbo.OrderDetails does not exist in ZenMartDb.', 1;
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
	THROW 51000, 'Required table dbo.Products does not exist in ZenMartDb.', 1;
IF COL_LENGTH(N'dbo.Products', N'SellingPrice') IS NULL
	THROW 51000, 'Expected dbo.Products.SellingPrice. Check the active schema before continuing.', 1;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		CashierUsername,
		COUNT(OrderId) AS TotalOrders,
		CAST(COALESCE(SUM(FinalAmount), 0) AS decimal(18, 2)) AS TotalRevenue,
		COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
	FROM dbo.Orders
	GROUP BY CashierUsername
	ORDER BY TotalRevenue DESC, CashierUsername ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
	@FromDate datetime2(7),
	@ToDate datetime2(7)
AS
BEGIN
	SET NOCOUNT ON;

	IF @FromDate IS NULL OR @ToDate IS NULL OR CONVERT(date, @FromDate) > CONVERT(date, @ToDate)
		THROW 51001, 'FromDate must be on or before ToDate.', 1;

	DECLARE @StartDate date = CONVERT(date, @FromDate);
	DECLARE @EndDateExclusive date = DATEADD(day, 1, CONVERT(date, @ToDate));

	SELECT
		CashierUsername,
		COUNT(OrderId) AS TotalOrders,
		CAST(COALESCE(SUM(FinalAmount), 0) AS decimal(18, 2)) AS TotalRevenue
	FROM dbo.Orders
	WHERE CreatedDate >= @StartDate
	  AND CreatedDate < @EndDateExclusive
	GROUP BY CashierUsername
	ORDER BY TotalRevenue DESC, CashierUsername ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP (5)
		product.ProductId,
		product.Barcode,
		product.ProductName,
		SUM(detail.Quantity) AS QuantitySold,
		CAST(SUM(detail.LineTotal) AS decimal(18, 2)) AS Revenue
	FROM dbo.OrderDetails AS detail
	INNER JOIN dbo.Products AS product
		ON product.ProductId = detail.ProductId
	GROUP BY product.ProductId, product.Barcode, product.ProductName
	ORDER BY QuantitySold DESC, Revenue DESC, product.ProductId ASC;
END;
GO

-- Verify the stored procedure result against the data currently in ZenMartDb.
EXEC dbo.sp_GetRevenueByCashier;
GO

-- This database currently uses Products.SellingPrice (not Products.Price).
SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
FROM dbo.Products
ORDER BY ProductId;
GO

-- Useful before/after checks for checkout and rollback exercises.
SELECT TOP (5)
	OrderId, OrderCode, CreatedDate, CashierUsername,
	CustomerId, TotalItems, FinalAmount, RewardPoints
FROM dbo.Orders
ORDER BY OrderId DESC;
GO
