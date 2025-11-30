using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs;

/// <summary>
/// DTO para la respuesta de una autoridad.
/// </summary>
public class AutoridadResponseDto
{
    public int AutoridadId { get; set; }
    public string Nombre { get; set; }
    public string Tipo { get; set; }
    public string ContactoPrincipal { get; set; }
}

/// <summary>
/// DTO para crear una nueva autoridad.
/// </summary>
public class CreateAutoridadDto
{
    [Required]
    public string Nombre { get; set; }
    [Required]
    public string Tipo { get; set; }
    public string ContactoPrincipal { get; set; }
}

/// <summary>
/// DTO para actualizar una autoridad existente.
/// </summary>
public class UpdateAutoridadDto
{
    [Required]
    public string Nombre { get; set; }
    [Required]
    public string Tipo { get; set; }
    public string ContactoPrincipal { get; set; }
}
