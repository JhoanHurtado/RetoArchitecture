using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities
{

    [Table("autoridad")]
    public class Autoridad
    {
        [Key]
        [Column("autoridad_id")]
        public int AutoridadId { get; set; }

        [Required]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required]
        [Column("tipo")]
        public string Tipo { get; set; }

        [Column("contacto_principal")]
        public string ContactoPrincipal { get; set; }
    }
}