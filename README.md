# 🛒 Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core -- Tạp hóa Tiện lợi Minh Khang

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm các project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) tích hợp **SQL Server**, **Entity Framework Core (Code-First)** kết hợp **ADO.NET thuần (`Microsoft.Data.SqlClient`)**, chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ bất đồng bộ (`async/await`), Stored Procedure, giao dịch `SqlTransaction` (ACID) và cung cấp các RESTful API chuẩn hóa.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tổ chức theo kiến trúc **Application Shell (`FormMain` / `FormMainShell`)**, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.
* **`Lab05_Tiet1_AdoNet` (Console App thực hành):** Project thực hành ADO.NET căn bản (Tiết 1) và kiểm chứng cơ chế `SqlTransaction.Rollback()` (Tiết 4) trực tiếp trên SQL Server.

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0 / .NET 9.0 / .NET 11.0)
* **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core 9 (Code-First, Migrations), LINQ, `async/await`
* **ADO.NET nâng cao:** `Microsoft.Data.SqlClient`, `SqlConnection`, `SqlCommand`, `SqlParameter`, `SqlDataReader` (Connected Mode), `SqlDataAdapter` / `DataTable` (Disconnected Mode), Stored Procedure (T-SQL), `SqlTransaction` (ACID)
* **Cơ sở dữ liệu:** Microsoft SQL Server (`.\SQLEXPRESS`)
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026, SQL Server Management Studio (SSMS)

## 🔐 3. Tính năng Bảo mật & Phân quyền Hai lớp (JWT + Defense-in-Depth)

Hệ thống áp dụng cơ chế xác thực không trạng thái (Stateless) với **JWT Bearer Token** kết hợp phân quyền nhiều lớp:

* **Đăng nhập & Cấp phát Token (`AuthController`):** Kiểm tra tài khoản/mật khẩu từ danh sách người dùng hệ thống và trả về chuỗi JWT chứa `Claims` (`Name`, `Role`) cùng thời hạn sử dụng.
* **Bảo vệ Endpoint:** Các API nghiệp vụ được bảo vệ bởi `[Authorize]` và kiểm tra vai trò theo từng thao tác (`Admin`, `Cashier`, `Warehouse`).
* **Quản lý Phiên trên Client (`SessionManager`):** Lưu trữ `JwtToken`, `CurrentUsername` và `CurrentRole` xuyên suốt phiên làm việc; tự động xóa dữ liệu phiên khi người dùng đăng xuất (`Logout`).
* **Phân quyền Giao diện & Cấp Action (Defense-in-Depth):**
  * Ẩn/hiện các nút điều hướng trên Sidebar của `FormMain` (`FormMainShell`) theo `SessionManager.CurrentRole` và tự động sắp xếp lại vị trí các nút (`RearrangeSidebarButtons()`).
  * Kiểm tra lại `SessionManager.CurrentRole` trực tiếp trong sự kiện bấm nút (ví dụ `btnReports_Click`) và trong sự kiện `FormQuickReport_Load` để chặn truy cập trái phép vào dữ liệu tài chính dù có kích hoạt qua code hay UI.
  * Ẩn hoặc vô hiệu hóa (Disable) các nút thao tác nhạy cảm (`Thêm`, `Sửa`, `Xóa`) và khóa chỉ đọc ô nhập liệu trên từng Form con theo đúng vai trò.

## 🧩 4. Kiến trúc FormMainShell & Danh sách Form con động

Sau khi đăng nhập thành công tại `FormLogin`, hệ thống mở giao diện khung chính **`FormMain` (vai trò `FormMainShell`)** gồm 3 khu vực cố định:

