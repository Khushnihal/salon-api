using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RA_Backend.Data;
using RA_Backend.Models;

namespace RA_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/services?salonId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices([FromQuery] int salonId)
        {
            if (salonId <= 0)
            {
                return BadRequest("salonId is required.");
            }

            var services = await _context.Services
                .AsNoTracking()
                .Where(s => s.SalonId == salonId)
                .ToListAsync();

            return Ok(services);
        }
    }
}
