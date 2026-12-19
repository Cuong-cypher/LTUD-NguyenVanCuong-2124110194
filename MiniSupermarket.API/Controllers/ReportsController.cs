using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.DTOs;

namespace MiniSupermarket.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ReportsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/reports/daily?date=2026-12-16
        [HttpGet("daily")]
        public async Task<ActionResult<DailyReportDto>> GetDailyReport([FromQuery] DateTime? date)
        {
            var start = (date ?? DateTime.Today).Date;
            var end = start.AddDays(1);

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var bestSeller = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(d => d.Product != null ? d.Product.ProductName : $"SP #{d.ProductId}")
                .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .FirstOrDefault();

            var result = new DailyReportDto
            {
                Date = start,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(o => o.FinalAmount),
                BestSellerName = bestSeller?.Name ?? "Chưa có dữ liệu",
                BestSellerQuantity = bestSeller?.Qty ?? 0,
                Orders = orders.Select(o => new DailyReportOrderItemDto
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    CashierUsername = o.CashierUsername,
                    CustomerName = o.Customer?.CustomerName ?? "Khách lẻ",
                    TotalItems = o.TotalItems,
                    FinalAmount = o.FinalAmount
                }).ToList()
            };

            return Ok(result);
        }
    }
}
