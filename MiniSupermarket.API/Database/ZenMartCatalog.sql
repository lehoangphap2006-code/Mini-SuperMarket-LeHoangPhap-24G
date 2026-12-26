USE [ZenMartDb];
GO

SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
	THROW 51020, 'Required table dbo.Categories does not exist. Apply EF Core migrations first.', 1;
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
	THROW 51021, 'Required table dbo.Products does not exist. Apply EF Core migrations first.', 1;
IF OBJECT_ID(N'dbo.ProjectInfo', N'U') IS NULL
	THROW 51026, 'Required table dbo.ProjectInfo does not exist. Apply EF Core migrations first.', 1;
GO

BEGIN TRY
	BEGIN TRANSACTION;

	DECLARE @Categories TABLE
	(
		CategoryId int PRIMARY KEY,
		CategoryName nvarchar(100) NOT NULL,
		Description nvarchar(255) NOT NULL
	);

	INSERT INTO @Categories (CategoryId, CategoryName, Description)
	VALUES
		(1, N'Bánh kẹo & Đồ ăn vặt', N'Snack, bánh quy, kẹo dẻo'),
		(2, N'Nước giải khát & Trà', N'Nước ngọt, nước khoáng, trà'),
		(3, N'Sữa & Sản phẩm từ sữa', N'Sữa tươi, sữa chua, phô mai'),
		(4, N'Mì gói & Thực phẩm ăn liền', N'Mì ăn liền, phở khô, cháo gói'),
		(5, N'Gia vị & Dầu ăn', N'Nước mắm, hạt nêm, dầu thực vật'),
		(6, N'Thịt & Hải sản', N'Thịt tươi, cá và hải sản đông lạnh'),
		(7, N'Rau củ quả', N'Rau củ tươi và trái cây'),
		(8, N'Đồ dùng gia đình', N'Hóa phẩm vệ sinh và đồ dùng nhà bếp'),
		(9, N'Chăm sóc cá nhân', N'Mỹ phẩm, kem đánh răng và dầu gội'),
		(10, N'Đồ ăn chế biến', N'Thức ăn đông lạnh và đồ ăn đóng gói'),
		(11, N'Bánh mì & Ngũ cốc', N'Bánh mì, ngũ cốc và yến mạch'),
		(12, N'Trứng & Đậu hũ', N'Trứng gà, trứng vịt và các loại đậu hũ'),
		(13, N'Cafe & Cacao', N'Cafe, cacao và bột uống'),
		(14, N'Thực phẩm khô', N'Gạo, bún, miến và ngũ cốc khô'),
		(15, N'Đồ dùng văn phòng', N'Giấy, bút và vật dụng văn phòng');

	IF EXISTS
	(
		SELECT 1
		FROM @Categories AS seed
		INNER JOIN dbo.Categories AS currentCategory
			ON currentCategory.CategoryId = seed.CategoryId
		WHERE currentCategory.CategoryName <> seed.CategoryName
	)
		THROW 51022, 'A Zen Mart category ID is already used by a different category.', 1;

	IF EXISTS
	(
		SELECT 1
		FROM @Categories AS seed
		INNER JOIN dbo.Categories AS currentCategory
			ON currentCategory.CategoryName = seed.CategoryName
		WHERE currentCategory.CategoryId <> seed.CategoryId
	)
		THROW 51023, 'A Zen Mart category name is already assigned to another ID.', 1;

	SET IDENTITY_INSERT dbo.Categories ON;
	INSERT INTO dbo.Categories (CategoryId, CategoryName, Description)
	SELECT seed.CategoryId, seed.CategoryName, seed.Description
	FROM @Categories AS seed
	WHERE NOT EXISTS
	(
		SELECT 1
		FROM dbo.Categories AS currentCategory
		WHERE currentCategory.CategoryId = seed.CategoryId
	);
	SET IDENTITY_INSERT dbo.Categories OFF;

	DECLARE @Products TABLE
	(
		ProductId int PRIMARY KEY,
		Barcode varchar(50) NOT NULL,
		ProductName nvarchar(150) NOT NULL,
		SellingPrice decimal(18, 2) NOT NULL,
		StockQuantity int NOT NULL,
		CategoryId int NOT NULL
	);

	INSERT INTO @Products (ProductId, Barcode, ProductName, SellingPrice, StockQuantity, CategoryId)
	VALUES
		(1, '8934567890001', N'Bánh quy bơ 200g', 25000, 50, 1),
		(2, '8934567890002', N'Kẹo dẻo trái cây 150g', 18000, 80, 1),
		(3, '8934567890003', N'Nước suối 500ml', 6000, 100, 2),
		(4, '8934567890004', N'Trà xanh 455ml', 10000, 60, 2),
		(5, '8934567890005', N'Sữa tươi không đường 1L', 34000, 40, 3),
		(6, '8934567890006', N'Sữa chua có đường 100g', 7000, 120, 3),
		(7, '8934567890007', N'Mì ăn liền vị tôm 75g', 4500, 200, 4),
		(8, '8934567890008', N'Phở bò ăn liền 65g', 9000, 75, 4),
		(9, '8934567890009', N'Dầu ăn thực vật 1L', 45000, 30, 5),
		(10, '8934567890010', N'Nước mắm 500ml', 32000, 35, 5),
		(11, '8934567890011', N'Thịt heo ba rọi 500g', 85000, 25, 6),
		(12, '8934567890012', N'Cá basa phi lê 500g', 58000, 30, 6),
		(13, '8934567890013', N'Cải thảo 1kg', 22000, 45, 7),
		(14, '8934567890014', N'Táo đỏ 1kg', 65000, 35, 7),
		(15, '8934567890015', N'Nước lau sàn 1L', 39000, 40, 8),
		(16, '8934567890016', N'Nước rửa chén 750ml', 28000, 45, 8),
		(17, '8934567890017', N'Kem đánh răng bạc hà 180g', 32000, 50, 9),
		(18, '8934567890018', N'Dầu gội thảo mộc 650ml', 89000, 30, 9),
		(19, '8934567890019', N'Há cảo đông lạnh 500g', 52000, 28, 10),
		(20, '8934567890020', N'Chả giò đông lạnh 400g', 45000, 32, 10),
		(21, '8934567890021', N'Bánh mì sandwich 400g', 22000, 24, 11),
		(22, '8934567890022', N'Yến mạch nguyên hạt 500g', 58000, 26, 11),
		(23, '8934567890023', N'Trứng gà sạch hộp 10 quả', 35000, 40, 12),
		(24, '8934567890024', N'Đậu hũ non 300g', 12000, 35, 12),
		(25, '8934567890025', N'Cà phê rang xay 500g', 105000, 22, 13),
		(26, '8934567890026', N'Bột cacao nguyên chất 200g', 68000, 20, 13),
		(27, '8934567890027', N'Gạo thơm Jasmine 5kg', 148000, 30, 14),
		(28, '8934567890028', N'Bún khô gạo lứt 500g', 26000, 34, 14),
		(29, '8934567890029', N'Khăn giấy rút 2 lớp 10 gói', 42000, 38, 15),
		(30, '8934567890030', N'Vở học sinh 96 trang', 12000, 60, 15);

	IF EXISTS
	(
		SELECT 1
		FROM @Products AS seed
		INNER JOIN dbo.Products AS currentProduct
			ON currentProduct.ProductId = seed.ProductId
		WHERE currentProduct.Barcode <> seed.Barcode
		   OR currentProduct.ProductName <> seed.ProductName
		   OR currentProduct.CategoryId <> seed.CategoryId
	)
		THROW 51024, 'A Zen Mart product ID is already used by a different product.', 1;

	IF EXISTS
	(
		SELECT 1
		FROM @Products AS seed
		INNER JOIN dbo.Products AS currentProduct
			ON currentProduct.Barcode = seed.Barcode
		WHERE currentProduct.ProductId <> seed.ProductId
	)
		THROW 51025, 'A Zen Mart sample barcode is already assigned to another product.', 1;

	SET IDENTITY_INSERT dbo.Products ON;
	INSERT INTO dbo.Products
		(ProductId, Barcode, ProductName, SellingPrice, StockQuantity, CategoryId)
	SELECT
		seed.ProductId, seed.Barcode, seed.ProductName,
		seed.SellingPrice, seed.StockQuantity, seed.CategoryId
	FROM @Products AS seed
	WHERE NOT EXISTS
	(
		SELECT 1
		FROM dbo.Products AS currentProduct
		WHERE currentProduct.ProductId = seed.ProductId
	);
	SET IDENTITY_INSERT dbo.Products OFF;

	IF EXISTS (SELECT 1 FROM dbo.ProjectInfo WHERE ProjectInfoId = 1)
		UPDATE dbo.ProjectInfo
		SET ProjectTitle = N'Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart'
		WHERE ProjectInfoId = 1;
	ELSE
		INSERT INTO dbo.ProjectInfo (ProjectTitle)
		VALUES (N'Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart');

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF XACT_STATE() <> 0
		ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO

SELECT
	category.CategoryId,
	category.CategoryName,
	COUNT(product.ProductId) AS ProductCount
FROM dbo.Categories AS category
LEFT JOIN dbo.Products AS product ON product.CategoryId = category.CategoryId
GROUP BY category.CategoryId, category.CategoryName
ORDER BY category.CategoryId;
GO

SELECT ProjectInfoId, ProjectTitle
FROM dbo.ProjectInfo
WHERE ProjectInfoId = 1;
GO
