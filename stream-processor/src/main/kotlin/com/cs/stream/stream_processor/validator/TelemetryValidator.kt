package com.cs.stream.stream_processor.validator

import com.cs.stream.stream_processor.models.TelemetrySignal
import com.fasterxml.jackson.databind.ObjectMapper
import org.springframework.stereotype.Component
import java.time.Instant
import java.time.temporal.ChronoUnit

sealed class ValidationResult {
    data class Success(val signal: TelemetrySignal) : ValidationResult()
    data class Failure(val reason: String) : ValidationResult()
}

@Component
class TelemetryValidator(private val objectMapper: ObjectMapper) {

    companion object {
        private const val MAX_PAST_DAYS = 7L
        private const val MAX_FUTURE_MINUTES = 5L
    }

    fun validate(rawMessage: String): ValidationResult {
        // V1: Estructura JSON
        val signal: TelemetrySignal = try {
            objectMapper.readValue(rawMessage, TelemetrySignal::class.java)
        } catch (e: Exception) {
            return ValidationResult.Failure("Error de parseo JSON: ${e.message}")
        }

        // V2: Campos Mandatorios
        if (signal.deviceId.isBlank() || signal.eventType.isBlank()) {
            return ValidationResult.Failure("Campos mandatorios faltantes (deviceId, eventType)")
        }

        // V3: Tipos de Datos (implícito por la deserialización, pero podemos añadir más)
        if (signal.vehiculoId <= 0) {
            return ValidationResult.Failure("vehiculoId debe ser un número positivo.")
        }

        // V4: Validez de Tiempo
        val now = Instant.now()
        val timestamp = signal.timestamp

        if (timestamp.isAfter(now.plus(MAX_FUTURE_MINUTES, ChronoUnit.MINUTES))) {
            return ValidationResult.Failure("El timestamp está en el futuro.")
        }

        if (timestamp.isBefore(now.minus(MAX_PAST_DAYS, ChronoUnit.DAYS))) {
            return ValidationResult.Failure("El timestamp es demasiado antiguo (stale).")
        }

        // Todas las validaciones pasaron
        return ValidationResult.Success(signal)
    }
}
