using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfimaiaAPI.Models;
using OfimaiaAPI.Data;
using System.Security.Cryptography;
using System.Text;

namespace OfimaiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly OfimaiaDbContext _context;

        public TestController(OfimaiaDbContext context)
        {
            _context = context;
        }

        // POST: api/Test/create-test-user
        [HttpPost("create-test-user")]
        public async Task<ActionResult> CreateTestUser()
        {
            try
            {
                // Verificar si ya existe el usuario de prueba
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@ofimaia.com");
                if (existingUser != null)
                {
                    return Ok(new { message = "Usuario de prueba ya existe", email = "admin@ofimaia.com" });
                }

                // Crear usuario de prueba
                var testUser = new User
                {
                    Email = "admin@ofimaia.com",
                    PasswordHash = HashPassword("123456"),
                    Role = "Admin",
                    //IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(testUser);
                await _context.SaveChangesAsync();

                return Ok(new 
                { 
                    message = "Usuario de prueba creado exitosamente",
                    email = "admin@ofimaia.com",
                    password = "123456",
                    role = "Admin"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET: api/Test/users
        [HttpGet("users")]
        public async Task<ActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new 
                    {
                        u.Id,
                        u.Email,
                        u.Role,
                        u.CreatedAt
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
