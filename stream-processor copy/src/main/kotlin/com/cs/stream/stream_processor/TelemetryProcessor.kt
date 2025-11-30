package com.cs.stream.stream_processor

import com.cs.stream.clients.DataLakeClient
import com.cs.stream.clients.MonitoringClient
import com.cs.stream.clients.OltpClient
import com.cs.stream.models.TelemetrySignal
import com.cs.stream.models.ViolationEvent
import com.cs.stream.models.MonitoringLog
import com.fasterxml.jackson.databind.ObjectMapper
import org.slf4j.LoggerFactory
import org.springframework.beans.factory.annotation.Value
import org.springframework.data.redis.core.StringRedisTemplate
import org.springframework.kafka.annotation.KafkaListener
import org.springframework.kafka.core.KafkaTemplate
import org.springframework.stereotype.Component
import java.time.Instant

object EventTypes {
    const val PANIC_BUTTON = "PANIC_BUTTON"
    const val TELEMETRY = "TELEMETRY"
}

object AnomalyTypes {
    const val PANIC_ACTIVATED = "PanicoActivado"
    const val SPEEDING = "ExcesoVelocidad"
    const val ANOMALOUS_TEMPERATURE = "TemperaturaCargaAnomala"
}


@Component
class TelemetryProcessor(
    // Clientes y Herramientas
    private val redisTemplate: StringRedisTemplate,
    private val kafkaTemplate: KafkaTemplate<String, String>,
    private val objectMapper: ObjectMapper,
    
    // Clientes de Servicios Externos
    private val dataLakeClient: DataLakeClient,
    private val oltpClient: OltpClient,
    private val monitoringClient: MonitoringClient,

    // Configuración
    @Value("\${app.kafka.input-topic}") private val inputTopic: String,
    @Value("\${app.kafka.output-topic}") private val outputTopic: String
) {

    private val logger = LoggerFactory.getLogger(TelemetryProcessor::class.java)

    @KafkaListener(topics = ["\${app.kafka.input-topic}"], groupId = "\${spring.kafka.consumer.group-id}")
    fun processEvent(message: String) {
        try {
            val signal = objectMapper.readValue(message, TelemetrySignal::class.java)
            
            // --- 1. ALMACENAMIENTO HISTÓRICO (Primer Paso del Flujo) ---
            dataLakeClient.saveHistoricalSignal(signal) 
            
            // --- 2. PROCESAMIENTO DE REGLAS Y FLUJO CONDICIONAL ---
            val anomalyType = checkAllAnomalyRules(signal)
            
            if (anomalyType != null) {
                // Si Anomalia: Emitir acción y loguear infracción
                handleAnomalyFlow(signal, anomalyType)
            } else {
                // Si NO Anomalia: Actualizar estado y loguear flujo normal
                handleNormalFlow(signal)
            }

        } catch (e: Exception) {
            val errorLog = MonitoringLog("ERROR", message = "Fallo al procesar: ${e.message}", vehiculoId = 0, timestamp = Instant.now())
            monitoringClient.log(errorLog)
            logger.error("❌ Error crítico en el Stream Processor: {}", e.message, e)
        }
    }

    // --- Métodos de Evaluación de Reglas ---
    
    /**
     * Evalúa todas las reglas definidas (R1-R6) y retorna el tipo de anomalía.
     * Retorna null si no hay anomalía.
     */
    private fun checkAllAnomalyRules(signal: TelemetrySignal): String? {
        
        // R1: Activación del Botón de Pánico (Regla Fija)
        if (signal.eventType == EventTypes.PANIC_BUTTON) {
            return AnomalyTypes.PANIC_ACTIVATED
        }
        
        // R4: Exceso de Velocidad (Regla Dinámica: consulta Redis)
        if (signal.eventType == EventTypes.TELEMETRY) {
            val speedAnomaly = checkSpeedAnomaly(signal)
            if (speedAnomaly != null) return speedAnomaly
            
            // R3: Temperatura de Carga Anómala (Regla Dinámica: Simulación)
            val tempAnomaly = checkTemperatureAnomaly(signal)
            if (tempAnomaly != null) return tempAnomaly
            
            // [Aquí se implementarían R5 y R6: Detención y Horario Inapropiado]
        }
        
        // No hay anomalía
        return null 
    }
    
    /**
     * Implementación de la Regla de Exceso de Velocidad.
     */
    private fun checkSpeedAnomaly(signal: TelemetrySignal): String? {
        val redisKey = "mapping:device:${signal.deviceId}"
        val speedLimitString = redisTemplate.opsForValue().get(redisKey)
        val speedLimit = speedLimitString?.toDoubleOrNull() // Si es null, no hay límite configurado.
        
        if (speedLimit != null && signal.velocidad > speedLimit) {
            return AnomalyTypes.SPEEDING
        }
        return null
    }

    /**
     * Implementación de la Regla de Temperatura Anómala (Simulación).
     * Asume que los datos de temperatura están en la señal o se consultan por aparte.
     */
    private fun checkTemperatureAnomaly(signal: TelemetrySignal): String? {
        // En una implementación real, la señal TelemetrySignal incluiría la temperatura.
        // Simularemos que si la velocidad es 10, la temperatura está alta, solo para demostrar la lógica.
        val simulatedTemperature = if (signal.velocidad > 100) 100.0 else 25.0 // Valor simulado
        val tempLimit = 50.0 // Límite de temperatura simulado
        
        if (simulatedTemperature > tempLimit) {
            return AnomalyTypes.ANOMALOUS_TEMPERATURE
        }
        return null
    }

    // --- Métodos de Manejo de Flujos ---
    
    /**
     * Maneja el flujo cuando se detecta una anomalía (R1, R3, R4, etc.).
     * 
     */
    private fun handleAnomalyFlow(signal: TelemetrySignal, type: String) {
        val speedLimit = if (type == AnomalyTypes.SPEEDING) getSpeedLimit(signal.deviceId) else null

        // 1. Emitir Evento de Acción (para Action Orchestrator)
        val violation = ViolationEvent(
            deviceId = signal.deviceId,
            vehiculoId = signal.vehiculoId,
            tipoInfraccion = type,
            timestampInfraccion = Instant.now(),
            detalles = mapOf(
                "velocidadReportada" to signal.velocidad,
                "limiteAplicado" to (speedLimit ?: "N/A"),
                "lat" to signal.lat,
                "lon" to signal.lon
            )
        )
        val violationJson = objectMapper.writeValueAsString(violation)
        kafkaTemplate.send(outputTopic, violationJson)
        
        logger.warn("🚨 ANOMALÍA: {} detectada para vehiculoId {}. Evento de acción emitido a {}.", type, signal.vehiculoId, outputTopic)

        // 2. Guardar Log en Monitoring
        val logEntry = MonitoringLog(level = "ALERT", message = "ANOMALÍA: $type", vehiculoId = signal.vehiculoId, timestamp = Instant.now())
        monitoringClient.log(logEntry)
    }

    /**
     * Maneja el flujo cuando NO se detecta ninguna anomalía.
     * [Image of Diagrama de flujo normal]
     */
    private fun handleNormalFlow(signal: TelemetrySignal) {
        // 1. Actualizar Estado en OLTP
        oltpClient.updateVehicleState(signal)

        // 2. Guardar Log en Monitoring
        val logEntry = MonitoringLog(level = "INFO", message = "Telemetría normal recibida", vehiculoId = signal.vehiculoId, timestamp = Instant.now())
        monitoringClient.log(logEntry)
        
        logger.info("✅ Flujo Normal completado para vehiculoId {}. OLTP y Monitoring actualizados.", signal.vehiculoId)
    }
    
    private fun getSpeedLimit(deviceId: String): Double? {
        val redisKey = "mapping:device:$deviceId"
        return redisTemplate.opsForValue().get(redisKey)?.toDoubleOrNull()
    }
}