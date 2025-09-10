using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfimaiaAPI.Data;

namespace OfimaiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly OfimaiaDbContext _context;

        public HealthController(OfimaiaDbContext context)
        {
            _context = context;
        }

        // GET: api/Health/ping
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new
            {
                Status = "OK",
                Message = "OfimaIA API is running",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0"
            });
        }

        // GET: api/Health
        [HttpGet]
        public async Task<IActionResult> Health()
        {
            try
            {
                // Verificar conexión a la base de datos
                await _context.Database.CanConnectAsync();
                
                return Ok(new
                {
                    Status = "Healthy",
                    Message = "All systems operational",
                    Database = "Connected",
                    Timestamp = DateTime.UtcNow,
                    Version = "1.0.0"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(503, new
                {
                    Status = "Unhealthy",
                    Message = "Database connection failed",
                    Database = "Disconnected",
                    Error = ex.Message,
                    Timestamp = DateTime.UtcNow,
                    Version = "1.0.0"
                });
            }
        }
    }
}
