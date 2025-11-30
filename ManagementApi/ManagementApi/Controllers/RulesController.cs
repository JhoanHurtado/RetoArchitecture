using System.Security.Claims;
using ManagementApi.DTOs;
using ManagementApi.Services;
using ManagementApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers
{
    /// <summary>
    /// Endpoints para la gestión de reglas de negocio.
    /// </summary>
    [ApiController]
    [Route("management/v1/rules")]
    [Authorize]
    public class RulesController : ControllerBase
    {
        private readonly RuleService _ruleService;
        private readonly IUserRepository _userRepository;
        private readonly IVehiculoRepository _vehiculoRepository;

        public RulesController(RuleService ruleService, IUserRepository userRepository, IVehiculoRepository vehiculoRepository)
        {
            _ruleService = ruleService;
            _userRepository = userRepository;
            _vehiculoRepository = vehiculoRepository;
        }

        /// <summary>
        /// Publica una regla nueva o modificada en el sistema.
        /// </summary>
        /// <remarks>
        /// Este endpoint es exclusivo para la aplicación móvil. Valida la regla y la publica asíncronamente en Kafka.
        /// El cuerpo de la solicitud debe contener la definición completa de la regla.
        /// </remarks>
        /// <param name="ruleDto">La definición de la regla a publicar.</param>
        [HttpPost]
        [Authorize(Policy = "MobileRuleManager")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PostRule([FromBody] RuleDto ruleDto)
        {
            // --- Lógica de Autorización de Propiedad ---
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Claim de usuario inválido.");
            }

            var currentUser = await _userRepository.GetByIdAsync(userId);
            var vehicle = await _vehiculoRepository.GetByIdAsync(ruleDto.VehiculoId);

            if (vehicle == null)
            {
                return NotFound($"Vehículo con ID {ruleDto.VehiculoId} no encontrado.");
            }

            // Permitir si el usuario es ADMIN o si el PropietarioId del usuario coincide con el PropietarioId del vehículo.
            bool isOwner = currentUser?.PropietarioId != null && currentUser.PropietarioId == vehicle.PropietarioId;
            bool isAdmin = User.IsInRole("ADMIN");

            if (!isOwner && !isAdmin)
            {
                return Forbid("No tiene permisos para modificar las reglas de este vehículo.");
            }
            
            await _ruleService.CreateOrUpdateRuleAsync(ruleDto);
            return Accepted();
        }
    }
}