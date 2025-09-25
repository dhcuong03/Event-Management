using EventManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetupController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<SetupController> _logger;

        public SetupController(RoleManager<IdentityRole> roleManager, ILogger<SetupController> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        // POST: /api/setup/seedroles
        // API này dùng để khởi tạo các vai trò cơ bản trong hệ thống.
        // ✨ Quan trọng: Trong thực tế, endpoint này cần được bảo mật cẩn thận
        // và chỉ nên được gọi một lần khi triển khai ứng dụng.
        [HttpPost]
        [Route("seedroles")]
        public async Task<IActionResult> SeedRoles()
        {
            // Danh sách các vai trò chúng ta muốn có
            var roles = new List<string> { "Admin", "Organizer", "Attendee" };

            foreach (var roleName in roles)
            {
                // Kiểm tra xem vai trò đã tồn tại chưa
                var roleExists = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    // Nếu chưa tồn tại, tạo mới
                    var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

                    if (!result.Succeeded)
                    {
                        _logger.LogError($"Error creating role {roleName}");
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new { Status = "Error", Message = $"Error creating role {roleName}." });
                    }
                }
            }

            return Ok(new { Status = "Success", Message = "Roles seeded successfully!" });
        }
    }
}
