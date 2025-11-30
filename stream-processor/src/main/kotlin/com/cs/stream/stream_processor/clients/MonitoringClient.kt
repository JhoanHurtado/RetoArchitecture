package com.cs.stream.stream_processor.clients

import com.cs.stream.stream_processor.models.MonitoringLog
import org.slf4j.LoggerFactory
import org.springframework.stereotype.Component

@Component
class MonitoringClient {
    private val logger = LoggerFactory.getLogger(MonitoringClient::class.java)

    fun log(logEntry: MonitoringLog) {
        // En una implementación real, esto enviaría logs a un sistema como ELK, Datadog o Splunk.
        logger.info("[MonitoringClient] Registrando log [{}]: {}", logEntry.level, logEntry.message)
    }
}