* **Sidebar bên trái (`panelSidebar`):** Chứa các nút điều hướng phân hệ (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`) và nút Đăng xuất (`btnLogout`). Các nút được lọc hiển thị theo vai trò và tự đánh dấu trạng thái đang chọn (`HighlightActiveButton`).
* **Top Header (`panelTopHeader`):** Hiển thị tiêu đề phân hệ đang mở (`lblBreadcrumb`), lời chào người dùng (`lblUserGreeting`) và nhãn vai trò (`lblRoleBadge`).
* **Vùng nội dung động (`panelMainContent`, `Dock = Fill`):** Đóng vai trò container nhúng các Form con không viền (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`) thông qua hàm `OpenChildForm(Form childForm, string title, Button activeButton)`. Mỗi khi chuyển màn hình, Form con cũ được đóng/dọn dẹp trước khi nạp Form con mới, giúp trải nghiệm mượt mà như một ứng dụng SPA.

### Danh sách các Form con động

| Form con | Nút điều hướng | Chức năng chính |
| :--- | :--- | :--- |
| **`FormOrderManagement`** | `btnPOS` | Bán hàng tại quầy (POS), tạo đơn hàng, xem danh sách & chi tiết hóa đơn, in phiếu thanh toán. |
| **`FormCategoryManagement`** | `btnCategory` | Quản lý nhóm/danh mục hàng hóa (CRUD & tìm kiếm). |
| **`FormProductManagement`** | `btnProduct` | Quản lý sản phẩm, giá bán, tồn kho (CRUD & tìm kiếm). Với `Cashier` chỉ hiển thị chế độ chỉ đọc (`Quyền: Chỉ xem`). |
| **`FormCustomerManagement`** | `btnCustomer` | Quản lý khách hàng thân thiết, điểm thưởng & hạng thành viên (CRUD & tìm kiếm). |
| **`FormQuickReport`** | `btnReports` | Báo cáo doanh thu nhanh theo ngày (`dtpReportDate`, `btnRunReport`), 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) và lưới hóa đơn trong ngày. |
| **`FormUserManagement`** | `btnUserManage` | Quản lý tài khoản người dùng, phân trang, tìm kiếm và khóa/mở khóa tài khoản. |

## 🛡️ 5. Bảng Phân quyền 3 Vai trò (`Admin` / `Cashier` / `Warehouse`)

| Tiêu chí / Chức năng | Admin | Cashier (Thu ngân) | Warehouse (Thủ kho) |
| :--- | :---: | :---: | :---: |
| **Màn hình mở mặc định** | `FormCategoryManagement` | `FormOrderManagement` (POS) | `FormProductManagement` |
| **Bán hàng POS & Hóa đơn (`btnPOS`)** | ✅ Hiển thị | ✅ Hiển thị | ❌ Ẩn |
| **Nhóm hàng (`btnCategory`)** | ✅ Hiển thị | ❌ Ẩn | ✅ Hiển thị |
| **Sản phẩm (`btnProduct`)** | ✅ Hiển thị | 🔒 Chỉ xem (`Quyền: Chỉ xem`) | ✅ Hiển thị |
| **Khách hàng (`btnCustomer`)** | ✅ Hiển thị | ✅ Hiển thị | ❌ Ẩn |
| **Báo cáo nhanh (`btnReports` - `FormQuickReport`)** | ✅ Hiển thị | ❌ Ẩn & chặn Action | ❌ Ẩn & chặn Action |
| **Quản lý người dùng (`btnUserManage`)** | ✅ Hiển thị | ❌ Ẩn | ❌ Ẩn |
| **Nút Thêm/Sửa/Xóa trên `FormCategoryManagement`** | ✅ Đầy đủ | ❌ Không truy cập | 🔒 Chỉ xem (Read-only) |
| **Nút Thêm/Sửa/Xóa trên `FormProductManagement`** | ✅ Đầy đủ | 🚫 Ẩn hoàn toàn & khóa chỉ đọc ô nhập (`ApplyRolePermissions`) | ✅ Thêm/Sửa (`btnDelete` vô hiệu hóa) |
| **Nút Xóa (`btnDelete`) trên `FormCustomerManagement`** | ✅ Cho phép | ❌ Vô hiệu hóa | ❌ Không truy cập |

