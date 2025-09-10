using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using OfimaiaAPI.Models;
using OfimaiaAPI.Models.DTOs;
using OfimaiaAPI.Data;
using System.ComponentModel.DataAnnotations;

namespace OfimaiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly OfimaiaDbContext _context;

        public DepartmentController(OfimaiaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtener todos los departamentos
        /// </summary>
        /// <returns>Lista completa de departamentos con todos sus campos</returns>
        /// <response code="200">Retorna la lista de departamentos</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DepartmentResponseDto>), 200)]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetAllDepartments()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .OrderBy(d => d.Name)
                .ToListAsync();

            var response = departments.Select(d => new DepartmentResponseDto
            {
                Id = d.Id,
                Name = d.Name,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt,
                EmployeeCount = d.Employees?.Count ?? 0
            }).ToList();

            return Ok(response);
        }

        // GET: api/Department/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentResponseDto>> GetDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);
            
            if (department == null)
            {
                return NotFound(new { 
                    message = $"No se encontró el departamento con ID {id}" 
                });
            }

            var response = new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = department.Employees?.Count ?? 0
            };

            return Ok(response);
        }

        // GET: api/Department/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetActiveDepartments()
        {
            var activeDepartments = await _context.Departments
                .Where(d => d.IsActive)
                .Include(d => d.Employees)
                .OrderBy(d => d.Name)
                .ToListAsync();

            var response = activeDepartments.Select(d => new DepartmentResponseDto
            {
                Id = d.Id,
                Name = d.Name,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt,
                EmployeeCount = d.Employees?.Count ?? 0
            }).ToList();

            return Ok(response);
        }

        // POST: api/Department
        [HttpPost]
        [ProducesResponseType(typeof(DepartmentResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<DepartmentResponseDto>> CreateDepartment([FromBody] CreateDepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { 
                        Field = x.Key, 
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage) 
                    });
                
                return BadRequest(new { 
                    message = "Errores de validación", 
                    errors = errors 
                });
            }

            // Verificar si ya existe un departamento con el mismo nombre
            if (await _context.Departments.AnyAsync(d => d.Name.ToLower() == departmentDto.Name.ToLower()))
            {
                return Conflict(new { 
                    message = "Ya existe un departamento con este nombre",
                    field = "Name"
                });
            }

            var department = new Department
            {
                Name = departmentDto.Name.Trim(),
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = 0
            };

            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, response);
        }

        // PUT: api/Department/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { 
                        Field = x.Key, 
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage) 
                    });
                
                return BadRequest(new { 
                    message = "Errores de validación", 
                    errors = errors 
                });
            }

            var existingDepartment = await _context.Departments.FindAsync(id);
            if (existingDepartment == null)
            {
                return NotFound(new { 
                    message = $"No se encontró el departamento con ID {id}" 
                });
            }

            // Verificar si el nombre ya existe en otro departamento
            if (await _context.Departments.AnyAsync(d => d.Id != id && d.Name.ToLower() == departmentDto.Name.ToLower()))
            {
                return Conflict(new { 
                    message = "Ya existe un departamento con este nombre",
                    field = "Name"
                });
            }

            // Actualizar propiedades
            existingDepartment.Name = departmentDto.Name.Trim();
            existingDepartment.IsActive = departmentDto.IsActive;

            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                Id = existingDepartment.Id,
                Name = existingDepartment.Name,
                IsActive = existingDepartment.IsActive,
                CreatedAt = existingDepartment.CreatedAt,
                EmployeeCount = existingDepartment.Employees?.Count ?? 0
            };

            return Ok(response);
        }

        // PATCH: api/Department/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateDepartmentStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound(new { 
                    message = $"No se encontró el departamento con ID {id}" 
                });
            }

            department.IsActive = request.IsActive;
            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = 0 // No necesitamos cargar empleados para esta operación
            };

            return Ok(response);
        }

        // DELETE: api/Department/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound(new { 
                    message = $"No se encontró el departamento con ID {id}" 
                });
            }

            // Verificar si hay empleados asignados a este departamento
            var hasEmployees = await _context.Employees.AnyAsync(e => e.DepartmentId == id);
            if (hasEmployees)
            {
                return BadRequest(new { 
                    message = "No se puede eliminar el departamento porque tiene empleados asignados. Reasigne los empleados primero.",
                    employeeCount = await _context.Employees.CountAsync(e => e.DepartmentId == id)
                });
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Department/5/soft
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound(new { 
                    message = $"No se encontró el departamento con ID {id}" 
                });
            }

            department.IsActive = false;
            await _context.SaveChangesAsync();

            var response = new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = 0 // No necesitamos cargar empleados para esta operación
            };

            return Ok(response);
        }
    }
}
