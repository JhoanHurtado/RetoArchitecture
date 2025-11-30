using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementApi.Entities;

[Table("usuario")]
public class User
{
    [Key]
    [Column("usuario_id")]
    public Guid UsuarioId { get; set; }

    [Column("propietario_id")]
    public int? PropietarioId { get; set; }

    [ForeignKey("PropietarioId")]
    public virtual Propietario Propietario { get; set; }

    [Column("rol_id")]
    public int RolId { get; set; }

    [ForeignKey("RolId")]
    public virtual Rol Rol { get; set; }

    [Required]
    [Column("email")]
    public string Email { get; set; }

    [Required]
    [Column("password_hash")]
    public string PasswordHash { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }
}