package com.cs.stream.stream_processor.clients

import com.cs.stream.stream_processor.models.TelemetrySignal
import org.slf4j.LoggerFactory
import org.springframework.stereotype.Component
import org.springframework.jdbc.core.JdbcTemplate

@Component
class OltpClient(private val jdbcTemplate: JdbcTemplate) { // Inyecta JdbcTemplate

    fun updateVehicleState(signal: TelemetrySignal) {
        val sql = """
            UPDATE vehiculo
            SET ultimo_estado = CAST(? AS jsonb)
            WHERE vehiculo_id = (SELECT vehiculo_id FROM dispositivo WHERE device_id = ?)
        """

        // Construye el JSON a partir de la señal
        val estadoJson = """
            {
              "lat": ${signal.lat},
              "lon": ${signal.lon},
              "velocidad": ${signal.velocidad},
              "timestamp": "${signal.timestamp}"
            }
        """.trimIndent()

        // Ejecuta la actualización
        jdbcTemplate.update(sql, estadoJson, signal.deviceId)
    }
}
