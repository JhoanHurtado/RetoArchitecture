package com.cs.stream.stream_processor.models

import java.time.Instant

/**
 * Representa un mensaje que falló el procesamiento y se envía a la Dead Letter Queue.
 */
data class DeadLetterMessage(
    val originalPayload: String,
    val errorMessage: String,
    val timestampOfFailure: Instant,
    val failedComponent: String
)

/**
 * Representa un evento de telemetría que ha sido validado y enriquecido.
 */
data class ProcessedEvent(
    val signal: TelemetrySignal,
    val metadata: Map<String, Any>
)
