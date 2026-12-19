using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdditionalCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [dbo].[Customers] ON;
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 4 OR [PhoneNumber] = '0901111111')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (4, N'Phạm Minh D', '0901111111', N'Quận 5, TP.HCM', 220, N'Vàng');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 5 OR [PhoneNumber] = '0902222222')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (5, N'Hoàng Thị E', '0902222222', N'Quận 7, TP.HCM', 480, N'Bạch Kim');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 6 OR [PhoneNumber] = '0903333333')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (6, N'Vũ Quốc F', '0903333333', N'Quận 10, TP.HCM', 70, N'Bạc');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 7 OR [PhoneNumber] = '0904444444')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (7, N'Đặng Thu G', '0904444444', N'Quận 12, TP.HCM', 30, N'Chuẩn');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 8 OR [PhoneNumber] = '0905555555')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (8, N'Bùi Ngọc H', '0905555555', N'Gò Vấp, TP.HCM', 130, N'Bạc');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 9 OR [PhoneNumber] = '0906666666')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (9, N'Dương Gia I', '0906666666', N'Tân Bình, TP.HCM', 260, N'Vàng');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 10 OR [PhoneNumber] = '0907777777')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (10, N'Ngô Thanh K', '0907777777', N'Bình Thạnh, TP.HCM', 95, N'Bạc');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 11 OR [PhoneNumber] = '0908888888')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (11, N'Đỗ Mỹ L', '0908888888', N'Tân Phú, TP.HCM', 15, N'Chuẩn');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 12 OR [PhoneNumber] = '0909999999')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (12, N'Trịnh Văn M', '0909999999', N'Phú Nhuận, TP.HCM', 350, N'Vàng');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 13 OR [PhoneNumber] = '0910000001')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (13, N'Hồ Diễm N', '0910000001', N'Bình Tân, TP.HCM', 520, N'Bạch Kim');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 14 OR [PhoneNumber] = '0910000002')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (14, N'Mai Anh O', '0910000002', N'Củ Chi, TP.HCM', 45, N'Chuẩn');
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 15 OR [PhoneNumber] = '0910000003')
                    INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES (15, N'Cao Thành P', '0910000003', N'Cần Giờ, TP.HCM', 180, N'Vàng');
                SET IDENTITY_INSERT [dbo].[Customers] OFF;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
