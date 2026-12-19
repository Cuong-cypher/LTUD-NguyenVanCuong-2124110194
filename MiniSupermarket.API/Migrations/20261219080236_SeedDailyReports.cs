using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedDailyReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DailyReports",
                columns: new[] { "DailyReportId", "BestSellerName", "BestSellerQuantity", "CreatedAt", "ReportDate", "TotalOrders", "TotalRevenue" },
                values: new object[,]
                {
                    { 1, "Sữa tươi Vinamilk 100% Có Đường 1L", 2, new DateTime(2026, 12, 1, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 213000m },
                    { 2, "Mì gói Hảo Hảo Tôm Chua Cay", 10, new DateTime(2026, 12, 2, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 185000m },
                    { 3, "Nước suối Aquafina 500ml", 6, new DateTime(2026, 12, 3, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 142000m },
                    { 4, "Coca-Cola Lon 330ml", 12, new DateTime(2026, 12, 4, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 320000m },
                    { 5, "Sữa tươi Vinamilk 100% Có Đường 1L", 4, new DateTime(2026, 12, 5, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 245000m },
                    { 6, "Bánh Oreo Vani", 5, new DateTime(2026, 12, 6, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 98000m },
                    { 7, "Dầu ăn Neptune Light 1L", 3, new DateTime(2026, 12, 7, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 276000m },
                    { 8, "Mì gói Hảo Hảo Tôm Chua Cay", 15, new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 415000m },
                    { 9, "Nước mắm Nam Ngư 750ml", 2, new DateTime(2026, 12, 9, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 135000m },
                    { 10, "Trà xanh Không Độ 455ml", 8, new DateTime(2026, 12, 10, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 198000m },
                    { 11, "Sữa tươi Vinamilk 100% Có Đường 1L", 6, new DateTime(2026, 12, 11, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 362000m },
                    { 12, "Coca-Cola Lon 330ml", 10, new DateTime(2026, 12, 12, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 224000m },
                    { 13, "Nước suối Aquafina 500ml", 8, new DateTime(2026, 12, 13, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 112000m },
                    { 14, "Cà phê lon Highlands", 9, new DateTime(2026, 12, 14, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 289000m },
                    { 15, "Sữa tươi Vinamilk 100% Có Đường 1L", 5, new DateTime(2026, 12, 15, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 258000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DailyReports",
                keyColumn: "DailyReportId",
                keyValue: 15);
        }
    }
}
