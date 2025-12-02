using ManagementApi.DTOs;
using ManagementApi.Services; // Asegúrate de que el servicio de dispositivo esté aquí
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

/// <summary>
/// Endpoints para la gestión de dispositivos.
/// </summary>
[ApiController]
[Route("management/v1/devices")]
[Authorize(Roles = "ADMINISTRATOR")]
public class DevicesController : ControllerBase
{
    private readonly DeviceService _deviceService;

    public DevicesController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    /// <summary>
    /// Obtiene una lista de todos los dispositivos.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDevices()
    {
        var devices = await _deviceService.GetAllDevicesAsync();
        return Ok(devices);
    }

    /// <summary>
    /// Registra un nuevo dispositivo en el sistema.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceDto createDeviceDto)
    {
        var device = await _deviceService.CreateDeviceAsync(createDeviceDto);
        if (device == null)
        {
            return BadRequest("No se pudo crear el dispositivo.");
        }

        return CreatedAtAction(nameof(GetDeviceById), new { id = device.DeviceId }, device); // Corregido
    }

    /// <summary>
    /// Obtiene los detalles de un dispositivo específico por su ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDeviceById(string id)
    {
        var device = await _deviceService.GetDeviceByIdAsync(id);
        if (device == null) return NotFound();
        return Ok(device);
    }

    /// <summary>
    /// Actualiza un dispositivo existente.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDevice(string id, [FromBody] UpdateDeviceDto updateDeviceDto)
    {
        var device = await _deviceService.UpdateDeviceAsync(id, updateDeviceDto);
        if (device == null)
        {
            return NotFound();
        }

        return Ok(device); // Corregido
    }

    /// <summary>
    /// Elimina un dispositivo del sistema.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDevice(string id)
    {
        var success = await _deviceService.DeleteDeviceAsync(id);
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}