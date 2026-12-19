using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedAllEntitiesOver15MinhKhang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Sữa & Chế phẩm từ sữa", "Sữa tươi, sữa đặc, sữa chua, phô mai, váng sữa" },
                    { 7, "Bánh kẹo & Đồ ăn vặt", "Bánh quy, kẹo dẻo, socola, hạt điều, khô gà" },
                    { 8, "Trà & Cà phê hòa tan", "Trà túi lọc, cà phê sữa đá, ca cao, ngũ cốc dinh dưỡng" },
                    { 9, "Thực phẩm đông lạnh & Mát", "Xúc xích, cá viên, há cảo, chả lụa, kem hộp" },
                    { 10, "Rau củ & Trái cây tươi", "Rau ăn lá, củ quả sạch, trái cây theo mùa" },
                    { 11, "Thịt cá & Trứng gia cầm", "Trứng gà, trứng vịt, thịt heo đóng khay, cá hộp" },
                    { 12, "Chăm sóc mẹ & bé", "Tã giấy, khăn ướt, sữa bột trẻ em, phấn rôm" },
                    { 13, "Sản phẩm giấy & Vệ sinh", "Giấy vệ sinh, khăn giấy hộp, màng bọc thực phẩm" },
                    { 14, "Đồ dùng nhà bếp tiện lợi", "Ly giấy, hộp nhựa, đũa dùng 1 lần, miếng rửa chén" },
                    { 15, "Đồ ăn sáng & Ngũ cốc", "Cháo ăn liền, phở gói, miến, yến mạch" },
                    { 16, "Phụ kiện & Tiện ích nhanh", "Áo mưa, khẩu trang y tế, băng keo, dây sạc" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 5, "12 Đường Lê Lợi", "Phạm Minh Tuấn", "Bạc", "0902345671", 120 },
                    { 6, "45 Đường Nguyễn Huệ", "Hoàng Thị Lan Anh", "Vàng", "0913456782", 350 },
                    { 7, "78 Hẻm 2 Trần Hưng Đạo", "Đặng Quốc Khánh", "Chuẩn", "0934567893", 35 },
                    { 8, "19 Đường Hai Bà Trưng", "Vũ Thị Thanh Thảo", "Bạc", "0945678904", 140 },
                    { 9, "102 Khu phố 3", "Bùi Đức Mạnh", "Chuẩn", "0966789015", 20 },
                    { 10, "55 Đường Lý Thường Kiệt", "Ngô Ngọc Bích", "Kim cương", "0977890126", 1120 },
                    { 11, "88 Đường Quang Trung", "Đỗ Văn Hải", "Chuẩn", "0988901237", 45 },
                    { 12, "31 Đường Phan Chu Trinh", "Lý Thu Trang", "Bạc", "0909012348", 185 },
                    { 13, "64 Chung cư Minh Khang", "Trịnh Công Sơn", "Vàng", "0910123459", 410 },
                    { 14, "14 Đường Cách Mạng Tháng 8", "Phan Thị Hồng Nhung", "Chuẩn", "0931234560", 15 },
                    { 15, "27 Đường Nguyễn Trãi", "Hồ Quốc Việt", "Bạc", "0942345671", 110 },
                    { 16, "09 Hẻm 5 Võ Thị Sáu", "Mai Phương Thúy", "Vàng", "0973456782", 320 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 16, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Trần Minh Khôi", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier08" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "FinalAmount", "OrderCode", "OrderDate", "TotalItems" },
                values: new object[] { 16, "cashier08", 10, 72000m, "HD20261216-001", new DateTime(2026, 12, 16, 18, 30, 0, 0, DateTimeKind.Unspecified), 2 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 16, "8934673100112", 6, 36000m, "Sữa tươi Vinamilk 100% Có Đường 1L", 70 });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 22, 72000m, 16, 16, 2, 36000m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);
        }
    }
}
