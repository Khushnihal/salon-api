using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RA_Backend.Data;
using RA_Backend.Models;

namespace RA_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentsController(AppDbContext context)
        {
            _context = context;
        }

        // DTO used when creating an appointment
        public class CreateAppointmentDto
        {
            public int SalonId { get; set; }
            public int ServiceId { get; set; }
            public int? StaffId { get; set; }
            public DateTime Date { get; set; }
            public TimeSpan StartTime { get; set; }
            public string CustomerName { get; set; } = null!;
            public string CustomerPhone { get; set; } = null!;
        }


        // DTO used when listing appointments (for admin view)
        public class AppointmentListDto
        {
            public int Id { get; set; }
            public string SalonName { get; set; } = null!;
            public string ServiceName { get; set; } = null!;
            public string? StaffName { get; set; }
            public DateTime Date { get; set; }
            public TimeSpan StartTime { get; set; }
            public string CustomerName { get; set; } = null!;
            public string CustomerPhone { get; set; } = null!;
            public string Status { get; set; } = null!;
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<ActionResult<Appointment>> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            // If a specific staff is selected, check conflicts
            if (dto.StaffId.HasValue)
            {
                bool exists = await _context.Appointments.AnyAsync(a =>
                    a.StaffId == dto.StaffId &&
                    a.Date == dto.Date.Date &&
                    a.StartTime == dto.StartTime
                );

                if (exists)
                {
                    return Conflict("This staff is already booked for that time slot.");
                }
            }

            var appointment = new Appointment
            {
                SalonId = dto.SalonId,
                ServiceId = dto.ServiceId,
                StaffId = dto.StaffId,
                Date = dto.Date.Date,
                StartTime = dto.StartTime,
                CustomerName = dto.CustomerName,
                CustomerPhone = dto.CustomerPhone,
                Status = "Booked"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

        // GET: api/appointments/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> GetById(int id)
        {
            var appt = await _context.Appointments
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appt == null) return NotFound();
            return Ok(appt);
        }

        // GET: api/appointments?date=2025-12-15, salonId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentListDto>>> GetAppointments([FromQuery] DateTime? date, [FromQuery] int? salonId)
        {
            var query = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Salon)
                .Include(a => a.Service)
                .Include(a => a.Staff)
                .AsQueryable();

            if (date.HasValue)
            {
                var d = date.Value.Date;
                query = query.Where(a => a.Date == d);
            }

            if (salonId.HasValue && salonId.Value > 0)
            {
                query = query.Where(a => a.SalonId == salonId.Value);
            }

            var list = await query
                .OrderBy(a => a.Date)
                .ThenBy(a => a.StartTime)
                .Select(a => new AppointmentListDto
                {
                    Id = a.Id,
                    SalonName = a.Salon != null ? a.Salon.Name : string.Empty,
                    ServiceName = a.Service != null ? a.Service.Name : string.Empty,
                    StaffName = a.Staff != null ? a.Staff.Name : null,
                    Date = a.Date,
                    StartTime = a.StartTime,
                    CustomerName = a.CustomerName,
                    CustomerPhone = a.CustomerPhone,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(list);
        }

        // PATCH: api/appointments/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var appt = await _context.Appointments.FindAsync(id);
            if (appt == null) return NotFound();

            // Optional: validate allowed values
            var allowed = new[] { "Booked", "Completed", "Cancelled" };
            if (!allowed.Contains(status))
            {
                return BadRequest("Invalid status value.");
            }

            appt.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
