package com.cs.stream.stream_processor.clients

import com.fasterxml.jackson.databind.ObjectMapper
import com.cs.stream.stream_processor.models.ProcessedEvent
import org.slf4j.LoggerFactory
import org.springframework.stereotype.Component
import software.amazon.awssdk.services.s3.S3Client
import software.amazon.awssdk.core.sync.RequestBody
import software.amazon.awssdk.services.s3.model.PutObjectRequest
import java.time.format.DateTimeFormatter


@Component
class DataLakeClient(
    private val s3Client: S3Client, // S3Client se configura como un Bean
    private val objectMapper: ObjectMapper
) {

    private val logger = LoggerFactory.getLogger(DataLakeClient::class.java)
    private val bucketName = "ccs-datalake-produccion"

    fun saveHistoricalSignal(event: ProcessedEvent) {
        // Serializar el 'event' a formato Parquet o JSON (aquí usamos JSON por simplicidad)
        val eventAsJson = convertToJson(event)

        // Crear una ruta particionada por fecha para optimizar consultas
        val now = event.signal.timestamp
        val year = now.atZone(java.time.ZoneOffset.UTC).year
        val month = now.atZone(java.time.ZoneOffset.UTC).monthValue
        val day = now.atZone(java.time.ZoneOffset.UTC).dayOfMonth
        val key = "events/year=$year/month=$month/day=$day/${event.signal.deviceId}-${now.toEpochMilli()}.json"

        val request = PutObjectRequest.builder()
            .bucket(bucketName)
            .key(key)
            .build()

        // Subir el objeto a S3
        s3Client.putObject(request, RequestBody.fromString(eventAsJson))

        logger.info("[DataLakeClient] Evento guardado en S3 en la ruta: $key")
    }
    // ... métodos privados para serialización

    private fun convertToJson(event: ProcessedEvent): String {
        return objectMapper.writeValueAsString(event)
    }
}
