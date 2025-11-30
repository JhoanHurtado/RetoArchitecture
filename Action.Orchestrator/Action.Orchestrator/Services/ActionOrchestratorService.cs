using System.Text;
using System.Text.Json;
using Action.Orchestrator.Models;

namespace Action.Orchestrator.Services
{
    // Servicio que contiene la lógica de orquestación de acciones.
    // Se encarga de llamar a los servicios externos (Notificación y DB OLTP).
    public class ActionOrchestratorService
    {
        private readonly ILogger<ActionOrchestratorService> _logger;
        private readonly HttpClient _httpClient;
        
        // HttpClient se inyecta y está configurado en Program.cs con la BaseAddress.
        public ActionOrchestratorService(ILogger<ActionOrchestratorService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        // Punto de entrada principal para ejecutar un comando de acción.
        public async Task ExecuteActionAsync(ActionCommand command)
        {
            // ID de trazabilidad para esta orquestación (Importante para debugging)
            var actionId = Guid.NewGuid().ToString(); 

            _logger.LogInformation("[{ActionId}] Iniciando orquestación para DeviceId: {DeviceId}, Tipo: {Type}", 
                                   actionId, command.DeviceId, command.AnomalyType);

            try
            {
                // Paso 1: Ejecutar la acción principal según el tipo de comando
                // Usamos el string AnomalyType para mayor flexibilidad.
                switch (command.AnomalyType.ToUpperInvariant())
                {
                    case "EXCESOVELOCIDAD":
                        await NotifyPersonnelAsync(command, actionId); // Llama al servicio 'notifica'
                        break;
                    // Aquí se pueden añadir más casos para otros tipos de anomalías
                    default:
                        _logger.LogWarning("[{ActionId}] Tipo de anomalía no manejada explícitamente: {AnomalyType}. Se procederá con la actualización de estado.", actionId, command.AnomalyType);
                        break;
                }

                // Paso 2: Ejecutar la actualización obligatoria del estado en OLTP (Paso 5 del diagrama)
                await UpdateDeviceStatusAsync(command, actionId);

                // Paso 3: Guardar el log de la acción ejecutada (Paso 7 del diagrama - Monitoring)
                LogActionToMonitoring(command, actionId, "SUCCESS");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{ActionId}] Error CRÍTICO durante la orquestación para {DeviceId}: {Message}", 
                                 actionId, command.DeviceId, ex.Message);
                LogActionToMonitoring(command, actionId, "FAILURE");
            }
        }

        // Llama al servicio de notificación.
        private async Task NotifyPersonnelAsync(ActionCommand command, string actionId)
        {
            _logger.LogInformation("[{ActionId}] Llamando a Notificación para alerta: {Message} (Severidad: {Severity})", 
                                   actionId, command.Message, command.Severity);
            
            var notificationPayload = new { device = command.DeviceId, level = command.Severity, details = command.Message };
            var content = new StringContent(JsonSerializer.Serialize(notificationPayload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("/api/notification/send", content);
                response.EnsureSuccessStatusCode(); 
                _logger.LogInformation("[{ActionId}] Notificación enviada con éxito. Estado HTTP: {Status}", actionId, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{ActionId}] ERROR al llamar al servicio de Notificación.", actionId);
                throw; 
            }
        }

        // Actualiza el estado del dispositivo en la DB OLTP.
        private async Task UpdateDeviceStatusAsync(ActionCommand command, string actionId)
        {
            _logger.LogInformation("[{ActionId}] Actualizando estado en OLTP para {DeviceId} a estado: {Severity}", 
                                   actionId, command.DeviceId, command.Severity);

            var statusPayload = new { deviceId = command.DeviceId, newStatus = command.Severity, reason = command.Message };
            var content = new StringContent(JsonSerializer.Serialize(statusPayload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PutAsync("/api/device/status", content);
                response.EnsureSuccessStatusCode();
                _logger.LogInformation("[{ActionId}] Estado OLTP actualizado con éxito. Estado HTTP: {Status}", actionId, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{ActionId}] ERROR al actualizar estado en OLTP.", actionId);
                throw;
            }
        }
        
        // Registra la acción en el sistema de Monitoring.
        private void LogActionToMonitoring(ActionCommand command, string actionId, string result)
        {
            _logger.LogInformation("[{ActionId}] LOG MONITORING | Dispositivo: {DeviceId}, Tipo: {Type}, Resultado: {Result}, Mensaje: {Message}", 
                                   actionId, command.DeviceId, command.AnomalyType, result, command.Message);
        }
    }
}