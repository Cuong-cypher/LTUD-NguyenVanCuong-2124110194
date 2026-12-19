using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.DTOs
{
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    }

    public class UserCreateDto
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;
    }

    public class UserUpdateDto
    {
        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;

        // Chỉ cập nhật mật khẩu nếu người dùng nhập mới
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu mới tối thiểu 6 ký tự")]
        public string? NewPassword { get; set; }
    }

    public class UserStatusDto
    {
        public bool IsActive { get; set; }
    }

    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
