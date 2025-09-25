using EventManager.Data;
using EventManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // === NÂNG CẤP: GET api/events với chức năng Lọc và Tìm kiếm ===
        [HttpGet]
        [AllowAnonymous] // Cho phép cả người dùng chưa đăng nhập xem danh sách sự kiện
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents(
            [FromQuery] string? name,
            [FromQuery] int? categoryId,
            [FromQuery] string? location,
            [FromQuery] DateTime? date)
        {
            // Bắt đầu với một IQueryable để xây dựng truy vấn động
            var query = _context.Events
                .Include(e => e.Creator)
                .Include(e => e.Category) // Lấy cả thông tin Category
                .AsQueryable();

            // 1. Lọc theo tên sự kiện (tìm kiếm gần đúng)
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(e => e.Name.Contains(name));
            }

            // 2. Lọc theo danh mục
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            // 3. Lọc theo địa điểm
            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(e => e.Location.Contains(location));
            }

            // 4. Lọc theo ngày (chỉ lấy các sự kiện diễn ra trong ngày đó)
            if (date.HasValue)
            {
                // So sánh phần Date của StartDate và EndDate
                query = query.Where(e => e.StartDate.Date <= date.Value.Date && e.EndDate.Date >= date.Value.Date);
            }

            // Sắp xếp các sự kiện theo ngày bắt đầu gần nhất
            var events = await query.OrderBy(e => e.StartDate).ToListAsync();
            return Ok(events);
        }
        // === KẾT THÚC PHẦN NÂNG CẤP ===


        // GET: api/events/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            var @event = await _context.Events
                .Include(e => e.Attendees)
                .Include(e => e.Creator)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (@event == null)
            {
                return NotFound();
            }

            return @event;
        }

        // PUT: api/events/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvent(int id, Event eventData)
        {
            if (id != eventData.Id)
            {
                return BadRequest();
            }

            // Kiểm tra CategoryId có tồn tại không
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == eventData.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Category không hợp lệ.");
            }

            var existingEvent = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (existingEvent == null)
            {
                return NotFound("Event not found.");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && existingEvent.CreatorId != currentUserId)
            {
                return Forbid();
            }

            eventData.CreatorId = existingEvent.CreatorId;
            _context.Entry(eventData).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventExists(id)) { return NotFound(); } else { throw; }
            }

            return NoContent();
        }

        // POST: api/events
        [HttpPost]
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<ActionResult<Event>> PostEvent(Event @event)
        {
            // Kiểm tra CategoryId có tồn tại không
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == @event.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Category không hợp lệ.");
            }

            var creatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(creatorId))
            {
                return Unauthorized("Cannot identify user from token.");
            }

            @event.CreatorId = creatorId;
            _context.Events.Add(@event);
            await _context.SaveChangesAsync();

            var eventToReturn = await _context.Events
                                      .Include(e => e.Creator)
                                      .Include(e => e.Category)
                                      .FirstOrDefaultAsync(e => e.Id == @event.Id);

            return CreatedAtAction(nameof(GetEvent), new { id = @event.Id }, eventToReturn);
        }

        // DELETE: api/events/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && @event.CreatorId != currentUserId)
            {
                return Forbid();
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}

