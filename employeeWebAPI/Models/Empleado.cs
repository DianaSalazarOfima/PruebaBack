using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OfimaiaAPI.Models
{
    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        
        [StringLength(30)]
        public string? DocumentNumber { get; set; }
        
        [Required]
        [StringLength(80)]
        public string FirstName { get; set; }
        
        [Required]
        [StringLength(80)]
        public string LastName { get; set; }
        
        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }
        
        [StringLength(30)]
        public string? Phone { get; set; }
        
        public DateTime HireDate { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }
        
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreatedAt { get; set; }

        // Navigation property
        
        [JsonIgnore]
        public virtual Department? Department { get; set; }
    }
}
