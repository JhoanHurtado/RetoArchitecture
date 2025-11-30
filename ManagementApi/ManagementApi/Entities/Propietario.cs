using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities
{

    [Table("propietario")]
    public class Propietario
    {
        [Key]
        [Column("propietario_id")]
        public int PropietarioId { get; set; }

        [Required]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Column("telefono")]
        public string Telefono { get; set; }

        [Column("email")]
        public string Email { get; set; }
    }
}