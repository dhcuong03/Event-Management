using Microsoft.AspNetCore.Identity;

namespace EventManager.Models
{
    // ✨ Kiến thức mới: ASP.NET Core Identity
    // Identity là một framework hoàn chỉnh giúp quản lý người dùng, mật khẩu, vai trò,
    // claims, tokens... Kế thừa từ IdentityUser cho phép chúng ta sử dụng tất cả
    // các tính năng mạnh mẽ đó mà không cần phải tự xây dựng từ đầu.
    public class ApplicationUser : IdentityUser
    {
        // Chúng ta có thể thêm các thuộc tính tùy chỉnh cho người dùng ở đây
        // Ví dụ: public string? FullName { get; set; }
    }
}
