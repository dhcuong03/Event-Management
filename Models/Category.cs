using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventManager.Models
{
    // Đây là class định nghĩa cấu trúc cho bảng Categories trong database.
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục là bắt buộc.")]
        [MaxLength(100)]
        public string Name { get; set; }

        // Navigation property: Một danh mục có thể có nhiều sự kiện.
        // Điều này giúp EF Core hiểu mối quan hệ giữa các bảng.
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
