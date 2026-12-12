using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8934563138165", 1, 165000m, "Gạo ST25 Túi 5kg", 40 },
                    { 2, "8934563211042", 1, 24000m, "Nước mắm Nam Ngư Đệ Nhị 900ml", 85 },
                    { 3, "8934588012228", 2, 5000m, "Nước suối Aquafina 500ml", 120 },
                    { 4, "8934588063053", 2, 10000m, "Trà xanh Không Độ 455ml", 95 },
                    { 5, "8934563122331", 3, 4500m, "Mì Hảo Hảo Tôm Chua Cay (Gói)", 200 },
                    { 6, "8936036021145", 3, 12000m, "Snack Khoai Tây O'Star Vị Tảo Biển 52g", 75 },
                    { 7, "8934868142119", 4, 28000m, "Nước rửa chén Sunlight Chanh 750g", 55 },
                    { 8, "8934868159025", 4, 32000m, "Kem đánh răng P/S Trà Xanh 180g", 60 },
                    { 9, "8935001800124", 5, 5000m, "Bút bi Thiên Long TL-027 (Xanh)", 150 },
                    { 10, "8935001824502", 5, 11000m, "Tập vở Campus 96 trang", 110 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);
        }
    }
}
