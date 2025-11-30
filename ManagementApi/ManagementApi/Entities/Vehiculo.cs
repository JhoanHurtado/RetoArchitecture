using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities
{

    [Table("vehiculo")]
    public class Vehiculo
    {
        [Key]
        [Column("vehiculo_id")]
        public int VehiculoId { get; set; }

        [Column("propietario_id")]
        public int? PropietarioId { get; set; }

        [ForeignKey("PropietarioId")]
        public virtual Propietario Propietario { get; set; }

        [Required]
        [Column("placa")]
        public string Placa { get; set; }

        [Required]
        [Column("tipo")]
        public string Tipo { get; set; }

        [Column("ultimo_estado", TypeName = "jsonb")]
        public string UltimoEstado { get; set; }
    }
}