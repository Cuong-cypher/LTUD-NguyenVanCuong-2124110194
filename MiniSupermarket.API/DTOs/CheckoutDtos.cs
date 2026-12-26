namespace MiniSupermarket.API.DTOs
{
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int CustomerId { get; set; } // Khách lẻ trong dữ liệu seed có CustomerId = 4
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
