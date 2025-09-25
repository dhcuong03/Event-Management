using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventManager.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // Mối quan hệ với người dùng (Creator)
        public string? CreatorId { get; set; }
        public ApplicationUser? Creator { get; set; }

        // === SỬA LỖI: Tạm thời cho phép CategoryId có thể null ===
        // Dấu "?" cho phép cột này được để trống (NULL) trong database,
        // giải quyết xung đột với dữ liệu cũ.
        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
        // === KẾT THÚC PHẦN SỬA LỖI ===

        public ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();
    }
}

