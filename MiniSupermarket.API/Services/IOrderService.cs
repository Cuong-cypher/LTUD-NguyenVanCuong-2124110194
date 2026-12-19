using MiniSupermarket.API.DTOs;

namespace MiniSupermarket.API.Services
{
    public interface IOrderService
    {
        Task<PagedResultDto<OrderResponseDto>> GetPagedAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? cashierUsername,
            int? customerId,
            string? orderCode,
            int page,
            int pageSize);

        Task<OrderResponseDto?> GetByIdAsync(int id);

        Task<(bool Success, int StatusCode, string? ErrorMessage, OrderResponseDto? Data)> CreateOrderAsync(
            OrderCreateDto dto,
            string cashierUsername);
    }
}
