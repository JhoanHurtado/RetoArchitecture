using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs;

/// <summary>
/// DTO para la respuesta de un vehículo.
/// </summary>
public class VehiculoResponseDto
{
    public int VehiculoId { get; set; }
    public int? PropietarioId { get; set; }
    public string Placa { get; set; }
    public string Tipo { get; set; }
    public string UltimoEstado { get; set; }
}

/// <summary>
/// DTO para crear un nuevo vehículo.
/// </summary>
public class CreateVehiculoDto
{
    public int? PropietarioId { get; set; }
    [Required]
    public string Placa { get; set; }
    [Required]
    public string Tipo { get; set; }
}

/// <summary>
/// DTO para actualizar un vehículo existente.
/// </summary>
public class UpdateVehiculoDto
{
    public int? PropietarioId { get; set; }
    [Required]
    public string Placa { get; set; }
    [Required]
    public string Tipo { get; set; }
}
