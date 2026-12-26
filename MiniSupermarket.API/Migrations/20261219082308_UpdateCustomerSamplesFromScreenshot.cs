using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerSamplesFromScreenshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "123 Lê Lợi, Phường Bến Nghé, TP.HCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "45 Điện Biên Phủ, Phường 25, TP.HCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "88 Nam Kỳ Khởi Nghĩa, Phường Bến Thành, TP.HCM", "Lê Minh Trí", "0977345678", 45 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "102 Quang Trung, Phường 10, TP.HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "15 Phan Xích Long, Phường 2, TP.HCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "234 Hoàng Văn Thụ, Phường 4, TP.HCM", "Đỗ Thị Mỹ Duyên", "0933678901", 210 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "312 Ba Tháng Hai, Phường 12, TP.HCM", "Hoàng Quốc Bảo", "0944789012", 15 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "56 Nguyễn Thị Thập, Phường Tân Phong, TP.HCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "79 Kinh Dương Vương, Phường An Lạc, TP.HCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "18 Hoàng Diệu, Phường 2, TP.HCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "405 Lê Văn Khương, Phường Thới An, TP.HCM", "Trương Đình Trọng", "0982123456", 30 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "123 Nguyễn Phúc, Phường Long Thạnh Mỹ, TP. Thủ Đức", "Lý Mỹ Lệ", "Bạc", "0904345678", 180 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "67 Lũy Bán Bích, Phường 8, TP.HCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "142 Phạm Thế Hiển, Phường 4, TP.HCM", "Phan Bích Thùy", "Vàng", "0936456789", 480 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "89 An Dương Vương, Phường 4, TP.HCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 });

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM [dbo].[Customers]
                    WHERE [CustomerId] = 16 AND [PhoneNumber] = '0983344555'
                ) AND NOT EXISTS (
                    SELECT 1 FROM [dbo].[Orders] WHERE [CustomerId] = 16
                )
                    DELETE FROM [dbo].[Customers] WHERE [CustomerId] = 16;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 1, TP.HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 3, TP.HCM", "Trần Thị B", "Bạc", "0918877665", 50 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "TP. Thủ Đức", "Lê Văn C", "0983344556", 10 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 5, TP.HCM", "Phạm Minh D", "Vàng", "0901111111", 220 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 7, TP.HCM", "Hoàng Thị E", "Bạch Kim", "0902222222", 480 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 10, TP.HCM", "Vũ Quốc F", "0903333333", 70 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 12, TP.HCM", "Đặng Thu G", "0904444444", 30 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Gò Vấp, TP.HCM", "Bùi Ngọc H", "Bạc", "0905555555", 130 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Tân Bình, TP.HCM", "Dương Gia I", "Vàng", "0906666666", 260 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Bình Thạnh, TP.HCM", "Ngô Thanh K", "Bạc", "0907777777", 95 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Tân Phú, TP.HCM", "Đỗ Mỹ L", "0908888888", 15 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Phú Nhuận, TP.HCM", "Trịnh Văn M", "Vàng", "0909999999", 350 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Bình Tân, TP.HCM", "Hồ Diễm N", "Bạch Kim", "0910000001", 520 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Củ Chi, TP.HCM", "Mai Anh O", "Chuẩn", "0910000002", 45 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Cần Giờ, TP.HCM", "Cao Thành P", "Vàng", "0910000003", 180 });

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [CustomerId] = 16)
                BEGIN
                    SET IDENTITY_INSERT [dbo].[Customers] ON;
                    INSERT INTO [dbo].[Customers]
                        ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank])
                    VALUES
                        (16, N'Lê Văn C', '0983344555', N'TP. Thủ Đức', 10, N'Chuẩn');
                    SET IDENTITY_INSERT [dbo].[Customers] OFF;
                END;
                """);
        }
    }
}
