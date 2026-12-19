# 🛒 Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core -- Tạp hóa Tiện lợi Minh Khang

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm các project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) tích hợp **SQL Server** và **Entity Framework Core (Code-First)**, chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ bất đồng bộ (`async/await`) và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tổ chức theo kiến trúc **Application Shell (`FormMain` / `FormMainShell`)**, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core (Code-First, Migrations), LINQ, `async/await`
* **Cơ sở dữ liệu:** Microsoft SQL Server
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
  * Vô hiệu hóa (Disable) các nút thao tác nhạy cảm (`Thêm`, `Sửa`, `Xóa`) trên từng Form con theo đúng vai trò.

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
| **`FormProductManagement`** | `btnProduct` | Quản lý sản phẩm, giá bán, tồn kho (CRUD & tìm kiếm). |
| **`FormCustomerManagement`** | `btnCustomer` | Quản lý khách hàng thân thiết, điểm thưởng & hạng thành viên (CRUD & tìm kiếm). |
| **`FormQuickReport`** | `btnReports` | Báo cáo doanh thu nhanh theo ngày (`dtpReportDate`, `btnRunReport`), 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) và lưới hóa đơn trong ngày. |
| **`FormUserManagement`** | `btnUserManage` | Quản lý tài khoản người dùng, phân trang, tìm kiếm và khóa/mở khóa tài khoản. |

## 🛡️ 5. Bảng Phân quyền 3 Vai trò (`Admin` / `Cashier` / `Warehouse`)

| Tiêu chí / Chức năng | Admin | Cashier (Thu ngân) | Warehouse (Thủ kho) |
| :--- | :---: | :---: | :---: |
| **Màn hình mở mặc định** | `FormCategoryManagement` | `FormOrderManagement` (POS) | `FormProductManagement` |
| **Bán hàng POS & Hóa đơn (`btnPOS`)** | ✅ Hiển thị | ✅ Hiển thị | ❌ Ẩn |
| **Nhóm hàng (`btnCategory`)** | ✅ Hiển thị | ❌ Ẩn | ✅ Hiển thị |
| **Sản phẩm (`btnProduct`)** | ✅ Hiển thị | 🔒 Chỉ xem (Read-only) | ✅ Hiển thị |
| **Khách hàng (`btnCustomer`)** | ✅ Hiển thị | ✅ Hiển thị | ❌ Ẩn |
| **Báo cáo nhanh (`btnReports` - `FormQuickReport`)** | ✅ Hiển thị | ❌ Ẩn & chặn Action | ❌ Ẩn & chặn Action |
| **Quản lý người dùng (`btnUserManage`)** | ✅ Hiển thị | ❌ Ẩn | ❌ Ẩn |
| **Nút Thêm/Sửa/Xóa trên `FormCategoryManagement`** | ✅ Đầy đủ | ❌ Không truy cập | 🔒 Chỉ xem (Read-only) |
| **Nút Xóa (`btnDelete`) trên `FormProductManagement` & `FormCustomerManagement`** | ✅ Cho phép | ❌ Vô hiệu hóa | ❌ Vô hiệu hóa |

> **Cơ chế bảo vệ 3 lớp cho `FormQuickReport`:** (1) Ẩn nút `btnReports` trên Sidebar nếu vai trò khác `Admin`; (2) Chặn trực tiếp bằng `if (SessionManager.CurrentRole != "Admin")` trong `btnReports_Click`; (3) Kiểm tra lại lần cuối trong `FormQuickReport_Load`.

## 💾 6. Tích hợp SQL Server, EF Core Code-First, Migrations và phân hệ Customers

