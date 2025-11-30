package com.cs.stream.stream_processor.web

import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RestController

/**
 * Un controlador REST simple para verificar si el servidor web está activo.
 * Responde a peticiones GET en /check.
 */
@RestController
class HealthCheckController {

    /**
     * Devuelve un mensaje JSON simple para confirmar que Tomcat está escuchando.
     */
    @GetMapping("/check")
    fun checkStatus(): Map<String, String> {
        return mapOf(
            "status" to "OK",
            "message" to "El servidor web Spring Boot está funcionando en el puerto 8080."
        )
    }
}