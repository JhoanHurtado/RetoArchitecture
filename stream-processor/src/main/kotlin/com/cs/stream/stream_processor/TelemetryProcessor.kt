package com.cs.stream.stream_processor

import com.cs.stream.stream_processor.clients.DataLakeClient
import com.cs.stream.stream_processor.clients.MonitoringClient
import com.cs.stream.stream_processor.clients.OltpClient
import com.cs.stream.stream_processor.validator.ValidationResult
import com.cs.stream.stream_processor.validator.TelemetryValidator
import com.cs.stream.stream_processor.models.*
import com.fasterxml.jackson.databind.ObjectMapper
import io.micrometer.core.instrument.MeterRegistry
import org.slf4j.LoggerFactory
import org.springframework.beans.factory.annotation.Value
import org.springframework.data.redis.core.StringRedisTemplate
import org.springframework.kafka.annotation.KafkaListener
import org.springframework.kafka.core.KafkaTemplate
import org.springframework.stereotype.Component
import java.time.Instant
import java.time.Duration

object EventTypes {
    const val PANIC_BUTTON = "PANIC_BUTTON"
    const val TELEMETRY = "TELEMETRY"
}

object AnomalyTypes {
    const val PANIC_ACTIVATED = "PanicoActivado"
    const val SPEEDING = "ExcesoVelocidad"
    const val ANOMALOUS_TEMPERATURE = "TemperaturaCargaAnomala"
    const val UNPLANNED_STOP = "DetencionNoPlaneada"
}


