using ExamBackend.Data;
using ExamBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices()
        {
            var services = await _context.Services
                .AsNoTracking()
                .ToListAsync();

            return Ok(services);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Service>> GetServiceById(int id)
        {
            var service = await _context.Services
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service is null)
            {
                return NotFound();
            }

            return Ok(service);
        }
    }
}
