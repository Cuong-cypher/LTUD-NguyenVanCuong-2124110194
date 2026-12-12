# 🛒 Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core -- Tạp hóa Tiện lợi Minh Khang

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162) 

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm các project độc lập trong cùng một Solution:
- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) tích hợp **SQL Server** và **Entity Framework Core (Code-First)**, chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ bất đồng bộ (`async/await`) và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`).
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
- **Ngôn ngữ lập trình:** C# (.NET 8.0)
- **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core (Code-First, Migrations), LINQ, `async/await`
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
- **Môi trường phát triển:** Visual Studio 2022 / 2026, SQL Server Management Studio (SSMS)

---

## 🔐 3. Tính năng Bảo mật & Phân quyền (JWT)
Hệ thống áp dụng cơ chế xác thực không trạng thái (Stateless) với **JWT Bearer Token**:
- **Đăng nhập & Cấp phát Token (`AuthController`):** Kiểm tra tài khoản/mật khẩu từ danh sách người dùng hệ thống và trả về chuỗi JWT chứa `Claims` (`Name`, `Role`) cùng thời hạn sử dụng.
- **Bảo vệ Endpoint:** Các API nghiệp vụ (`CategoriesController`, `CustomersController`) được bảo vệ bởi `[Authorize]`. Thao tác xem dữ liệu (`GET`) cho phép cả `Admin` và `Cashier`, trong khi các thao tác thay đổi dữ liệu (`POST`, `PUT`, `DELETE`) chỉ cấp quyền cho vai trò `Admin`.
- **Quản lý Phiên trên Client (`SessionManager`):** Lưu trữ `JwtToken`, `CurrentUsername` và `CurrentRole` xuyên suốt phiên làm việc; tự động xóa dữ liệu phiên khi người dùng đăng xuất (`Logout`).
- **Phân quyền Giao diện (UI Authorization):** Tự động vô hiệu hóa (Disable) các nút thao tác nhạy cảm (`Thêm`, `Sửa`, `Xóa`) trên `FormCategoryManagement` và `FormCustomerManagement` nếu tài khoản đăng nhập không phải `Admin`.

---

## 💾 4. Tích hợp SQL Server, EF Core Code-First & Phân hệ Customers
- **Cấu hình DbContext (`SupermarketDbContext`):** Ánh xạ các thực thể (`Categories`, `Customers`, ...) sang bảng trong SQL Server, thiết lập ràng buộc dữ liệu và khởi tạo dữ liệu mẫu (`HasData` trong `OnModelCreating`).
- **EF Core Migrations:** Quản lý phiên bản lược đồ cơ sở dữ liệu và sinh bảng tự động lên SQL Server thông qua `Add-Migration` và `Update-Database`.
- **Phân hệ Khách hàng (`Customers`):**
  - **Backend (`CustomersController`):** Chuyển đổi sang truy vấn bất đồng bộ trên SQL Server qua EF Core (`ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`), hỗ trợ đầy đủ CRUD, tìm kiếm và kiểm tra trùng số điện thoại.
  - **Frontend (`FormCustomerManagement`):** Quản lý danh sách khách hàng thân thiết trên `DataGridView`, thêm/sửa/xóa, tìm kiếm và hiển thị thông báo kiểm tra hợp lệ từ API.

---

## 📂 5. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-2124110194/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # EF Core DbContext & cấu hình Code-First
│   ├── Migrations/                     # Các tệp Migration sinh bởi EF Core
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   └── Product.cs                  # Thực thể Sản phẩm
│   ├── Controllers/
│   │   ├── AuthController.cs           # Xác thực & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core)
│   │   └── ProductsController.cs       # API CRUD & Tìm kiếm Sản phẩm (EF Core)
│   ├── appsettings.json                # Cấu hình ConnectionStrings & JWT
│   └── Program.cs                      # Cấu hình dịch vụ, DbContext & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Giao diện Đăng nhập
│   ├── FormMain.cs                     # Giao diện Màn hình chính
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│   └── FormProductManagement.cs        # Giao diện Quản lý Sản phẩm (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án

🚀 6. Hướng dẫn Chạy và Kiểm thử Dự án
Bước 1: Tạo cơ sở dữ liệu bằng EF Core Migrations
Kiểm tra chuỗi kết nối SQL Server trong MiniSupermarket.API/appsettings.json.

Mở Tools > NuGet Package Manager > Package Manager Console, chọn Default project là MiniSupermarket.API.

Chạy Update-Database (hoặc tạo migration mới bằng Add-Migration rồi Update-Database) để tạo database và bảng trên SQL Server.

Bước 2: Chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.

Nhấp chuột phải vào tên Solution ở cửa sổ Solution Explorer -> chọn Properties.

Chọn Startup Project -> tích chọn Multiple startup projects.

Đặt Action cho cả MiniSupermarket.API và MiniSupermarket.WinForms thành Start, nhấn Apply -> OK.

Nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và ứng dụng WinForms.

Lưu ý: Đảm bảo BaseAddress (ví dụ https://localhost:7088/api/) trong FormCategoryManagement.cs và FormCustomerManagement.cs khớp với cổng HTTPS đang chạy của MiniSupermarket.API.

👨‍💻 7. Tác giả
Họ tên sinh viên: Nguyễn Văn Cường

Mã sinh viên: 2124110194

Lớp học phần: CCQ2411E