> **Cơ chế bảo vệ 3 lớp cho `FormQuickReport`:** (1) Ẩn nút `btnReports` trên Sidebar nếu vai trò khác `Admin`; (2) Chặn trực tiếp bằng `if (SessionManager.CurrentRole != "Admin")` trong `btnReports_Click`; (3) Kiểm tra lại lần cuối trong `FormQuickReport_Load`.

## 💾 6. Tích hợp SQL Server, EF Core Code-First & Migrations

* **Cấu hình DbContext (`SupermarketDbContext`):**
  * Ánh xạ các thực thể (`Categories`, `Products`, `Customers`, `Users`, `Orders`, `OrderDetails`, `DailyReports`) sang bảng trong SQL Server và khởi tạo dữ liệu mẫu (`HasData` trong `OnModelCreating`).
  * Thiết lập mặc định `decimal(18, 2)` toàn cục qua `ConfigureConventions` (`HavePrecision(18, 2)`) để xử lý triệt để cảnh báo precision/scale trên `DailyReport.TotalRevenue`.
* **EF Core Migrations mới nhất:**
  * `UpdateOrdersCreatedDateAndRewardPoints`: Đổi tên cột `OrderDate` → `CreatedDate` (`RenameColumn`, không mất dữ liệu cũ) và thêm cột `RewardPoints` trên bảng `Orders` (cùng seed điểm thưởng cho 16 hóa đơn mẫu). Tên property `OrderDate` trên các DTO được giữ nguyên để tương thích hoàn toàn với `MiniSupermarket.WinForms`.
  * `FixFirstFourCustomersData`: Bổ sung địa chỉ cho 4 khách hàng đầu (`CustomerId = 1..4`) và đồng bộ `MembershipRank` khớp quy tắc điểm thưởng (`ID 1`: `Bạc`, `ID 2`: `Chuẩn`).
* **Phân hệ Khách hàng (`Customers`):** CRUD bất đồng bộ qua EF Core (`CustomersController`, `FormCustomerManagement`), tìm kiếm và kiểm tra trùng số điện thoại.
* **Phân hệ Báo cáo ngày (`DailyReports`):** Tổng hợp số lượng hóa đơn, doanh thu và mặt hàng bán chạy theo ngày cho `FormQuickReport` qua `GET /api/reports/daily`.

## ⚡ 7. Buổi 5 — ADO.NET Nâng cao, Stored Procedure & Giao dịch POS (ACID)

* **Console App thực hành (`Lab05_Tiet1_AdoNet`):** Gồm menu điều hướng (`Program.cs`) cho 4 bài:
  * `Bai1_DemSanPham_Scalar.cs`: Đếm tổng số mặt hàng bằng `ExecuteScalar()`.
  * `Bai2_CapNhatTonKho_NonQuery.cs`: Cập nhật tồn kho an toàn bằng `ExecuteNonQuery()` + `SqlParameter` (`SqlDbType.Int`).
  * `Bai3_DocDanhSach_DataReader.cs`: Duyệt danh sách sản phẩm bằng `SqlDataReader` (`ExecuteReader()`).
  * `Bai4_ThucHanhTransaction_Rollback.cs`: Kiểm chứng cơ chế `SqlTransaction.Rollback()` khi phát sinh lỗi hết kho.
* **API Tra cứu Barcode & `DataTable` (`AdoProductController`):**
  * `GET /api/ado-products/barcode/{barcode}`: Tra cứu mã vạch siêu tốc (Connected Mode — `SqlDataReader`).
  * `GET /api/ado-products/disconnected-cache`: Tải danh sách lưu đệm trên RAM (Disconnected Mode — `SqlDataAdapter` + `DataTable`).
  * `GET /api/ado-products/filter-stock?minStock=50`: Lọc sản phẩm tồn kho thấp.
  * `GET /api/ado-products/count-by-category`: Thống kê số lượng sản phẩm theo từng danh mục bằng `DataTable`.
