using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    [Table("Customers")] // Đặt tên bảng rõ ràng trong SQL Server
    public class Customer
    {
        [Key] // Khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tăng IDENTITY(1,1)
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Tên khách hàng không được để trống!")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không vượt quá 100 ký tự")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự")]
        [Column(TypeName = "varchar(15)")] // Ánh xạ đúng kiểu VARCHAR(15) trên SQL Server
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ không vượt quá 200 ký tự")]
        public string? Address { get; set; } // Có thể để trống (NULL)

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)] // Hoặc giữ mặc định 0 qua Fluent API / SQL Server DEFAULT 0
        public int RewardPoints { get; set; } = 0;

        [StringLength(50, ErrorMessage = "Hạng thành viên không vượt quá 50 ký tự")]
        public string MembershipRank { get; set; } = "Chuẩn";

        // Quan hệ 1 - N (nếu bảng hóa đơn/đơn hàng có tham chiếu tới Customer)
        // [JsonIgnore]
        // public virtual ICollection<Order>? Orders { get; set; }
    }
}