using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 1, TP.HCM", "0900123456", 150 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 3, TP.HCM", "Bạc", "0911887766", 50 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "TP. Thủ Đức", "Chuẩn", "0988334455", 10 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Thủ Đức", "0900000001", 100 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Gò Vấp", "Vàng", "0900000002", 500 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "Quận 1", "Thường", "0900000003", 50 });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Bình Thạnh", "Phạm Thị D", "Kim cương", "0900000004", 1000 },
                    { 5, "Quận 3", "Hoàng Văn E", "Bạc", "0900000005", 200 }
                });
        }
    }
}
