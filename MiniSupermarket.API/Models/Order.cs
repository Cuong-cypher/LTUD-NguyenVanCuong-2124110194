using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Mã hóa đơn không được để trống!")]
        [StringLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int TotalItems { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        public int RewardPoints { get; set; }

        [Required(ErrorMessage = "Tên thu ngân không được để trống!")]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string CashierUsername { get; set; } = string.Empty;

        // Khóa ngoại bắt buộc trỏ tới khách hàng (Khách lẻ dùng Customer mặc định)
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
