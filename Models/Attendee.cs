using System.ComponentModel.DataAnnotations;

namespace EventManager.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress] // Kiểm tra định dạng email
        public string Email { get; set; }

        // ✨ Kiến thức mới: Foreign Key (Khóa ngoại)
        // Thuộc tính này sẽ tạo ra một cột "EventId" trong bảng Attendees.
        // Nó dùng để liên kết một người tham dự với một sự kiện cụ thể.
        public int EventId { get; set; }

        // Navigation Property: Cho biết Attendee này thuộc về Event nào.
        public Event? Event { get; set; }
    }
}

