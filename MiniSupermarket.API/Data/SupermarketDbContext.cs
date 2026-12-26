using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<DailyReport> DailyReports { get; set; }

        // Cấu hình mặc định precision(18, 2) cho toàn bộ các trường decimal trong SQL Server
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>()
                .HavePrecision(18, 2);
        }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding) cho Tạp hóa Tiện lợi Minh Khang
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình bảng Customers và nạp sẵn 3 khách hàng mẫu
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.CustomerId);

                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.PhoneNumber)
                    .IsRequired()
                    .HasColumnType("varchar(15)")
                    .HasMaxLength(15);

                entity.Property(e => e.Address)
                    .HasMaxLength(200);

                entity.Property(e => e.RewardPoints)
                    .HasDefaultValue(0);

                entity.Property(e => e.MembershipRank)
                    .HasMaxLength(50)
                    .HasDefaultValue("Chuẩn");

                entity.HasData(
                    new Customer
                    {
                        CustomerId = 1,
                        CustomerName = "Nguyễn Văn A",
                        PhoneNumber = "0901122334",
                        Address = "25 Đường Hai Bà Trưng, Phường Sài Gòn, TP. Hồ Chí Minh",
                        MembershipRank = "Bạc",
                        RewardPoints = 150
                    },
                    new Customer
                    {
                        CustomerId = 2,
                        CustomerName = "Trần Thị B",
                        PhoneNumber = "0918877665",
                        Address = "68 Đường Pasteur, Phường Sài Gòn, TP. Hồ Chí Minh",
                        MembershipRank = "Chuẩn",
                        RewardPoints = 50
                    },
                    new Customer
                    {
                        CustomerId = 3,
                        CustomerName = "Lê Văn C",
                        PhoneNumber = "0983344556",
                        Address = "90 Đường Cách Mạng Tháng Tám, Phường Xuân Hòa, TP. Hồ Chí Minh",
                        MembershipRank = "Chuẩn",
                        RewardPoints = 10
                    },
                    new Customer
                    {
                        CustomerId = 4,
                        CustomerName = "Khách lẻ",
                        PhoneNumber = "0000000000",
                        Address = "Mua trực tiếp tại cửa hàng",
                        MembershipRank = "Chuẩn",
                        RewardPoints = 0
                    },
                    new Customer { CustomerId = 5, CustomerName = "Phạm Minh Tuấn", PhoneNumber = "0902345671", Address = "12 Đường Lê Lợi, Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 120 },
                    new Customer { CustomerId = 6, CustomerName = "Hoàng Thị Lan Anh", PhoneNumber = "0913456782", Address = "45 Đường Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 350 },
                    new Customer { CustomerId = 7, CustomerName = "Đặng Quốc Khánh", PhoneNumber = "0934567893", Address = "78 Đường Trần Hưng Đạo, Phường Cầu Ông Lãnh, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 35 },
                    new Customer { CustomerId = 8, CustomerName = "Vũ Thị Thanh Thảo", PhoneNumber = "0945678904", Address = "19 Đường Hai Bà Trưng, Phường Tân Định, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 140 },
                    new Customer { CustomerId = 9, CustomerName = "Bùi Đức Mạnh", PhoneNumber = "0966789015", Address = "102 Đường Võ Văn Tần, Phường Xuân Hòa, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 20 },
                    new Customer { CustomerId = 10, CustomerName = "Ngô Ngọc Bích", PhoneNumber = "0977890126", Address = "55 Đường Lý Tự Trọng, Phường Bến Thành, TP. Hồ Chí Minh", MembershipRank = "Kim cương", RewardPoints = 1120 },
                    new Customer { CustomerId = 11, CustomerName = "Đỗ Văn Hải", PhoneNumber = "0988901237", Address = "88 Đường Nguyễn Đình Chiểu, Phường Bàn Cờ, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 45 },
                    new Customer { CustomerId = 12, CustomerName = "Lý Thu Trang", PhoneNumber = "0909012348", Address = "31 Đường Lê Văn Sỹ, Phường Nhiêu Lộc, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 185 },
                    new Customer { CustomerId = 13, CustomerName = "Trịnh Công Sơn", PhoneNumber = "0910123459", Address = "64 Chung cư Minh Khang, Phường Gia Định, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 410 },
                    new Customer { CustomerId = 14, CustomerName = "Phan Thị Hồng Nhung", PhoneNumber = "0931234560", Address = "14 Đường Bạch Đằng, Phường Bình Thạnh, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                    new Customer { CustomerId = 15, CustomerName = "Hồ Quốc Việt", PhoneNumber = "0942345671", Address = "27 Đường Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 110 },
                    new Customer { CustomerId = 16, CustomerName = "Mai Phương Thúy", PhoneNumber = "0973456782", Address = "09 Đường Nguyễn Hữu Thọ, Phường Tân Hưng, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 320 }
                );
            });

            // Nạp sẵn 5 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Nhu yếu phẩm & Gia vị",
                    Description = "Gạo, đường, muối, nước mắm, dầu ăn, gia vị nấu ăn"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Đồ uống & Giải khát",
                    Description = "Nước suối, nước ngọt, trà đóng chai, cà phê lon, sữa"
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Thực phẩm khô & Ăn nhanh",
                    Description = "Mì gói, bánh mì, snack, bánh quy, kẹo, đồ hộp"
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Hóa mỹ phẩm & Chăm sóc cá nhân",
                    Description = "Bột giặt, nước rửa chén, dầu gội, sữa tắm, kem đánh răng, giấy vệ sinh"
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Đồ gia dụng & Văn phòng phẩm",
                    Description = "Bóng đèn, pin, bật lửa, túi đựng rác, bút viết, tập vở"
                },
                new Category { CategoryId = 6, CategoryName = "Sữa & Chế phẩm từ sữa", Description = "Sữa tươi, sữa đặc, sữa chua, phô mai, váng sữa" },
                new Category { CategoryId = 7, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Bánh quy, kẹo dẻo, socola, hạt điều, khô gà" },
                new Category { CategoryId = 8, CategoryName = "Trà & Cà phê hòa tan", Description = "Trà túi lọc, cà phê sữa đá, ca cao, ngũ cốc dinh dưỡng" },
                new Category { CategoryId = 9, CategoryName = "Thực phẩm đông lạnh & Mát", Description = "Xúc xích, cá viên, há cảo, chả lụa, kem hộp" },
                new Category { CategoryId = 10, CategoryName = "Rau củ & Trái cây tươi", Description = "Rau ăn lá, củ quả sạch, trái cây theo mùa" },
                new Category { CategoryId = 11, CategoryName = "Thịt cá & Trứng gia cầm", Description = "Trứng gà, trứng vịt, thịt heo đóng khay, cá hộp" },
                new Category { CategoryId = 12, CategoryName = "Chăm sóc mẹ & bé", Description = "Tã giấy, khăn ướt, sữa bột trẻ em, phấn rôm" },
                new Category { CategoryId = 13, CategoryName = "Sản phẩm giấy & Vệ sinh", Description = "Giấy vệ sinh, khăn giấy hộp, màng bọc thực phẩm" },
                new Category { CategoryId = 14, CategoryName = "Đồ dùng nhà bếp tiện lợi", Description = "Ly giấy, hộp nhựa, đũa dùng 1 lần, miếng rửa chén" },
                new Category { CategoryId = 15, CategoryName = "Đồ ăn sáng & Ngũ cốc", Description = "Cháo ăn liền, phở gói, miến, yến mạch" },
                new Category { CategoryId = 16, CategoryName = "Phụ kiện & Tiện ích nhanh", Description = "Áo mưa, khẩu trang y tế, băng keo, dây sạc" }
            );

            modelBuilder.Entity<Product>().HasData(
                            new Product { ProductId = 1, Barcode = "8934563138165", ProductName = "Gạo ST25 Túi 5kg", Price = 165000, StockQuantity = 40, CategoryId = 1 },
                            new Product { ProductId = 2, Barcode = "8934563211042", ProductName = "Nước mắm Nam Ngư Đệ Nhị 900ml", Price = 24000, StockQuantity = 85, CategoryId = 1 },
                            new Product { ProductId = 3, Barcode = "8934563010119", ProductName = "Dầu ăn Tường An 1L", Price = 42000, StockQuantity = 65, CategoryId = 1 },
                            new Product { ProductId = 4, Barcode = "8934588012228", ProductName = "Nước suối Aquafina 500ml", Price = 5000, StockQuantity = 120, CategoryId = 2 },
                            new Product { ProductId = 5, Barcode = "8934588063053", ProductName = "Trà xanh Không Độ 455ml", Price = 10000, StockQuantity = 95, CategoryId = 2 },
                            new Product { ProductId = 6, Barcode = "8935049501016", ProductName = "Cà phê lon Birdy 170ml", Price = 11000, StockQuantity = 80, CategoryId = 2 },
                            new Product { ProductId = 7, Barcode = "8934563122331", ProductName = "Mì Hảo Hảo Tôm Chua Cay (Gói)", Price = 4500, StockQuantity = 200, CategoryId = 3 },
                            new Product { ProductId = 8, Barcode = "8936036021145", ProductName = "Snack Khoai Tây O'Star Vị Tảo Biển 52g", Price = 12000, StockQuantity = 75, CategoryId = 3 },
                            new Product { ProductId = 9, Barcode = "8934680011021", ProductName = "Bánh quy Cosy Marie 162g", Price = 22000, StockQuantity = 50, CategoryId = 3 },
                            new Product { ProductId = 10, Barcode = "8934868142119", ProductName = "Nước rửa chén Sunlight Chanh 750g", Price = 28000, StockQuantity = 55, CategoryId = 4 },
                            new Product { ProductId = 11, Barcode = "8934868159025", ProductName = "Kem đánh răng P/S Trà Xanh 180g", Price = 32000, StockQuantity = 60, CategoryId = 4 },
                            new Product { ProductId = 12, Barcode = "8934868112044", ProductName = "Bột giặt OMO Matic Cửa Trên 2.7kg", Price = 115000, StockQuantity = 35, CategoryId = 4 },
                            new Product { ProductId = 13, Barcode = "8935001800124", ProductName = "Bút bi Thiên Long TL-027 (Xanh)", Price = 5000, StockQuantity = 150, CategoryId = 5 },
                            new Product { ProductId = 14, Barcode = "8935001824502", ProductName = "Tập vở Campus 96 trang", Price = 11000, StockQuantity = 110, CategoryId = 5 },
                            new Product { ProductId = 15, Barcode = "8935024100218", ProductName = "Pin tiểu AA Panasonic (Vỉ 2 viên)", Price = 18000, StockQuantity = 90, CategoryId = 5 },
                            new Product { ProductId = 16, Barcode = "8934673100112", ProductName = "Sữa tươi Vinamilk 100% Có Đường 1L", Price = 36000, StockQuantity = 70, CategoryId = 6 }
            );

            // Cấu hình bảng Users, Unique Index Username và seed 15 tài khoản mẫu (mật khẩu gốc: 123456)
            const string defaultPasswordHash = "$2a$11$Eif9TBglwyoH/AOXsQgkn.DFwEWwhr9SaWg/Dnl2WeUwR9t6M.OJu";
            var seedCreatedAt = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasData(
                    new User { UserId = 1, Username = "admin", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Minh Khang", Role = "Admin", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 2, Username = "cashier", PasswordHash = defaultPasswordHash, FullName = "Trần Thu Hà", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 3, Username = "warehouse", PasswordHash = defaultPasswordHash, FullName = "Lê Hoàng Nam", Role = "Warehouse", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 4, Username = "cashier01", PasswordHash = defaultPasswordHash, FullName = "Phạm Thị Lan", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 5, Username = "cashier02", PasswordHash = defaultPasswordHash, FullName = "Võ Quốc Bảo", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 6, Username = "cashier03", PasswordHash = defaultPasswordHash, FullName = "Đặng Ngọc Mai", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 7, Username = "cashier04", PasswordHash = defaultPasswordHash, FullName = "Bùi Thanh Tùng", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 8, Username = "cashier05", PasswordHash = defaultPasswordHash, FullName = "Huỳnh Mỹ Linh", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 9, Username = "warehouse01", PasswordHash = defaultPasswordHash, FullName = "Đỗ Văn Hùng", Role = "Warehouse", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 10, Username = "warehouse02", PasswordHash = defaultPasswordHash, FullName = "Ngô Thị Hương", Role = "Warehouse", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 11, Username = "warehouse03", PasswordHash = defaultPasswordHash, FullName = "Trương Công Minh", Role = "Warehouse", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 12, Username = "admin02", PasswordHash = defaultPasswordHash, FullName = "Hoàng Gia Huy", Role = "Admin", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 13, Username = "cashier06", PasswordHash = defaultPasswordHash, FullName = "Lý Bảo Trâm", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 14, Username = "cashier07", PasswordHash = defaultPasswordHash, FullName = "Phan Tấn Phát", Role = "Cashier", IsActive = false, CreatedAt = seedCreatedAt },
                    new User { UserId = 15, Username = "warehouse04", PasswordHash = defaultPasswordHash, FullName = "Dương Thảo Vy", Role = "Warehouse", IsActive = true, CreatedAt = seedCreatedAt },
                    new User { UserId = 16, Username = "cashier08", PasswordHash = defaultPasswordHash, FullName = "Trần Minh Khôi", Role = "Cashier", IsActive = true, CreatedAt = seedCreatedAt }
                );
            });

            // Cấu hình bảng Orders, Unique Index OrderCode và seed 15 hóa đơn mẫu
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderId);
                entity.HasIndex(e => e.OrderCode).IsUnique();

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), TotalItems = 3, FinalAmount = 213000, RewardPoints = 21, CashierUsername = "cashier", CustomerId = 1 },
                    new Order { OrderId = 2, OrderCode = "HD20261202-001", CreatedDate = new DateTime(2026, 12, 2, 10, 20, 0), TotalItems = 15, FinalAmount = 70000, RewardPoints = 7, CashierUsername = "cashier", CustomerId = 2 },
                    new Order { OrderId = 3, OrderCode = "HD20261203-001", CreatedDate = new DateTime(2026, 12, 3, 14, 5, 0), TotalItems = 4, FinalAmount = 44000, RewardPoints = 4, CashierUsername = "cashier01", CustomerId = 4 },
                    new Order { OrderId = 4, OrderCode = "HD20261204-001", CreatedDate = new DateTime(2026, 12, 4, 16, 40, 0), TotalItems = 2, FinalAmount = 143000, RewardPoints = 14, CashierUsername = "cashier02", CustomerId = 3 },
                    new Order { OrderId = 5, OrderCode = "HD20261205-001", CreatedDate = new DateTime(2026, 12, 5, 8, 50, 0), TotalItems = 3, FinalAmount = 33000, RewardPoints = 3, CashierUsername = "cashier", CustomerId = 4 },
                    new Order { OrderId = 6, OrderCode = "HD20261206-001", CreatedDate = new DateTime(2026, 12, 6, 11, 10, 0), TotalItems = 2, FinalAmount = 84000, RewardPoints = 8, CashierUsername = "cashier01", CustomerId = 1 },
                    new Order { OrderId = 7, OrderCode = "HD20261207-001", CreatedDate = new DateTime(2026, 12, 7, 15, 30, 0), TotalItems = 3, FinalAmount = 76000, RewardPoints = 7, CashierUsername = "cashier02", CustomerId = 2 },
                    new Order { OrderId = 8, OrderCode = "HD20261208-001", CreatedDate = new DateTime(2026, 12, 8, 17, 25, 0), TotalItems = 8, FinalAmount = 58000, RewardPoints = 5, CashierUsername = "cashier", CustomerId = 4 },
                    new Order { OrderId = 9, OrderCode = "HD20261209-001", CreatedDate = new DateTime(2026, 12, 9, 9, 0, 0), TotalItems = 2, FinalAmount = 36000, RewardPoints = 3, CashierUsername = "admin", CustomerId = 3 },
                    new Order { OrderId = 10, OrderCode = "HD20261210-001", CreatedDate = new DateTime(2026, 12, 10, 18, 15, 0), TotalItems = 2, FinalAmount = 330000, RewardPoints = 33, CashierUsername = "cashier", CustomerId = 1 },
                    new Order { OrderId = 11, OrderCode = "HD20261211-001", CreatedDate = new DateTime(2026, 12, 11, 10, 45, 0), TotalItems = 4, FinalAmount = 20000, RewardPoints = 2, CashierUsername = "cashier03", CustomerId = 4 },
                    new Order { OrderId = 12, OrderCode = "HD20261212-001", CreatedDate = new DateTime(2026, 12, 12, 13, 20, 0), TotalItems = 6, FinalAmount = 27000, RewardPoints = 2, CashierUsername = "cashier01", CustomerId = 2 },
                    new Order { OrderId = 13, OrderCode = "HD20261213-001", CreatedDate = new DateTime(2026, 12, 13, 19, 5, 0), TotalItems = 3, FinalAmount = 30000, RewardPoints = 3, CashierUsername = "cashier02", CustomerId = 4 },
                    new Order { OrderId = 14, OrderCode = "HD20261214-001", CreatedDate = new DateTime(2026, 12, 14, 15, 0, 0), TotalItems = 2, FinalAmount = 56000, RewardPoints = 5, CashierUsername = "cashier03", CustomerId = 3 },
                    new Order { OrderId = 15, OrderCode = "HD20261215-001", CreatedDate = new DateTime(2026, 12, 15, 20, 10, 0), TotalItems = 1, FinalAmount = 115000, RewardPoints = 11, CashierUsername = "cashier", CustomerId = 4 },
                    new Order { OrderId = 16, OrderCode = "HD20261216-001", CreatedDate = new DateTime(2026, 12, 16, 18, 30, 0), TotalItems = 2, FinalAmount = 72000, RewardPoints = 7, CashierUsername = "cashier08", CustomerId = 10 }
                );
            });

            // Cấu hình bảng OrderDetails và seed 20 dòng chi tiết khớp 100% với 15 hóa đơn
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.ToTable("OrderDetails");
                entity.HasKey(e => e.OrderDetailId);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 165000, LineTotal = 165000 },
                    new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 24000, LineTotal = 48000 },
                    new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 4, Quantity = 5, UnitPrice = 5000, LineTotal = 25000 },
                    new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 7, Quantity = 10, UnitPrice = 4500, LineTotal = 45000 },
                    new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 5, Quantity = 2, UnitPrice = 10000, LineTotal = 20000 },
                    new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 8, Quantity = 2, UnitPrice = 12000, LineTotal = 24000 },
                    new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 12, Quantity = 1, UnitPrice = 115000, LineTotal = 115000 },
                    new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 10, Quantity = 1, UnitPrice = 28000, LineTotal = 28000 },
                    new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 6, Quantity = 3, UnitPrice = 11000, LineTotal = 33000 },
                    new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 3, Quantity = 2, UnitPrice = 42000, LineTotal = 84000 },
                    new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 9, Quantity = 2, UnitPrice = 22000, LineTotal = 44000 },
                    new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 11, Quantity = 1, UnitPrice = 32000, LineTotal = 32000 },
                    new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 13, Quantity = 5, UnitPrice = 5000, LineTotal = 25000 },
                    new OrderDetail { OrderDetailId = 14, OrderId = 8, ProductId = 14, Quantity = 3, UnitPrice = 11000, LineTotal = 33000 },
                    new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 15, Quantity = 2, UnitPrice = 18000, LineTotal = 36000 },
                    new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 1, Quantity = 2, UnitPrice = 165000, LineTotal = 330000 },
                    new OrderDetail { OrderDetailId = 17, OrderId = 11, ProductId = 4, Quantity = 4, UnitPrice = 5000, LineTotal = 20000 },
                    new OrderDetail { OrderDetailId = 18, OrderId = 12, ProductId = 7, Quantity = 6, UnitPrice = 4500, LineTotal = 27000 },
                    new OrderDetail { OrderDetailId = 19, OrderId = 13, ProductId = 5, Quantity = 3, UnitPrice = 10000, LineTotal = 30000 },
                    new OrderDetail { OrderDetailId = 20, OrderId = 14, ProductId = 10, Quantity = 2, UnitPrice = 28000, LineTotal = 56000 },
                    new OrderDetail { OrderDetailId = 21, OrderId = 15, ProductId = 12, Quantity = 1, UnitPrice = 115000, LineTotal = 115000 },
                    new OrderDetail { OrderDetailId = 22, OrderId = 16, ProductId = 16, Quantity = 2, UnitPrice = 36000, LineTotal = 72000 }
                );
            });

            modelBuilder.Entity<DailyReport>().HasData(
    new DailyReport { DailyReportId = 1, ReportDate = new DateTime(2026, 12, 1), TotalOrders = 1, TotalRevenue = 213000m, BestSellerName = "Sữa tươi Vinamilk 100% Có Đường 1L", BestSellerQuantity = 2, CreatedAt = new DateTime(2026, 12, 1, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 2, ReportDate = new DateTime(2026, 12, 2), TotalOrders = 2, TotalRevenue = 185000m, BestSellerName = "Mì gói Hảo Hảo Tôm Chua Cay", BestSellerQuantity = 10, CreatedAt = new DateTime(2026, 12, 2, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 3, ReportDate = new DateTime(2026, 12, 3), TotalOrders = 1, TotalRevenue = 142000m, BestSellerName = "Nước suối Aquafina 500ml", BestSellerQuantity = 6, CreatedAt = new DateTime(2026, 12, 3, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 4, ReportDate = new DateTime(2026, 12, 4), TotalOrders = 3, TotalRevenue = 320000m, BestSellerName = "Coca-Cola Lon 330ml", BestSellerQuantity = 12, CreatedAt = new DateTime(2026, 12, 4, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 5, ReportDate = new DateTime(2026, 12, 5), TotalOrders = 2, TotalRevenue = 245000m, BestSellerName = "Sữa tươi Vinamilk 100% Có Đường 1L", BestSellerQuantity = 4, CreatedAt = new DateTime(2026, 12, 5, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 6, ReportDate = new DateTime(2026, 12, 6), TotalOrders = 1, TotalRevenue = 98000m, BestSellerName = "Bánh Oreo Vani", BestSellerQuantity = 5, CreatedAt = new DateTime(2026, 12, 6, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 7, ReportDate = new DateTime(2026, 12, 7), TotalOrders = 2, TotalRevenue = 276000m, BestSellerName = "Dầu ăn Neptune Light 1L", BestSellerQuantity = 3, CreatedAt = new DateTime(2026, 12, 7, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 8, ReportDate = new DateTime(2026, 12, 8), TotalOrders = 4, TotalRevenue = 415000m, BestSellerName = "Mì gói Hảo Hảo Tôm Chua Cay", BestSellerQuantity = 15, CreatedAt = new DateTime(2026, 12, 8, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 9, ReportDate = new DateTime(2026, 12, 9), TotalOrders = 1, TotalRevenue = 135000m, BestSellerName = "Nước mắm Nam Ngư 750ml", BestSellerQuantity = 2, CreatedAt = new DateTime(2026, 12, 9, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 10, ReportDate = new DateTime(2026, 12, 10), TotalOrders = 2, TotalRevenue = 198000m, BestSellerName = "Trà xanh Không Độ 455ml", BestSellerQuantity = 8, CreatedAt = new DateTime(2026, 12, 10, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 11, ReportDate = new DateTime(2026, 12, 11), TotalOrders = 3, TotalRevenue = 362000m, BestSellerName = "Sữa tươi Vinamilk 100% Có Đường 1L", BestSellerQuantity = 6, CreatedAt = new DateTime(2026, 12, 11, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 12, ReportDate = new DateTime(2026, 12, 12), TotalOrders = 2, TotalRevenue = 224000m, BestSellerName = "Coca-Cola Lon 330ml", BestSellerQuantity = 10, CreatedAt = new DateTime(2026, 12, 12, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 13, ReportDate = new DateTime(2026, 12, 13), TotalOrders = 1, TotalRevenue = 112000m, BestSellerName = "Nước suối Aquafina 500ml", BestSellerQuantity = 8, CreatedAt = new DateTime(2026, 12, 13, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 14, ReportDate = new DateTime(2026, 12, 14), TotalOrders = 3, TotalRevenue = 289000m, BestSellerName = "Cà phê lon Highlands", BestSellerQuantity = 9, CreatedAt = new DateTime(2026, 12, 14, 17, 0, 0, DateTimeKind.Utc) },
    new DailyReport { DailyReportId = 15, ReportDate = new DateTime(2026, 12, 15), TotalOrders = 2, TotalRevenue = 258000m, BestSellerName = "Sữa tươi Vinamilk 100% Có Đường 1L", BestSellerQuantity = 5, CreatedAt = new DateTime(2026, 12, 15, 17, 0, 0, DateTimeKind.Utc) }
);
        }
    }
}