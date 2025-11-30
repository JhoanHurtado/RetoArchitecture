using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs;

/// <summary>
/// DTO para la respuesta de un propietario.
/// </summary>
public class PropietarioResponseDto
{
    public int PropietarioId { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }
}

/// <summary>
/// DTO para crear un nuevo propietario.
/// </summary>
public class CreatePropietarioDto
{
    [Required]
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    [EmailAddress]
    public string Email { get; set; }
}

/// <summary>
/// DTO para actualizar un propietario existente.
/// </summary>
public class UpdatePropietarioDto
{
    [Required]
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    [EmailAddress]
    public string Email { get; set; }
}
