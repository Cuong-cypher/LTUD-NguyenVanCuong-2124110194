using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.DTOs;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 1. GET /api/orders: Danh sách hóa đơn lọc theo ngày, thu ngân, khách hàng, mã hóa đơn
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? cashierUsername,
            [FromQuery] int? customerId,
            [FromQuery] string? orderCode,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _orderService.GetPagedAsync(fromDate, toDate, cashierUsername, customerId, orderCode, page, pageSize);
            return Ok(result);
        }

        // 2. GET /api/orders/{id}: Xem chi tiết hóa đơn kèm tên sản phẩm
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            }

            return Ok(order);
        }

        // 3. POST /api/orders: Lập hóa đơn bán hàng (CashierUsername lấy từ JWT đang đăng nhập)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cashierUsername = User.Identity?.Name ?? string.Empty;
            var result = await _orderService.CreateOrderAsync(dto, cashierUsername);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.OrderId }, result.Data);
        }
    }
}
