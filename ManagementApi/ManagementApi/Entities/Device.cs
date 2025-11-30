using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities
{

    [Table("dispositivo")]
    public class Device
    {
        [Key]
        [Column("device_id")]
        public string DeviceId { get; set; }

        [Column("vehiculo_id")]
        public int? VehiculoId { get; set; }

        [ForeignKey("VehiculoId")]
        public virtual Vehiculo Vehiculo { get; set; }

        [Required]
        [Column("tipo_dispositivo")]
        public string TipoDispositivo { get; set; }

        [Column("fecha_instalacion")]
        public DateTime? FechaInstalacion { get; set; }

        [Column("activo")]
        public bool Activo { get; set; }
    }
}