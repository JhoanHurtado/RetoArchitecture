package com.cs.stream.stream_processor.models

import java.time.Instant

// --- 1. MODELO DE ENTRADA (desde Kafka - senales-input) ---
data class TelemetrySignal(
    val deviceId: String,
    val vehiculoId: Int,
    val lat: Double,
    val lon: Double,
    val velocidad: Double,
    val eventType: String,
    val timestamp: Instant
)

// --- 2. MODELO DE SALIDA (hacia Kafka - acciones-salida) ---
data class ViolationEvent(
    val deviceId: String,
    val vehiculoId: Int,
    val tipoInfraccion: String, // Ej: "ExcesoVelocidad", "PanicoActivado"
    val timestampInfraccion: Instant,
    val detalles: Map<String, Any?> // Contiene detalles variables (velocidad, limite, etc.)
)

// --- 3. MODELO DE LOG (para Monitoring) ---
data class MonitoringLog(
    val level: String,
    val source: String = "StreamProcessor",
    val message: String,
    val vehiculoId: Int,
    val timestamp: Instant
)