@Component
class TelemetryProcessor(
    // Clientes y Herramientas
    private val validator: TelemetryValidator,
    private val redisTemplate: StringRedisTemplate,
    private val kafkaTemplate: KafkaTemplate<String, String>,
    private val objectMapper: ObjectMapper,
    private val meterRegistry: MeterRegistry,

    // Clientes de Servicios Externos
    private val dataLakeClient: DataLakeClient,
    private val oltpClient: OltpClient,
    private val monitoringClient: MonitoringClient,

    // Configuración de Tópicos
    @Value("\${app.kafka.output-processed-topic}") private val processedTopic: String,
    @Value("\${app.kafka.output-alert-topic}") private val alertTopic: String,
    @Value("\${app.kafka.output-dlq-topic}") private val dlqTopic: String
) {

    private val logger = LoggerFactory.getLogger(TelemetryProcessor::class.java)

    @KafkaListener(topics = ["\${app.kafka.input-topic}"], groupId = "\${spring.kafka.consumer.group-id}")
    fun processEvent(rawMessage: String) {
        // Proceso 1: Deserialización y Proceso 2: Validación Crítica
        val validationResult = validator.validate(rawMessage)

        if (validationResult !is ValidationResult.Success) {
            val failure = validationResult as ValidationResult.Failure
            meterRegistry.counter("events.processed", "status", "validation_failed").increment()
            handleProcessingFailure(rawMessage, failure.reason)
            return
        }

        val signal = validationResult.signal

        try {
            // Proceso 3: Deduplicación
            if (isDuplicate(signal)) {
                logger.warn("🗑️ Evento duplicado descartado para deviceId: {}. Timestamp: {}", signal.deviceId, signal.timestamp)
                meterRegistry.counter("events.processed", "status", "deduplicated").increment()
                // Opcional: registrar en monitoringClient
                return
            }

            // Proceso 4: Enriquecimiento
            val enrichedEvent = enrichEvent(signal)

            // Almacenamiento en Data Lake (todos los eventos limpios)
            dataLakeClient.saveHistoricalSignal(enrichedEvent)

            // Proceso 5: Aplicación de Reglas de Negocio
            val anomalyType = checkAllAnomalyRules(signal)

            // Actualizar el estado de movimiento del vehículo para la próxima evaluación
            updateVehicleMovementState(signal)

            if (anomalyType != null) {
                // Flujo de Anomalía: Enviar a ALERT_STREAM
                meterRegistry.counter("events.processed", "status", "anomaly_detected", "type", anomalyType).increment()
                handleAnomalyFlow(signal, anomalyType, enrichedEvent.metadata)
            } else {
                // Flujo Normal: Enviar a PROCESSED_EVENTS y actualizar OLTP
                meterRegistry.counter("events.processed", "status", "normal").increment()
                handleNormalFlow(enrichedEvent)
            }

        } catch (e: Exception) {
            // Proceso 6: Manejo de Errores Irrecuperables
            handleProcessingFailure(rawMessage, "Error inesperado en el procesamiento: ${e.message}", e)
        }
    }

    // --- Implementación de los Procesos del Flujo ---

    private fun isDuplicate(signal: TelemetrySignal): Boolean {
        // Clave de unicidad: deviceId + timestamp
        val key = "dedup:stream-processor:${signal.deviceId}:${signal.timestamp.toEpochMilli()}"
        // Intenta escribir la clave. Si ya existe, setIfAbsent devuelve false.
        // TTL de 5 minutos para la ventana de deduplicación.
        val isNew = redisTemplate.opsForValue().setIfAbsent(key, "1", Duration.ofMinutes(5))
        return isNew == null || !isNew
    }

    private fun enrichEvent(signal: TelemetrySignal): ProcessedEvent {
        // Simulación de consulta a un servicio de metadatos
        val metadata = mapOf(
            "tenantId" to "tenant-123",
            "firmwareVersion" to "v2.1.0"
        )
        return ProcessedEvent(signal, metadata)
    }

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

            // Nueva Regla: Detención No Planeada
            val stopAnomaly = checkUnplannedStop(signal)
            if (stopAnomaly != null) return stopAnomaly
        }

        return null
    }

    private fun checkSpeedAnomaly(signal: TelemetrySignal): String? {
        val redisKey = "mapping:device:${signal.deviceId}"
        val speedLimitString = redisTemplate.opsForValue().get(redisKey)
        val speedLimit = speedLimitString?.toDoubleOrNull()

        if (speedLimit != null && signal.velocidad > speedLimit) {
            return AnomalyTypes.SPEEDING
        }
        return null
    }

    private fun checkTemperatureAnomaly(signal: TelemetrySignal): String? {
        val simulatedTemperature = if (signal.velocidad > 100) 100.0 else 25.0 // Valor simulado
        val tempLimit = 50.0 // Límite de temperatura simulado
        
        if (simulatedTemperature > tempLimit) {
            return AnomalyTypes.ANOMALOUS_TEMPERATURE
        }
        return null
    }

    private fun checkUnplannedStop(signal: TelemetrySignal): String? {
        val stateKey = "state:movement:${signal.deviceId}"
        val previousState = redisTemplate.opsForValue().get(stateKey)

        val justStopped = signal.velocidad == 0.0 && previousState == "MOVING"

        if (justStopped) {
            // El vehículo acaba de detenerse. Verifiquemos si era una parada planeada.
            // En un caso real, la clave podría incluir la ubicación: "schedule:stop:${signal.geoHash}"
            val scheduleKey = "schedule:stop:${signal.deviceId}"
            val isPlanned = redisTemplate.opsForValue().get(scheduleKey) == "PLANNED"

            if (!isPlanned) {
                return AnomalyTypes.UNPLANNED_STOP
            }
        }
        return null
    }

    private fun updateVehicleMovementState(signal: TelemetrySignal) {
        val stateKey = "state:movement:${signal.deviceId}"
        val currentState = if (signal.velocidad > 0) "MOVING" else "STOPPED"
        // Guardamos el estado actual con un TTL largo (ej. 24 horas)
        redisTemplate.opsForValue().set(stateKey, currentState, Duration.ofHours(24))
    }

    private fun handleAnomalyFlow(signal: TelemetrySignal, type: String, metadata: Map<String, Any>) {
        val speedLimit = if (type == AnomalyTypes.SPEEDING) getSpeedLimit(signal.deviceId) else null

        val violation = ViolationEvent(
            deviceId = signal.deviceId,
            vehiculoId = signal.vehiculoId,
            tipoInfraccion = type,
            timestampInfraccion = Instant.now(),
            detalles = mapOf(
                "velocidadReportada" to signal.velocidad,
                "limiteAplicado" to (speedLimit ?: "N/A"),
                "lat" to signal.lat,
                "lon" to signal.lon,
                "metadata" to metadata
            )
        )
        val violationJson = objectMapper.writeValueAsString(violation)
        kafkaTemplate.send(alertTopic, violationJson)

        logger.warn("🚨 ANOMALÍA: {} detectada para vehiculoId {}. Evento de acción emitido a {}.", type, signal.vehiculoId, alertTopic)

        val logEntry = MonitoringLog(level = "ALERT", message = "ANOMALÍA: $type", vehiculoId = signal.vehiculoId, timestamp = Instant.now())
        monitoringClient.log(logEntry)
    }

    private fun handleNormalFlow(event: ProcessedEvent) {
        // 1. Producir en tópico de eventos procesados
        val processedJson = objectMapper.writeValueAsString(event)
        kafkaTemplate.send(processedTopic, event.signal.deviceId, processedJson) // Usar deviceId como clave de partición

        // 2. Actualizar Estado en OLTP
        oltpClient.updateVehicleState(event.signal)

        // 3. Guardar Log en Monitoring
        val logEntry = MonitoringLog(level = "INFO", message = "Telemetría normal recibida", vehiculoId = event.signal.vehiculoId, timestamp = Instant.now())
        monitoringClient.log(logEntry)

        logger.info("✅ Flujo Normal completado para vehiculoId {}. Evento enviado a {} y OLTP actualizado.", event.signal.vehiculoId, processedTopic)
    }

    private fun handleProcessingFailure(rawMessage: String, reason: String, exception: Exception? = null) {
        val dlqMessage = DeadLetterMessage(
            originalPayload = rawMessage,
            errorMessage = reason,
            timestampOfFailure = Instant.now(),
            failedComponent = "stream-processor"
        )
        kafkaTemplate.send(dlqTopic, objectMapper.writeValueAsString(dlqMessage))
        logger.error("❌ Fallo crítico de procesamiento: {}. Mensaje enviado a DLQ.", reason, exception)
    }

    private fun getSpeedLimit(deviceId: String): Double? {
        val redisKey = "mapping:device:$deviceId"
        return redisTemplate.opsForValue().get(redisKey)?.toDoubleOrNull()
    }
}