* **Cấu hình DbContext (`SupermarketDbContext`):** Ánh xạ các thực thể (`Categories`, `Products`, `Customers`, `Users`, `Orders`, `OrderDetails`, `DailyReports`) sang bảng trong SQL Server, thiết lập ràng buộc dữ liệu và khởi tạo dữ liệu mẫu (`HasData` trong `OnModelCreating`).
* **EF Core Migrations:** Quản lý phiên bản lược đồ cơ sở dữ liệu và sinh bảng tự động lên SQL Server thông qua `Add-Migration` và `Update-Database`.
* **Phân hệ Khách hàng (`Customers`):**
  * **Backend (`CustomersController`):** Truy vấn bất đồng bộ trên SQL Server qua EF Core (`ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`), hỗ trợ đầy đủ CRUD, tìm kiếm và kiểm tra trùng số điện thoại.
  * **Frontend (`FormCustomerManagement`):** Quản lý danh sách khách hàng thân thiết trên `DataGridView`, thêm/sửa/xóa, tìm kiếm và hiển thị thông báo kiểm tra hợp lệ từ API.
* **Phân hệ Báo cáo ngày (`DailyReports`):** Hỗ trợ mô hình `DailyReport`, `DailyReportDto` và `ReportsController` để tổng hợp số lượng hóa đơn, doanh thu và mặt hàng bán chạy theo ngày cho `FormQuickReport`.

## 📂 7. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-2124110194/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # EF Core DbContext & cấu hình Code-First / HasData
│   ├── DTOs/
│   │   └── DailyReportDto.cs           # DTO báo cáo doanh thu ngày
│   ├── Migrations/                     # Các tệp Migration sinh bởi EF Core
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   ├── Product.cs                  # Thực thể Sản phẩm
│   │   ├── User.cs                     # Thực thể Tài khoản người dùng
│   │   ├── Order.cs                    # Thực thể Hóa đơn
│   │   ├── OrderDetail.cs              # Thực thể Chi tiết hóa đơn
│   │   └── DailyReport.cs              # Thực thể Báo cáo doanh thu theo ngày
│   ├── Controllers/
│   │   ├── AuthController.cs           # Xác thực & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core)
│   │   ├── ProductsController.cs       # API CRUD & Tìm kiếm Sản phẩm (EF Core)
│   │   └── ReportsController.cs        # API Báo cáo doanh thu nhanh theo ngày
│   ├── appsettings.json                # Cấu hình ConnectionStrings & JWT
│   └── Program.cs                      # Cấu hình dịch vụ, DbContext & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Giao diện Đăng nhập
│   ├── FormMain.cs                     # Giao diện Khung chính (FormMainShell) & phân quyền Sidebar
│   ├── FormCategoryManagement.cs       # Form con Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Form con Quản lý Khách hàng (CRUD & Search)
│   ├── FormProductManagement.cs        # Form con Quản lý Sản phẩm (CRUD & Search)
│   ├── FormOrderManagement.cs          # Form con Bán hàng POS, Hóa đơn & In phiếu
│   ├── FormUserManagement.cs           # Form con Quản lý Tài khoản & Khóa/Mở khóa
│   └── FormQuickReport.cs              # Form con Báo cáo doanh thu nhanh (chỉ Admin)
│
└── README.md                           # Tài liệu mô tả dự án
```

## 🚀 8. Hướng dẫn Chạy và Kiểm thử Dự án

### Bước 1: Tạo cơ sở dữ liệu bằng EF Core Migrations

1. Kiểm tra chuỗi kết nối SQL Server trong `MiniSupermarket.API/appsettings.json`.
2. Mở **Tools > NuGet Package Manager > Package Manager Console**, chọn **Default project** là `MiniSupermarket.API`.
3. Chạy `Update-Database` (hoặc tạo migration mới bằng `Add-Migration` rồi `Update-Database`) để tạo database và bảng trên SQL Server.

### Bước 2: Chạy đồng thời cả 2 Project trên Visual Studio

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution ở cửa sổ **Solution Explorer** -> chọn **Properties**.
3. Chọn **Startup Project** -> tích chọn **Multiple startup projects**.
4. Đặt Action cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**, nhấn **Apply -> OK**.
5. Nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và ứng dụng WinForms.

> **Lưu ý:** Đảm bảo `BaseAddress` (ví dụ `https://localhost:7088/api/`) trong các Form WinForms khớp với cổng HTTPS đang chạy của `MiniSupermarket.API`.

## 👨‍💻 9. Tác giả

* **Họ tên sinh viên:** Nguyễn Văn Cường
* **Mã sinh viên:** 2124110194
* **Lớp học phần:** CCQ2411E
