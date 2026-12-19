namespace MiniSupermarket.API.DTOs
{
    public class DailyReportDto
    {
        public DateTime Date { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSellerName { get; set; } = "Chưa có dữ liệu";
        public int BestSellerQuantity { get; set; }
        public List<DailyReportOrderItemDto> Orders { get; set; } = new();
    }

    public class DailyReportOrderItemDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
    }
}
