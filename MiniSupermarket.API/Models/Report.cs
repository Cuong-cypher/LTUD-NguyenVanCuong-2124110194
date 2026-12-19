namespace MiniSupermarket.API.Models
{
    public class DailyReport
    {
        public int DailyReportId { get; set; }
        public DateTime ReportDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? BestSellerName { get; set; }
        public int BestSellerQuantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
