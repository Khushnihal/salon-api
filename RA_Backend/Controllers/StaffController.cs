using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RA_Backend.Data;
using RA_Backend.Models;

namespace RA_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StaffController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/staff?salonId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Staff>>> GetStaff([FromQuery] int salonId)
        {
            if (salonId <= 0)
            {
                return BadRequest("salonId is required.");
            }

            var staff = await _context.Staff
                .AsNoTracking()
                .Where(s => s.SalonId == salonId)
                .ToListAsync();

            return Ok(staff);
        }
    }
}
