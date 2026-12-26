using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class MapProductPriceToSellingPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.Products', N'Price') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Products', N'SellingPrice') IS NULL
                    EXEC sp_rename N'dbo.Products.Price', N'SellingPrice', N'COLUMN';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.Products', N'SellingPrice') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Products', N'Price') IS NULL
                    EXEC sp_rename N'dbo.Products.SellingPrice', N'Price', N'COLUMN';
                """);
        }
    }
}
