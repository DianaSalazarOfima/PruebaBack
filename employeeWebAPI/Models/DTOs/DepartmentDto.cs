using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace OfimaiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO para crear un nuevo departamento
    /// </summary>
    public class CreateDepartmentDto
    {
        /// <summary>
        /// Nombre del departamento
        /// </summary>
        /// <example>Recursos Humanos</example>
        [Required(ErrorMessage = "El nombre del departamento es requerido")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para actualizar un departamento existente
    /// </summary>
    public class UpdateDepartmentDto
    {
        /// <summary>
        /// Nombre del departamento
        /// </summary>
        /// <example>Recursos Humanos</example>
        [Required(ErrorMessage = "El nombre del departamento es requerido")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Estado activo del departamento
        /// </summary>
        /// <example>true</example>
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// Respuesta completa del departamento con todos los campos
    /// </summary>
    public class DepartmentResponseDto
    {
        /// <summary>
        /// ID único del departamento
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }
        
        /// <summary>
        /// Nombre del departamento
        /// </summary>
        /// <example>Recursos Humanos</example>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Indica si el departamento está activo
        /// </summary>
        /// <example>true</example>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// Fecha de creación del departamento
        /// </summary>
        /// <example>2025-01-10T10:30:00Z</example>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Número de empleados asignados al departamento
        /// </summary>
        /// <example>5</example>
        public int EmployeeCount { get; set; }
    }

    public class UpdateStatusRequest
    {
        [Required(ErrorMessage = "El estado es requerido")]
        public bool IsActive { get; set; }
    }
}
