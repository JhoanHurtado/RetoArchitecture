using System.ComponentModel.DataAnnotations;

namespace ManagementApi.DTOs
{
    /// <summary>
    /// Define una regla de negocio para ser publicada en Kafka.
    /// </summary>
    public class RuleDto
    {
        /// <summary>Identificador único de la regla.</summary>
        /// <remarks>Dejar en null o 0 para crear una nueva regla. Proporcionar el ID para actualizar una existente.</remarks>
        /// <example>123</example>
        public int? RuleId { get; set; }

        /// <summary>ID del vehículo al que aplica la regla.</summary>
        /// <example>101</example>
        [Required]
        public int VehiculoId { get; set; }

        /// <summary>Nombre descriptivo de la regla.</summary>
        /// <example>Exceso de Velocidad en Zona Urbana</example>
        [Required]
        public string Name { get; set; }

        /// <summary>Tipo de evento que la regla evalúa.</summary>
        /// <example>TELEMETRY</example>
        [Required]
        public string EventType { get; set; }

        /// <summary>Condición lógica que dispara la regla.</summary>
        /// <example>velocidad > 80 AND zona == 'URBANA'</example>
        [Required]
        public string Condition { get; set; }

        /// <summary>Comando de acción a emitir si la regla se cumple.</summary>
        /// <example>NOTIFY_SUPERVISOR</example>
        [Required]
        public string ActionCommand { get; set; }

        /// <summary>Nivel de severidad de la alerta generada.</summary>
        /// <example>CRITICAL</example>
        [Required]
        public string SeverityLevel { get; set; }

        /// <summary>Indica si la regla está activa o no.</summary>
        /// <example>true</example>
        [Required]
        public bool IsActive { get; set; }
    }

}