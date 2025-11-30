using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs;

/// <summary>
/// DTO para crear o actualizar un dispositivo.
/// </summary>
public class CreateDeviceDto
{
    /// <summary>Identificador único del hardware del dispositivo (IMEI, Serial, etc.).</summary>
    [Required]
    public string DeviceId { get; set; }

    /// <summary>ID del vehículo al que está asociado.</summary>
    public int? VehiculoId { get; set; }

    /// <summary>Tipo de dispositivo (GPS, CAMARA, etc.).</summary>
    [Required]
    public string TipoDispositivo { get; set; }
}

/// <summary>
/// DTO para actualizar un dispositivo existente.
/// </summary>
public class UpdateDeviceDto
{
    /// <summary>ID del vehículo al que está asociado.</summary>
    public int? VehiculoId { get; set; }

    /// <summary>Tipo de dispositivo (GPS, CAMARA, etc.).</summary>
    [Required]
    public string TipoDispositivo { get; set; }
}

/// <summary>
/// DTO para la respuesta de un dispositivo.
/// </summary>
public class DeviceResponseDto
{
    public string DeviceId { get; set; }
    public int? VehiculoId { get; set; }
    public string TipoDispositivo { get; set; }
    public bool Activo { get; set; }
}