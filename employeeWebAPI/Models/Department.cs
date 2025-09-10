using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfimaiaAPI.Models
{
    [Table("Department")]
    public class Department
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        [Column("Name")]
        public string Name { get; set; } = string.Empty;
        
        [Column("IsActive")]
        public bool IsActive { get; set; }
        
        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }
        
        // Navigation property
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
