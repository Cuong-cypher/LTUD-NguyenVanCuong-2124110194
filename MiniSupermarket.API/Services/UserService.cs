using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.DTOs;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Services
{
    public class UserService : IUserService
    {
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Cashier",
            "Warehouse"
        };

        private readonly SupermarketDbContext _context;

        public UserService(SupermarketDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<UserResponseDto>> GetPagedAsync(
            string? keyword, string? role, bool? isActive, int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

            var query = _context.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var trimmed = keyword.Trim();
                query = query.Where(u =>
                    EF.Functions.Like(u.Username, $"%{trimmed}%") ||
                    EF.Functions.Like(u.FullName, $"%{trimmed}%"));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                var normalizedRole = NormalizeRole(role);
                if (normalizedRole != null)
                {
                    query = query.Where(u => u.Role == normalizedRole);
                }
            }

            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(u => u.UserId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => MapToResponse(u))
                .ToListAsync();

            return new PagedResultDto<UserResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.UserId == id)
                .Select(u => MapToResponse(u))
                .FirstOrDefaultAsync();
        }

        public async Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> CreateAsync(UserCreateDto dto)
        {
            var username = dto.Username.Trim();
            var fullName = dto.FullName.Trim();
            var normalizedRole = NormalizeRole(dto.Role);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName))
            {
                return (false, 400, "Tên đăng nhập và họ tên không được để trống!", null);
            }

            if (normalizedRole == null)
            {
                return (false, 400, "Vai trò chỉ được phép là Admin, Cashier hoặc Warehouse!", null);
            }

            // Kiểm tra trùng Username trước khi lưu (trả 409 Conflict)
            var exists = await _context.Users.AnyAsync(u => u.Username == username);
            if (exists)
            {
                return (false, 409, "Tên đăng nhập đã tồn tại trong hệ thống!", null);
            }

            // Băm mật khẩu bằng BCrypt trước khi lưu vào CSDL
            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FullName = fullName,
                Role = normalizedRole,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, 201, null, MapToResponse(user));
        }

        public async Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> UpdateAsync(int id, UserUpdateDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return (false, 404, "Không tìm thấy người dùng!", null);
            }

            var fullName = dto.FullName.Trim();
            var normalizedRole = NormalizeRole(dto.Role);

            if (string.IsNullOrWhiteSpace(fullName))
            {
                return (false, 400, "Họ tên không được để trống!", null);
            }

            if (normalizedRole == null)
            {
                return (false, 400, "Vai trò chỉ được phép là Admin, Cashier hoặc Warehouse!", null);
            }

            user.FullName = fullName;
            user.Role = normalizedRole;
            user.IsActive = dto.IsActive;

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }

            await _context.SaveChangesAsync();
            return (true, 200, null, MapToResponse(user));
        }

        public async Task<(bool Success, int StatusCode, string? ErrorMessage, UserResponseDto? Data)> SetActiveStatusAsync(int id, bool isActive)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return (false, 404, "Không tìm thấy người dùng!", null);
            }

            // Khóa/mở khóa tài khoản bằng cờ IsActive thay vì xóa cứng
            user.IsActive = isActive;
            await _context.SaveChangesAsync();

            return (true, 200, null, MapToResponse(user));
        }

        private static string? NormalizeRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role)) return null;
            var trimmed = role.Trim();
            return AllowedRoles.FirstOrDefault(r => r.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        }

        private static UserResponseDto MapToResponse(User u) => new()
        {
            UserId = u.UserId,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        };
    }
}