* **Stored Procedure & Báo cáo doanh thu (`Lab05_StoredProcedures.sql`, `ReportsController`):**
  * Tạo 3 Stored Procedure trên SQL Server: `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts` (sử dụng trực tiếp cột `CreatedDate` và `RewardPoints` của bảng `Orders`).
  * Bổ sung 3 endpoint dùng `CommandType.StoredProcedure` + `SqlDataReader` (`[AllowAnonymous]` để kiểm thử nhanh trên Swagger):
    * `GET /api/reports/revenue-by-cashier`
    * `GET /api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31`
    * `GET /api/reports/top-5-selling-products`
* **API Thanh toán POS & Hủy đơn (`CheckoutController`):**
  * `POST /api/checkout`: Thực hiện chuỗi 4 thao tác trong 1 `SqlTransaction` — tạo `Orders` (`OUTPUT INSERTED.OrderId`), kiểm tra tồn kho, thêm `OrderDetails` + trừ tồn kho `Products`, và cộng `RewardPoints` ở `Customers`. Mua vượt tồn kho hoặc lỗi sẽ tự động `Rollback()` và trả `400 BadRequest`.
  * `DELETE /api/checkout/cancel/{orderId}`: Hủy hóa đơn, hoàn trả tồn kho, trừ lại điểm thưởng (không để âm) và xóa `OrderDetails` → `Orders` trong `SqlTransaction`.
* **Tổ chức DTO nhất quán:** Toàn bộ DTO của Buổi 5 (`ProductLookupDto`, `CashierRevenueDto`, `TopSellingProductDto`, `CartItemCheckoutDto`, `CheckoutRequestDto`) được đặt tại `MiniSupermarket.API/DTOs/`.

