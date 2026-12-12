using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/customers: Lấy toàn bộ danh sách khách hàng từ SQL Server
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(customers);
        }

        // 2. GET /api/customers/{id}: Lấy chi tiết khách hàng theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // 3. GET /api/customers/search?keyword=...: Tìm kiếm theo tên hoặc số điện thoại
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            var trimmed = keyword.Trim();
            var result = await _context.Customers
                .AsNoTracking()
                .Where(c => EF.Functions.Like(c.CustomerName, $"%{trimmed}%")
                         || EF.Functions.Like(c.PhoneNumber, $"%{trimmed}%"))
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(result);
        }

        // 4. POST /api/customers: Thêm mới khách hàng thành viên vào CSDL
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customerName = newCustomer.CustomerName?.Trim();
            var phoneNumber = newCustomer.PhoneNumber?.Trim();

            if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            var isDuplicatePhone = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == phoneNumber);

            if (isDuplicatePhone)
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            newCustomer.CustomerId = 0; // Để SQL Server tự tăng IDENTITY(1,1)
            newCustomer.CustomerName = customerName;
            newCustomer.PhoneNumber = phoneNumber;
            newCustomer.Address = string.IsNullOrWhiteSpace(newCustomer.Address)
                ? null
                : newCustomer.Address.Trim();
            newCustomer.RewardPoints = newCustomer.RewardPoints < 0 ? 0 : newCustomer.RewardPoints;
            newCustomer.MembershipRank = string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                ? "Chuẩn"
                : newCustomer.MembershipRank.Trim();

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. PUT /api/customers/{id}: Cập nhật thông tin và hạng thẻ của khách hàng
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            var customerName = updateCustomer.CustomerName?.Trim();
            var phoneNumber = updateCustomer.PhoneNumber?.Trim();

            if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            var isDuplicatePhone = await _context.Customers
                .AnyAsync(c => c.CustomerId != id && c.PhoneNumber == phoneNumber);

            if (isDuplicatePhone)
            {
                return Conflict(new { message = "Số điện thoại này đã được sử dụng bởi khách hàng khác!" });
            }

            customer.CustomerName = customerName;
            customer.PhoneNumber = phoneNumber;
            customer.Address = string.IsNullOrWhiteSpace(updateCustomer.Address)
                ? null
                : updateCustomer.Address.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints < 0 ? 0 : updateCustomer.RewardPoints;
            customer.MembershipRank = string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
                ? "Chuẩn"
                : updateCustomer.MembershipRank.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE /api/customers/{id}: Xóa tài khoản khách hàng (chỉ Admin)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}