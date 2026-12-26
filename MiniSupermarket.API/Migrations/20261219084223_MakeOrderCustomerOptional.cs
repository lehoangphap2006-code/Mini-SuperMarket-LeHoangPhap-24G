using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class MakeOrderCustomerOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM sys.columns columnInfo
                    INNER JOIN sys.tables tableInfo ON tableInfo.object_id = columnInfo.object_id
                    INNER JOIN sys.schemas schemaInfo ON schemaInfo.schema_id = tableInfo.schema_id
                    WHERE schemaInfo.name = N'dbo'
                      AND tableInfo.name = N'Orders'
                      AND columnInfo.name = N'CustomerId'
                      AND columnInfo.is_nullable = 0)
                    ALTER TABLE [dbo].[Orders] ALTER COLUMN [CustomerId] int NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM [dbo].[Orders]
                    WHERE [CustomerId] IS NULL)
                    THROW 51000, 'Guest orders prevent making CustomerId required.', 1;

                IF EXISTS (
                    SELECT 1
                    FROM sys.columns columnInfo
                    INNER JOIN sys.tables tableInfo ON tableInfo.object_id = columnInfo.object_id
                    INNER JOIN sys.schemas schemaInfo ON schemaInfo.schema_id = tableInfo.schema_id
                    WHERE schemaInfo.name = N'dbo'
                      AND tableInfo.name = N'Orders'
                      AND columnInfo.name = N'CustomerId'
                      AND columnInfo.is_nullable = 1)
                    ALTER TABLE [dbo].[Orders] ALTER COLUMN [CustomerId] int NOT NULL;
                """);
        }
    }
}
