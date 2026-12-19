using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersOrdersAndOrderDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Orders] (
                        [OrderId] int IDENTITY(1,1) NOT NULL,
                        [OrderCode] varchar(50) NOT NULL,
                        [CreatedDate] datetime NOT NULL CONSTRAINT [DF_Orders_CreatedDate] DEFAULT (GETDATE()),
                        [CashierUsername] nvarchar(50) NOT NULL,
                        [CustomerId] int NOT NULL,
                        [TotalItems] int NOT NULL,
                        [FinalAmount] decimal(18,2) NOT NULL,
                        [RewardPoints] int NOT NULL CONSTRAINT [DF_Orders_RewardPoints] DEFAULT (0),
                        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
                        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId])
                    );
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Users] (
                        [UserId] int IDENTITY(1,1) NOT NULL,
                        [Username] nvarchar(50) NOT NULL,
                        [PasswordHash] nvarchar(max) NOT NULL,
                        [FullName] nvarchar(100) NOT NULL,
                        [Role] nvarchar(50) NOT NULL,
                        [IsActive] bit NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
                        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
                    );
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[dbo].[OrderDetails]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[OrderDetails] (
                        [OrderDetailId] int IDENTITY(1,1) NOT NULL,
                        [OrderId] int NOT NULL,
                        [ProductId] int NOT NULL,
                        [Quantity] int NOT NULL,
                        [UnitPrice] decimal(18,2) NOT NULL,
                        [LineTotal] decimal(18,2) NOT NULL,
                        CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
                        CONSTRAINT [CK_OrderDetails_Quantity_Positive] CHECK ([Quantity] > 0),
                        CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([OrderId]),
                        CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId])
                    );
                END;
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Orders])
                BEGIN
                    SET IDENTITY_INSERT [dbo].[Orders] ON;
                    INSERT INTO [dbo].[Orders] ([OrderId], [OrderCode], [CreatedDate], [CashierUsername], [CustomerId], [TotalItems], [FinalAmount], [RewardPoints]) VALUES
                    (1, 'HD-20260607-001', '2026-06-07T08:15:00', 'cashier01', 1, 2, 50000, 5),
                    (2, 'HD-20260607-002', '2026-06-07T08:42:00', 'cashier02', 2, 1, 18000, 1),
                    (3, 'HD-20260607-003', '2026-06-07T09:10:00', 'cashier03', 3, 4, 24000, 2),
                    (4, 'HD-20260607-004', '2026-06-07T09:36:00', 'cashier04', 1, 2, 20000, 2),
                    (5, 'HD-20260607-005', '2026-06-07T10:05:00', 'cashier05', 2, 1, 34000, 3),
                    (6, 'HD-20260607-006', '2026-06-07T10:28:00', 'cashier06', 3, 3, 21000, 2),
                    (7, 'HD-20260607-007', '2026-06-07T11:02:00', 'cashier07', 1, 5, 22500, 2),
                    (8, 'HD-20260607-008', '2026-06-07T11:45:00', 'cashier08', 2, 2, 18000, 1),
                    (9, 'HD-20260607-009', '2026-06-07T12:12:00', 'cashier09', 3, 1, 45000, 4),
                    (10, 'HD-20260607-010', '2026-06-07T13:20:00', 'cashier10', 1, 2, 64000, 6),
                    (11, 'HD-20260607-011', '2026-06-07T14:03:00', 'cashier01', 2, 1, 25000, 2),
                    (12, 'HD-20260607-012', '2026-06-07T14:31:00', 'cashier02', 3, 3, 18000, 1),
                    (13, 'HD-20260607-013', '2026-06-07T15:07:00', 'cashier03', 1, 2, 68000, 6),
                    (14, 'HD-20260607-014', '2026-06-07T15:42:00', 'cashier04', 2, 4, 18000, 1),
                    (15, 'HD-20260607-015', '2026-06-07T16:18:00', 'cashier05', 3, 1, 32000, 3);
                    SET IDENTITY_INSERT [dbo].[Orders] OFF;
                END;
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Users])
                BEGIN
                    SET IDENTITY_INSERT [dbo].[Users] ON;
                    INSERT INTO [dbo].[Users] ([UserId], [Username], [PasswordHash], [FullName], [Role], [IsActive]) VALUES
                    (1, N'admin01', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAx$iyem36Ele5EgctV7Ah6iLQPW25sYAp5GQLF3HlM6GwA=', N'Nguyễn Minh Anh', N'Admin', 1),
                    (2, N'cashier01', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAy$28yZ303luvx44bh3FOFknWufqQ2xmtWYY/ApZZ9W7zA=', N'Trần Thị Lan', N'Cashier', 1),
                    (3, N'cashier02', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAz$1cJTlJAVged96u8b9LbxP7mmYot6bCKjQWaUR8qFyu4=', N'Lê Văn Hùng', N'Cashier', 1),
                    (4, N'cashier03', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA0$SFHrEdwrLac+n67wi66cclSgFWaM8g4gYdzOCFKi+xg=', N'Phạm Thu Hà', N'Cashier', 1),
                    (5, N'cashier04', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA1$czvvKY3qOCtFtqrI+trH1zE+tu0b7xgWUv7x9+CMc1M=', N'Đỗ Quốc Bảo', N'Cashier', 1),
                    (6, N'cashier05', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA2$7uvhTT9RBY3/uAmbDAuCYJrRegkIsi8P7YZvZG3WD4c=', N'Võ Ngọc Mai', N'Cashier', 1),
                    (7, N'cashier06', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA3$0gieEgT/McaScpaeuC+SBNeQ3KHUzrlHw73BLoCFRDY=', N'Bùi Thanh Tùng', N'Cashier', 1),
                    (8, N'cashier07', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA4$5qo2IoMfhCVvgMEFiSGx+js+hU1ONruOMst0rXKQ5W0=', N'Nguyễn Thị Hương', N'Cashier', 1),
                    (9, N'cashier08', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA5$yOhAHyV0X97bd5iXERX5XMKJQrO01kB+OGZgKZE0CXA=', N'Trương Hoàng Nam', N'Cashier', 1),
                    (10, N'cashier09', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEw$oEvMh7mHdxjXVBoIP1MsO2ZpcZo0mSg6fGVD/I3FmvY=', N'Phan Mỹ Linh', N'Cashier', 1),
                    (11, N'cashier10', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEx$5Ir7kOqEBfsIm/QX1Z3SR75zzBNxYP8I00JmXBzaft0=', N'Đặng Đức Long', N'Cashier', 1),
                    (12, N'warehouse01', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEy$m002KCTcfC7H5XfZmE2YMtwlgZARwxBMQp0GhnD/W+8=', N'Hoàng Thị Yến', N'Warehouse', 1),
                    (13, N'warehouse02', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEz$O6pnvbuhMauTuJfP3pKBJFVBG/GWEfPWMCXy9rU4kkA=', N'Vũ Thành Đạt', N'Warehouse', 1),
                    (14, N'warehouse03', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjE0$IMaxAZVK8RaUDSmQxtgieaJZnm88u0iN6wwYnV1Epkc=', N'Nguyễn Hải Đăng', N'Warehouse', 1),
                    (15, N'warehouse04', N'PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjE1$fzcTRkCvRE9M5bbnIN9fpVbHQ1ZyNYdVE3S5vIS2jbo=', N'Mai Thị Phương', N'Warehouse', 1);
                    SET IDENTITY_INSERT [dbo].[Users] OFF;
                END;
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[OrderDetails])
                BEGIN
                    SET IDENTITY_INSERT [dbo].[OrderDetails] ON;
                    INSERT INTO [dbo].[OrderDetails] ([OrderDetailId], [OrderId], [ProductId], [Quantity], [UnitPrice], [LineTotal]) VALUES
                    (1, 1, 1, 2, 25000, 50000),
                    (2, 2, 2, 1, 18000, 18000),
                    (3, 3, 3, 4, 6000, 24000),
                    (4, 4, 4, 2, 10000, 20000),
                    (5, 5, 5, 1, 34000, 34000),
                    (6, 6, 6, 3, 7000, 21000),
                    (7, 7, 7, 5, 4500, 22500),
                    (8, 8, 8, 2, 9000, 18000),
                    (9, 9, 9, 1, 45000, 45000),
                    (10, 10, 10, 2, 32000, 64000),
                    (11, 11, 1, 1, 25000, 25000),
                    (12, 12, 3, 3, 6000, 18000),
                    (13, 13, 5, 2, 34000, 68000),
                    (14, 14, 7, 4, 4500, 18000),
                    (15, 15, 10, 1, 32000, 32000);
                    SET IDENTITY_INSERT [dbo].[OrderDetails] OFF;
                END;
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[OrderDetails]') AND name = N'IX_OrderDetails_OrderId')
                    CREATE INDEX [IX_OrderDetails_OrderId] ON [dbo].[OrderDetails] ([OrderId]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[OrderDetails]') AND name = N'IX_OrderDetails_ProductId')
                    CREATE INDEX [IX_OrderDetails_ProductId] ON [dbo].[OrderDetails] ([ProductId]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND name = N'IX_Orders_CustomerId')
                    CREATE INDEX [IX_Orders_CustomerId] ON [dbo].[Orders] ([CustomerId]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND name = N'IX_Orders_OrderCode')
                    CREATE UNIQUE INDEX [IX_Orders_OrderCode] ON [dbo].[Orders] ([OrderCode]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = N'IX_Users_Username')
                    CREATE UNIQUE INDEX [IX_Users_Username] ON [dbo].[Users] ([Username]);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
