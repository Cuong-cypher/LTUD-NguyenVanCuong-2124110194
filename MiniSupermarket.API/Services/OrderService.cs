using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.DTOs;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly SupermarketDbContext _context;

        public OrderService(SupermarketDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<OrderResponseDto>> GetPagedAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? cashierUsername,
            int? customerId,
            string? orderCode,
            int page,
            int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : Math.Min(pageSize, 100);

            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                query = query.Where(o => o.CreatedDate >= start);
            }

            if (toDate.HasValue)
            {
                var endExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(o => o.CreatedDate < endExclusive);
            }

            if (!string.IsNullOrWhiteSpace(cashierUsername))
            {
                var trimmedCashier = cashierUsername.Trim();
                query = query.Where(o => EF.Functions.Like(o.CashierUsername, $"%{trimmedCashier}%"));
            }

            if (customerId.HasValue && customerId.Value > 0)
            {
                query = query.Where(o => o.CustomerId == customerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(orderCode))
            {
                var trimmedCode = orderCode.Trim();
                query = query.Where(o => EF.Functions.Like(o.OrderCode, $"%{trimmedCode}%"));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedDate)
                .ThenByDescending(o => o.OrderId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderResponseDto
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.CreatedDate,
                    TotalItems = o.TotalItems,
                    FinalAmount = o.FinalAmount,
                    CashierUsername = o.CashierUsername,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : string.Empty,
                    CustomerPhone = o.Customer != null ? o.Customer.PhoneNumber : string.Empty,
                    EarnedPoints = (int)(o.FinalAmount / 10000m)
                })
                .ToListAsync();

            return new PagedResultDto<OrderResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<OrderResponseDto?> GetByIdAsync(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return null;

            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.CreatedDate,
                TotalItems = order.TotalItems,
                FinalAmount = order.FinalAmount,
                CashierUsername = order.CashierUsername,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer?.CustomerName ?? string.Empty,
                CustomerPhone = order.Customer?.PhoneNumber ?? string.Empty,
                EarnedPoints = (int)(order.FinalAmount / 10000m),
                Details = (order.OrderDetails ?? new List<OrderDetail>())
                    .Select(d => new OrderDetailResponseDto
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductId = d.ProductId,
                        Barcode = d.Product?.Barcode ?? string.Empty,
                        ProductName = d.Product?.ProductName ?? string.Empty,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        LineTotal = d.LineTotal
                    })
                    .ToList()
            };
        }

        public async Task<(bool Success, int StatusCode, string? ErrorMessage, OrderResponseDto? Data)> CreateOrderAsync(
            OrderCreateDto dto,
            string cashierUsername)
        {
            if (dto.Items == null || dto.Items.Count == 0)
            {
                return (false, 400, "Hóa đơn phải có ít nhất 1 sản phẩm!", null);
            }

            if (dto.Items.Any(i => i.Quantity <= 0))
            {
                return (false, 400, "Số lượng sản phẩm phải lớn hơn 0!", null);
            }

            // Gộp các dòng trùng ProductId nếu có
            var groupedItems = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            // Thực hiện toàn bộ luồng bán hàng trong 1 Transaction để đảm bảo tính toàn vẹn dữ liệu
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var customer = await _context.Customers.FindAsync(dto.CustomerId);
                if (customer == null)
                {
                    await transaction.RollbackAsync();
                    return (false, 404, "Không tìm thấy khách hàng!", null);
                }

                var productIds = groupedItems.Select(i => i.ProductId).ToList();
                var products = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                var details = new List<OrderDetail>();
                var detailResponses = new List<OrderDetailResponseDto>();
                int totalItems = 0;
                decimal finalAmount = 0m;

                foreach (var item in groupedItems)
                {
                    if (!products.TryGetValue(item.ProductId, out var product))
                    {
                        await transaction.RollbackAsync();
                        return (false, 404, $"Không tìm thấy sản phẩm có mã ID = {item.ProductId}!", null);
                    }

                    // Kiểm tra tồn kho trước khi trừ
                    if (product.StockQuantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return (false, 400,
                            $"Sản phẩm '{product.ProductName}' không đủ tồn kho (còn {product.StockQuantity}, yêu cầu {item.Quantity})!",
                            null);
                    }

                    // Server tự lấy giá từ Product, không tin giá từ Client
                    decimal unitPrice = product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;

                    product.StockQuantity -= item.Quantity;
                    totalItems += item.Quantity;
                    finalAmount += lineTotal;

                    var detail = new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    };
                    details.Add(detail);

                    detailResponses.Add(new OrderDetailResponseDto
                    {
                        ProductId = product.ProductId,
                        Barcode = product.Barcode,
                        ProductName = product.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                // Tự sinh OrderCode dạng HDyyyyMMdd-xxx không trùng
                var now = DateTime.Now;
                var orderCode = await GenerateUniqueOrderCodeAsync(now);

                // Quy tắc tích điểm: 1 điểm cho mỗi 10.000đ trên FinalAmount
                int earnedPoints = (int)(finalAmount / 10000m);

                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = now,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = earnedPoints,
                    CashierUsername = string.IsNullOrWhiteSpace(cashierUsername) ? "system" : cashierUsername.Trim(),
                    CustomerId = customer.CustomerId,
                    OrderDetails = details
                };

                _context.Orders.Add(order);

                customer.RewardPoints += earnedPoints;
                customer.MembershipRank = CalculateMembershipRank(customer.RewardPoints, customer.MembershipRank);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Gán lại OrderDetailId sau khi lưu
                for (int i = 0; i < details.Count; i++)
                {
                    detailResponses[i].OrderDetailId = details[i].OrderDetailId;
                }

                var response = new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    OrderCode = order.OrderCode,
                    OrderDate = order.CreatedDate,
                    TotalItems = order.TotalItems,
                    FinalAmount = order.FinalAmount,
                    CashierUsername = order.CashierUsername,
                    CustomerId = customer.CustomerId,
                    CustomerName = customer.CustomerName,
                    CustomerPhone = customer.PhoneNumber,
                    EarnedPoints = earnedPoints,
                    Details = detailResponses
                };

                return (true, 201, null, response);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<string> GenerateUniqueOrderCodeAsync(DateTime date)
        {
            string prefix = $"HD{date:yyyyMMdd}-";
            var lastCode = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderCode.StartsWith(prefix))
                .OrderByDescending(o => o.OrderCode)
                .Select(o => o.OrderCode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.Length > prefix.Length)
            {
                if (int.TryParse(lastCode.Substring(prefix.Length), out int currentMax))
                {
                    nextNumber = currentMax + 1;
                }
            }

            string candidate = $"{prefix}{nextNumber:D3}";
            while (await _context.Orders.AsNoTracking().AnyAsync(o => o.OrderCode == candidate))
            {
                nextNumber++;
                candidate = $"{prefix}{nextNumber:D3}";
            }

            return candidate;
        }

        private static string CalculateMembershipRank(int totalPoints, string currentRank)
        {
            string newRank = totalPoints >= 1000 ? "Kim cương"
                           : totalPoints >= 300 ? "Vàng"
                           : totalPoints >= 100 ? "Bạc"
                           : "Chuẩn";

            // Hạng thành viên chỉ nâng, không hạ
            int RankLevel(string rank) => rank switch
            {
                "Kim cương" => 4,
                "Vàng" => 3,
                "Bạc" => 2,
                _ => 1
            };

            return RankLevel(newRank) >= RankLevel(currentRank) ? newRank : currentRank;
        }
    }
}
