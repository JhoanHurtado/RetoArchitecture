package com.cs.stream.stream_processor.config

import com.fasterxml.jackson.databind.ObjectMapper
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule
import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration

/**
 * Configuración para definir el bean de ObjectMapper necesario para la serialización/deserialización
 * de JSON, especialmente para manejar tipos de Java 8 como 'Instant'.
 */
@Configuration
class JacksonConfig {

    @Bean
    fun objectMapper(): ObjectMapper {
        // Registrar JavaTimeModule para manejar java.time.Instant correctamente
        return ObjectMapper().registerModule(JavaTimeModule())
    }
}