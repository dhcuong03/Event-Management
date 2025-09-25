using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManager.Data;
using EventManager.Models;

namespace EventManager.Controllers
{
    [Route("api")] // URL cơ sở là /api
    [ApiController]
    public class AttendeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AttendeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/events/{eventId}/attendees
        // Đăng ký một người tham dự vào một sự kiện
        [HttpPost("events/{eventId}/attendees")]
        public async Task<ActionResult<Attendee>> RegisterAttendee(int eventId, Attendee attendee)
        {
            // Kiểm tra xem sự kiện có tồn tại không
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound(new { message = $"Event with ID {eventId} not found." });
            }

            // Gán EventId cho người tham dự mới
            attendee.EventId = eventId;

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            // Trả về thông tin người tham dự vừa được tạo
            return CreatedAtAction(nameof(GetAttendeesForEvent), new { eventId = eventId }, attendee);
        }

        // GET: api/events/{eventId}/attendees
        // Lấy danh sách tất cả người tham dự của một sự kiện
        [HttpGet("events/{eventId}/attendees")]
        public async Task<ActionResult<IEnumerable<Attendee>>> GetAttendeesForEvent(int eventId)
        {
            // Kiểm tra xem sự kiện có tồn tại không
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound(new { message = $"Event with ID {eventId} not found." });
            }

            // Lọc danh sách người tham dự theo eventId
            var attendees = await _context.Attendees
                                          .Where(a => a.EventId == eventId)
                                          .ToListAsync();

            return attendees;
        }
    }
}
