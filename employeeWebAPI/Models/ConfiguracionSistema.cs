using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfimaiaAPI.Models
{
    [Table("ConfiguracionSistema")]
    public class ConfiguracionSistema
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Parametro { get; set; }
        
        [StringLength(500)]
        public string? Valor { get; set; }
        
        [StringLength(1000)]
        public string? Descripcion { get; set; }
        
        public DateTime FechaCreacion { get; set; }
        
        public DateTime? FechaModificacion { get; set; }
    }
}
