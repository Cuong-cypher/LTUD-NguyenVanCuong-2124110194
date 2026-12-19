using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOrderOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CashierUsername = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "RewardPoints",
                value: 150);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "RewardPoints",
                value: 50);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "RewardPoints",
                value: 10);

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 4, null, "Khách lẻ", "Chuẩn", "0000000000" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "FinalAmount", "OrderCode", "OrderDate", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", 1, 213000m, "HD20261201-001", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 2, "cashier", 2, 70000m, "HD20261202-001", new DateTime(2026, 12, 2, 10, 20, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 4, "cashier02", 3, 143000m, "HD20261204-001", new DateTime(2026, 12, 4, 16, 40, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 6, "cashier01", 1, 84000m, "HD20261206-001", new DateTime(2026, 12, 6, 11, 10, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 7, "cashier02", 2, 76000m, "HD20261207-001", new DateTime(2026, 12, 7, 15, 30, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 9, "admin", 3, 36000m, "HD20261209-001", new DateTime(2026, 12, 9, 9, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 10, "cashier", 1, 330000m, "HD20261210-001", new DateTime(2026, 12, 10, 18, 15, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 12, "cashier01", 2, 27000m, "HD20261212-001", new DateTime(2026, 12, 12, 13, 20, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 14, "cashier03", 3, 56000m, "HD20261214-001", new DateTime(2026, 12, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Nguyễn Minh Khang", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Admin", "admin" },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Trần Thu Hà", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier" },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lê Hoàng Nam", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Warehouse", "warehouse" },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Phạm Thị Lan", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier01" },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Võ Quốc Bảo", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier02" },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Đặng Ngọc Mai", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier03" },
                    { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Bùi Thanh Tùng", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier04" },
                    { 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Huỳnh Mỹ Linh", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier05" },
                    { 9, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Đỗ Văn Hùng", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Warehouse", "warehouse01" },
                    { 10, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Ngô Thị Hương", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Warehouse", "warehouse02" },
                    { 11, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Trương Công Minh", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Warehouse", "warehouse03" },
                    { 12, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Hoàng Gia Huy", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Admin", "admin02" },
                    { 13, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lý Bảo Trâm", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier06" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { 14, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Phan Tấn Phát", "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Cashier", "cashier07" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 15, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Dương Thảo Vy", true, "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu", "Warehouse", "warehouse04" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 165000m, 1, 1, 1, 165000m },
                    { 2, 48000m, 1, 2, 2, 24000m },
                    { 3, 25000m, 2, 4, 5, 5000m },
                    { 4, 45000m, 2, 7, 10, 4500m },
                    { 7, 115000m, 4, 12, 1, 115000m },
                    { 8, 28000m, 4, 10, 1, 28000m },
                    { 10, 84000m, 6, 3, 2, 42000m },
                    { 11, 44000m, 7, 9, 2, 22000m },
                    { 12, 32000m, 7, 11, 1, 32000m },
                    { 15, 36000m, 9, 15, 2, 18000m },
                    { 16, 330000m, 10, 1, 2, 165000m },
                    { 18, 27000m, 12, 7, 6, 4500m },
                    { 20, 56000m, 14, 10, 2, 28000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "FinalAmount", "OrderCode", "OrderDate", "TotalItems" },
                values: new object[,]
                {
                    { 3, "cashier01", 4, 44000m, "HD20261203-001", new DateTime(2026, 12, 3, 14, 5, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "cashier", 4, 33000m, "HD20261205-001", new DateTime(2026, 12, 5, 8, 50, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 8, "cashier", 4, 58000m, "HD20261208-001", new DateTime(2026, 12, 8, 17, 25, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 11, "cashier03", 4, 20000m, "HD20261211-001", new DateTime(2026, 12, 11, 10, 45, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 13, "cashier02", 4, 30000m, "HD20261213-001", new DateTime(2026, 12, 13, 19, 5, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 15, "cashier", 4, 115000m, "HD20261215-001", new DateTime(2026, 12, 15, 20, 10, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 5, 20000m, 3, 5, 2, 10000m },
                    { 6, 24000m, 3, 8, 2, 12000m },
                    { 9, 33000m, 5, 6, 3, 11000m },
                    { 13, 25000m, 8, 13, 5, 5000m },
                    { 14, 33000m, 8, 14, 3, 11000m },
                    { 17, 20000m, 11, 4, 4, 5000m },
                    { 19, 30000m, 13, 5, 3, 10000m },
                    { 21, 115000m, 15, 12, 1, 115000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);
        }
    }
}
