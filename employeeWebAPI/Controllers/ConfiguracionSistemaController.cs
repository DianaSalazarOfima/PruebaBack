using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using OfimaiaAPI.Models;
using OfimaiaAPI.Data;
using System.ComponentModel.DataAnnotations;

namespace OfimaiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConfiguracionSistemaController : ControllerBase
    {
        private readonly OfimaiaDbContext _context;

        public ConfiguracionSistemaController(OfimaiaDbContext context)
        {
            _context = context;
        }

        // GET: api/ConfiguracionSistema/test (endpoint público para pruebas)
        [HttpGet("test")]
        [AllowAnonymous]
        public IActionResult TestEndpoint()
        {
            return Ok(new { message = "Endpoint público funcionando", timestamp = DateTime.UtcNow });
        }

        // GET: api/ConfiguracionSistema/jwt-test (endpoint para probar JWT)
        [HttpGet("jwt-test")]
        public IActionResult JwtTestEndpoint()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var user = HttpContext.User;
            
            return Ok(new { 
                message = "JWT funcionando correctamente",
                authHeader = authHeader,
                isAuthenticated = user.Identity?.IsAuthenticated ?? false,
                userName = user.Identity?.Name,
                claims = user.Claims.Select(c => new { c.Type, c.Value }).ToList(),
                timestamp = DateTime.UtcNow 
            });
        }

        // GET: api/ConfiguracionSistema
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConfiguracionSistema>>> GetAllConfigurations()
        {
            var configurations = await _context.ConfiguracionSistema.ToListAsync();
            return Ok(configurations);
        }

        // GET: api/ConfiguracionSistema/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ConfiguracionSistema>> GetConfiguration(int id)
        {
            var configuration = await _context.ConfiguracionSistema.FindAsync(id);
            
            if (configuration == null)
            {
                return NotFound($"Configuration with ID {id} not found.");
            }
            return Ok(configuration);
        }

        // GET: api/ConfiguracionSistema/parameter/{parametro}
        [HttpGet("parameter/{parametro}")]
        public async Task<ActionResult<ConfiguracionSistema>> GetConfigurationByParameter(string parametro)
        {
            var configuration = await _context.ConfiguracionSistema
                .FirstOrDefaultAsync(c => c.Parametro == parametro);
            
            if (configuration == null)
            {
                return NotFound($"Configuration with parameter '{parametro}' not found.");
            }
            return Ok(configuration);
        }

        // POST: api/ConfiguracionSistema
        [HttpPost]
        public async Task<ActionResult<ConfiguracionSistema>> CreateConfiguration([FromBody] ConfiguracionSistema configuration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si ya existe una configuración con el mismo parámetro
            if (await _context.ConfiguracionSistema.AnyAsync(c => c.Parametro == configuration.Parametro))
            {
                return Conflict("A configuration with this parameter already exists.");
            }

            configuration.FechaCreacion = DateTime.Now;

            _context.ConfiguracionSistema.Add(configuration);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetConfiguration), new { id = configuration.Id }, configuration);
        }

        // PUT: api/ConfiguracionSistema/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateConfiguration(int id, [FromBody] ConfiguracionSistema configuration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingConfiguration = await _context.ConfiguracionSistema.FindAsync(id);
            if (existingConfiguration == null)
            {
                return NotFound($"Configuration with ID {id} not found.");
            }

            // Verificar si el parámetro ya existe en otra configuración
            if (await _context.ConfiguracionSistema.AnyAsync(c => c.Id != id && c.Parametro == configuration.Parametro))
            {
                return Conflict("A configuration with this parameter already exists.");
            }

            // Actualizar propiedades
            existingConfiguration.Parametro = configuration.Parametro;
            existingConfiguration.Valor = configuration.Valor;
            existingConfiguration.Descripcion = configuration.Descripcion;
            existingConfiguration.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(existingConfiguration);
        }

        // PATCH: api/ConfiguracionSistema/5/value
        [HttpPatch("{id}/value")]
        public async Task<IActionResult> UpdateConfigurationValue(int id, [FromBody] UpdateValueRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var configuration = await _context.ConfiguracionSistema.FindAsync(id);
            if (configuration == null)
            {
                return NotFound($"Configuration with ID {id} not found.");
            }

            configuration.Valor = request.Valor;
            configuration.FechaModificacion = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(configuration);
        }

        // DELETE: api/ConfiguracionSistema/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfiguration(int id)
        {
            var configuration = await _context.ConfiguracionSistema.FindAsync(id);
            if (configuration == null)
            {
                return NotFound($"Configuration with ID {id} not found.");
            }

            _context.ConfiguracionSistema.Remove(configuration);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // DTO para actualizar solo el valor
    public class UpdateValueRequest
    {
        [StringLength(500)]
        public string? Valor { get; set; }
    }
}
