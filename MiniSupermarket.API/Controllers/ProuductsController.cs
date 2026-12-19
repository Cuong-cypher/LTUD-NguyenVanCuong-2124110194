using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Warehouse,Cashier")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/products: Lấy toàn bộ danh sách sản phẩm kèm danh mục
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 2. GET /api/products/{id}: Lấy chi tiết sản phẩm theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(product);
        }

        // 3. GET /api/products/search?keyword=...: Tìm theo tên sản phẩm hoặc mã vạch
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên sản phẩm hoặc mã vạch cần tìm!" });
            }

            var trimmed = keyword.Trim();
            var result = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => EF.Functions.Like(p.ProductName, $"%{trimmed}%")
                         || EF.Functions.Like(p.Barcode, $"%{trimmed}%"))
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(result);
        }

        // 4. POST /api/products: Thêm mới sản phẩm vào CSDL
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var barcode = newProduct.Barcode?.Trim();
            var productName = newProduct.ProductName?.Trim();

            if (string.IsNullOrWhiteSpace(barcode) || string.IsNullOrWhiteSpace(productName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == newProduct.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });
            }

            var isDuplicateBarcode = await _context.Products
                .AnyAsync(p => p.Barcode == barcode);

            if (isDuplicateBarcode)
            {
                return Conflict(new { message = "Mã vạch sản phẩm đã tồn tại!" });
            }

            newProduct.ProductId = 0;
            newProduct.Barcode = barcode;
            newProduct.ProductName = productName;
            newProduct.Price = newProduct.Price < 0 ? 0 : newProduct.Price;
            newProduct.StockQuantity = newProduct.StockQuantity < 0 ? 0 : newProduct.StockQuantity;
            newProduct.Category = null;

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 5. PUT /api/products/{id}: Cập nhật thông tin sản phẩm
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            var barcode = updateProduct.Barcode?.Trim();
            var productName = updateProduct.ProductName?.Trim();

            if (string.IsNullOrWhiteSpace(barcode) || string.IsNullOrWhiteSpace(productName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == updateProduct.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });
            }

            var isDuplicateBarcode = await _context.Products
                .AnyAsync(p => p.ProductId != id && p.Barcode == barcode);

            if (isDuplicateBarcode)
            {
                return Conflict(new { message = "Mã vạch sản phẩm đã được sử dụng bởi sản phẩm khác!" });
            }

            product.Barcode = barcode;
            product.ProductName = productName;
            product.Price = updateProduct.Price < 0 ? 0 : updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity < 0 ? 0 : updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE /api/products/{id}: Xóa sản phẩm (chỉ Admin)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}