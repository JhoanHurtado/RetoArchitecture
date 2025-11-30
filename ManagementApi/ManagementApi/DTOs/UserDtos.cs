using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs;

/// <summary>
/// Datos para crear un nuevo usuario.
/// </summary>
public class CreateUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public int RolId { get; set; }

    public int? PropietarioId { get; set; }
}

/// <summary>
/// Datos para actualizar un usuario existente.
/// </summary>
public class UpdateUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public int RolId { get; set; }

    public int? PropietarioId { get; set; }

    public bool? Activo { get; set; }
}

/// <summary>
/// Representa la vista de un usuario devuelta por la API.
/// </summary>
public class UserResponseDto
{
    public Guid UsuarioId { get; set; }
    public string Email { get; set; }
    public string NombreRol { get; set; }
    public string? NombrePropietario { get; set; }
    public bool Activo { get; set; }
}