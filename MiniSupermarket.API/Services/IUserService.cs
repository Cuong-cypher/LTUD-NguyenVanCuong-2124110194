using MiniSupermarket.API.DTOs;

namespace MiniSupermarket.API.Services
{
    public interface IUserService
    {
        Task<PagedResultDto<UserResponseDto>> GetPagedAsync(string? keyword, string? role, bool? isActive, int page, int pageSize);
        Task<UserResponseDto?> GetByIdAsync(int id);
        Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> CreateAsync(UserCreateDto dto);
        Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> UpdateAsync(int id, UserUpdateDto dto);
        Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> SetActiveStatusAsync(int id, bool isActive);
    }
}
