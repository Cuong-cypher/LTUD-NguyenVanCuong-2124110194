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
                        MembershipRank = "Vàng",
                        RewardPoints = 150
                    },
                    new Customer
                    {
                        CustomerId = 2,
                        CustomerName = "Trần Thị B",
                        PhoneNumber = "0918877665",
                        MembershipRank = "Bạc",
                        RewardPoints = 50
                    },
                    new Customer
                    {
                        CustomerId = 3,
                        CustomerName = "Lê Văn C",
                        PhoneNumber = "0983344556",
                        MembershipRank = "Chuẩn",
                        RewardPoints = 10
                    }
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
                }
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
                            new Product { ProductId = 15, Barcode = "8935024100218", ProductName = "Pin tiểu AA Panasonic (Vỉ 2 viên)", Price = 18000, StockQuantity = 90, CategoryId = 5 }
            );
        }
    }
}