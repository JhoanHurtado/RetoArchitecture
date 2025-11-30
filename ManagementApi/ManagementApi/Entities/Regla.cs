using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities
{

    [Table("regla")]
    public class Regla
    {
        [Key]
        [Column("regla_id")]
        public int ReglaId { get; set; }

        [Column("vehiculo_id")]
        public int VehiculoId { get; set; }

        [ForeignKey("VehiculoId")]
        public virtual Vehiculo Vehiculo { get; set; }

        [Required]
        [Column("nombre_regla")]
        public string NombreRegla { get; set; }

        [Required]
        [Column("tipo_evento")]
        public string TipoEvento { get; set; }

        [Required]
        [Column("condicion", TypeName = "jsonb")]
        public string Condicion { get; set; }

        [Required]
        [Column("acciones", TypeName = "jsonb")]
        public string Acciones { get; set; }

        [Column("activa")]
        public bool Activa { get; set; }

        [Column("ultima_sincronizacion_kafka")]
        public DateTime? UltimaSincronizacionKafka { get; set; }
    }
}