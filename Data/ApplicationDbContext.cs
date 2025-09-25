// File: Data/ApplicationDbContext.cs
using EventManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Data
{
    // ✨ Kiến thức mới: DbContext
    // Lớp này kế thừa từ DbContext của EF Core. Nó là đại diện cho một phiên làm việc
    // với cơ sở dữ liệu, cho phép bạn truy vấn và lưu các thực thể.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // ✨ Kiến thức mới: DbSet<T>
        // Mỗi thuộc tính DbSet<T> sẽ tương ứng với một bảng trong database.
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        // === THÊM MỚI: Khai báo DbSet cho Category ===
        public DbSet<Category> Categories { get; set; }
        // === KẾT THÚC PHẦN THÊM MỚI ===

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình các mối quan hệ giữa các bảng

            // Mối quan hệ một-nhiều: Một Category có nhiều Events
            builder.Entity<Category>()
                .HasMany(c => c.Events)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // Ngăn xóa danh mục nếu có sự kiện đang dùng

            // Mối quan hệ một-nhiều: Một Event có nhiều Attendees
            builder.Entity<Event>()
                .HasMany(e => e.Attendees)
                .WithOne(a => a.Event)
                .HasForeignKey(a => a.EventId);

            // Mối quan hệ một-nhiều: Một User (Creator) có thể tạo nhiều Events
            builder.Entity<Event>()
               .HasOne(e => e.Creator)
               .WithMany()
               .HasForeignKey(e => e.CreatorId);
        }
    }
}