## 📂 8. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
LTUD-NguyenVanCuong-2124110194/
│
├── Lab05_Tiet1_AdoNet/                 # Console App thực hành ADO.NET (Tiết 1 & Tiết 4)
│   ├── Exercises/
│   │   ├── Bai1_DemSanPham_Scalar.cs
│   │   ├── Bai2_CapNhatTonKho_NonQuery.cs
│   │   ├── Bai3_DocDanhSach_DataReader.cs
│   │   └── Bai4_ThucHanhTransaction_Rollback.cs
│   ├── Lab05_Tiet1_AdoNet.csproj
│   └── Program.cs
│
├── MiniSupermarket.API/                # Dự án Backend Web API (.NET 9.0)
│   ├── Data/
│   │   ├── SupermarketDbContext.cs     # EF Core DbContext, ConfigureConventions & HasData
│   │   └── Lab05_StoredProcedures.sql  # Script tạo 3 Stored Procedure Buổi 5
│   ├── DTOs/
│   │   ├── ProductLookupDto.cs         # DTO tra cứu sản phẩm (ADO.NET)
│   │   ├── CashierRevenueDto.cs        # DTO báo cáo thu ngân & Top 5 sản phẩm bán chạy
│   │   └── CheckoutDtos.cs             # DTO giỏ hàng & thanh toán POS
│   ├── Migrations/                     # Các tệp Migration sinh bởi EF Core
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   ├── Product.cs                  # Thực thể Sản phẩm
│   │   ├── User.cs                     # Thực thể Tài khoản người dùng
│   │   ├── Order.cs                    # Thực thể Hóa đơn (CreatedDate, RewardPoints)
│   │   ├── OrderDetail.cs              # Thực thể Chi tiết hóa đơn
│   │   └── Report.cs                   # Thực thể DailyReport
│   ├── Controllers/
│   │   ├── AuthController.cs           # Xác thực & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core)
│   │   ├── ProuductsController.cs      # API CRUD & Tìm kiếm Sản phẩm (EF Core)
│   │   ├── OrdersController.cs         # API Hóa đơn (EF Core)
│   │   ├── UsersController.cs          # API Tài khoản người dùng (EF Core)
│   │   ├── ReportsController.cs        # Báo cáo ngày (EF Core) & 3 API Stored Procedure
│   │   ├── AdoProductController.cs     # API Barcode & DataTable (ADO.NET thuần)
│   │   └── CheckoutController.cs       # API Thanh toán POS & Hủy đơn (SqlTransaction)
│   ├── Services/
│   │   └── OrderService.cs             # Nghiệp vụ hóa đơn & tính hạng thành viên
│   ├── appsettings.json                # Cấu hình ConnectionStrings & JWT
│   └── Program.cs                      # Cấu hình dịch vụ, DbContext & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms (.NET 8.0)
│   ├── FormLogin.cs                    # Giao diện Đăng nhập
│   ├── FormMain.cs                     # Giao diện Khung chính (FormMainShell) & phân quyền Sidebar
│   ├── FormCategoryManagement.cs       # Form con Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Form con Quản lý Khách hàng (CRUD & Search)
│   ├── FormProductManagement.cs        # Form con Quản lý Sản phẩm (Cashier ẩn Thêm/Sửa/Xóa)
│   ├── FormOrderManagement.cs          # Form con Bán hàng POS, Hóa đơn & In phiếu
│   ├── FormUserManagement.cs           # Form con Quản lý Tài khoản & Khóa/Mở khóa
│   └── FormQuickReport.cs              # Form con Báo cáo doanh thu nhanh (chỉ Admin)
│
└── README.md                           # Tài liệu mô tả dự án
```

## 🚀 9. Hướng dẫn Chạy và Kiểm thử Dự án

### Bước 1: Tạo/cập nhật cơ sở dữ liệu bằng EF Core Migrations

1. Kiểm tra chuỗi kết nối SQL Server trong `MiniSupermarket.API/appsettings.json` (hiện cấu hình dùng `.\SQLEXPRESS`, database `NguyenVanCuong-MiniSupermarketDb`, `Trusted_Connection=True`).
2. Mở **Tools > NuGet Package Manager > Package Manager Console**, chọn **Default project** là `MiniSupermarket.API`.
3. Chạy `Update-Database` để tạo database và áp dụng toàn bộ migration mới nhất.

### Bước 2: Tạo Stored Procedures cho Buổi 5 (SSMS)

1. Mở tệp `MiniSupermarket.API/Data/Lab05_StoredProcedures.sql` bằng **SSMS**.
2. Chọn đúng database **`NguyenVanCuong-MiniSupermarketDb`** rồi bấm **Execute (`F5`)**.
3. Kiểm tra nhanh bằng truy vấn:
   ```sql
   USE [NguyenVanCuong-MiniSupermarketDb];
   GO
   EXEC sp_GetRevenueByCashier;
   EXEC sp_GetRevenueByDateRange '2026-12-01', '2026-12-31';
   EXEC sp_GetTop5SellingProducts;
   ```

### Bước 3: Chạy đồng thời API & WinForms trên Visual Studio

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution ở cửa sổ **Solution Explorer** -> chọn **Properties**.
3. Chọn **Startup Project** -> tích chọn **Multiple startup projects**.
4. Đặt Action cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**, nhấn **Apply -> OK**.
5. Nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI tại `https://localhost:7088/swagger`) và ứng dụng WinForms.

### Bước 4: Chạy Console App thực hành `Lab05_Tiet1_AdoNet`

```powershell
dotnet run --project Lab05_Tiet1_AdoNet
```
*(Nếu chưa thấy project này trong Solution Explorer, chạy `dotnet sln Mini-SuperMarket-nguyenvancuong.sln add Lab05_Tiet1_AdoNet/Lab05_Tiet1_AdoNet.csproj` hoặc Add > Existing Project trong Visual Studio).*

> **Lưu ý:** Đảm bảo `BaseAddress` (ví dụ `https://localhost:7088/api/`) trong các Form WinForms khớp với cổng HTTPS đang chạy của `MiniSupermarket.API`.

## 👨‍💻 10. Tác giả

* **Họ tên sinh viên:** Nguyễn Văn Cường
* **Mã sinh viên:** 2124110194
* **Lớp học phần:** CCQ2411E
