using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.DTOs
{
    public class OrderDetailCreateDto
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0!")]
        public int Quantity { get; set; }
    }

    public class OrderCreateDto
    {
        [Required(ErrorMessage = "Vui lòng chọn khách hàng!")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Giỏ hàng không được để trống!")]
        [MinLength(1, ErrorMessage = "Hóa đơn phải có ít nhất 1 sản phẩm!")]
        public List<OrderDetailCreateDto> Items { get; set; } = new();
    }

    public class OrderDetailResponseDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public int EarnedPoints { get; set; }
        public List<OrderDetailResponseDto> Details { get; set; } = new();
    }
}
