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
    public class EmployeeController : ControllerBase
    {
        private readonly OfimaiaDbContext _context;

        public EmployeeController(OfimaiaDbContext context)
        {
            _context = context;
        }

        // GET: api/Employee
        [HttpGet]
        public async Task<ActionResult<PagedResult<Employee>>> GetAllEmployees([FromQuery] PaginationParameters parameters)
        {
            var query = _context.Employees.Include(e => e.Department).AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(parameters.Search))
            {
                query = query.Where(e => 
                    e.FirstName.Contains(parameters.Search) ||
                    e.LastName.Contains(parameters.Search) ||
                    (e.DocumentNumber != null && e.DocumentNumber.Contains(parameters.Search)) ||
                    (e.Email != null && e.Email.Contains(parameters.Search)));
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == parameters.IsActive.Value);
            }

            var total = await query.CountAsync();
            
            var employees = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var result = new PagedResult<Employee>
            {
                Items = employees,
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                Total = total
            };

            return Ok(result);
        }

        // GET: api/Employee/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);
            
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return Ok(employee);
        }

        // GET: api/Employee/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetActiveEmployees()
        {
            var activeEmployees = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.IsActive)
                .ToListAsync();
            return Ok(activeEmployees);
        }

        // GET: api/Employee/department/{departmentId}
        [HttpGet("department/{departmentId}")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByDepartment(int departmentId)
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.DepartmentId == departmentId)
                .ToListAsync();
            return Ok(employees);
        }

        // POST: api/Employee
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si ya existe un empleado con el mismo email
            if (!string.IsNullOrEmpty(employee.Email) && 
                await _context.Employees.AnyAsync(e => e.Email == employee.Email))
            {
                return Conflict("An employee with this email already exists.");
            }

            employee.CreatedAt = DateTime.Now;
            employee.IsActive = true;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        // PUT: api/Employee/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEmployee = await _context.Employees.FindAsync(id);
            if (existingEmployee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            // Verificar si el email ya existe en otro empleado
            if (!string.IsNullOrEmpty(employee.Email) && 
                await _context.Employees.AnyAsync(e => e.Id != id && e.Email == employee.Email))
            {
                return Conflict("An employee with this email already exists.");
            }

            // Actualizar propiedades
            existingEmployee.DocumentNumber = employee.DocumentNumber;
            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.HireDate = employee.HireDate;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.DepartmentId = employee.DepartmentId;
            existingEmployee.IsActive = employee.IsActive;

            await _context.SaveChangesAsync();
            return Ok(existingEmployee);
        }

        // PATCH: api/Employee/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateEmployeeStatus(int id, [FromBody] bool isActive)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            employee.IsActive = isActive;
            await _context.SaveChangesAsync();

            return Ok(employee);
        }

        // DELETE: api/Employee/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Employee/5/soft
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            employee.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok(employee);
        }
    }
}
