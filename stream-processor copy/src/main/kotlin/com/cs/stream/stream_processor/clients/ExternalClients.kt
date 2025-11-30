package com.cs.stream.clients

import com.cs.stream.models.TelemetrySignal
import com.cs.stream.models.MonitoringLog
import org.springframework.stereotype.Service
import java.time.Instant

/**
 * Servicio simulado para comunicación con el Data Lake (ej: S3, HDFS, Cassandra).
 * Su rol es almacenar el historial completo de telemetría.
 */
@Service
class DataLakeClient {
    fun saveHistoricalSignal(signal: TelemetrySignal) {
        // Lógica real: Serializar la señal y enviarla a un bucket S3 o tabla de Cassandra.
        println("💾 [Data Lake] Historial almacenado para V-${signal.vehiculoId} en ${Instant.now()}.")
    }
}

/**
 * Servicio simulado para la Base de Datos OLTP (ej: PostgreSQL/MySQL).
 * Su rol es mantener el estado transaccional más reciente del vehículo.
 */
@Service
class OltpClient {
    fun updateVehicleState(signal: TelemetrySignal) {
        // Lógica real: Ejecutar un UPDATE en la tabla 'vehiculos' con lat, lon, velocidad.
        println("🔄 [OLTP] Estado de V-${signal.vehiculoId} actualizado a Lat: ${signal.lat}, Lon: ${signal.lon}.")
    }
}

/**
 * Servicio simulado para el sistema de Monitoring (ej: ELK Stack, Prometheus/Grafana).
 * Su rol es registrar logs de actividad normal e infracciones.
 */
@Service
class MonitoringClient {
    fun log(logEntry: MonitoringLog) {
        // Lógica real: Enviar el log a un topic de Kafka dedicado a logs o directamente a ElasticSearch.
        println("📝 [Monitoring] Log (${logEntry.level}): ${logEntry.message}")
    }
}