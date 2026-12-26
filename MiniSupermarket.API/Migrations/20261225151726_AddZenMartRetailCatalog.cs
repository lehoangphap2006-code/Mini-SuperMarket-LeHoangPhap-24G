using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddZenMartRetailCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET XACT_ABORT ON;

                DECLARE @Categories TABLE
                (
                    CategoryId int PRIMARY KEY,
                    CategoryName nvarchar(100) NOT NULL,
                    Description nvarchar(255) NOT NULL
                );

                INSERT INTO @Categories (CategoryId, CategoryName, Description)
                VALUES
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
                    THROW 51010, 'A Zen Mart category ID is already used by a different category.', 1;

                SET IDENTITY_INSERT dbo.Categories ON;
                INSERT INTO dbo.Categories (CategoryId, CategoryName, Description)
                SELECT seed.CategoryId, seed.CategoryName, seed.Description
                FROM @Categories AS seed
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.Categories AS existing
                    WHERE existing.CategoryId = seed.CategoryId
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
                    THROW 51011, 'A Zen Mart product ID is already used by a different product.', 1;

                IF EXISTS
                (
                    SELECT 1
                    FROM @Products AS seed
                    INNER JOIN dbo.Products AS currentProduct
                        ON currentProduct.Barcode = seed.Barcode
                    WHERE currentProduct.ProductId <> seed.ProductId
                )
                    THROW 51012, 'A Zen Mart sample barcode is already assigned to another product.', 1;

                SET IDENTITY_INSERT dbo.Products ON;
                INSERT INTO dbo.Products
                    (ProductId, Barcode, ProductName, SellingPrice, StockQuantity, CategoryId)
                SELECT
                    seed.ProductId, seed.Barcode, seed.ProductName,
                    seed.SellingPrice, seed.StockQuantity, seed.CategoryId
                FROM @Products AS seed
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.Products AS existing
                    WHERE existing.ProductId = seed.ProductId
                );
                SET IDENTITY_INSERT dbo.Products OFF;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep additive catalog data because sales may reference these IDs after deployment.
        }
    }
}
