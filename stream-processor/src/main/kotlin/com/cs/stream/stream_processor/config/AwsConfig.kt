package com.cs.stream.stream_processor.config

import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import software.amazon.awssdk.regions.Region
import software.amazon.awssdk.services.s3.S3Client

@Configuration
class AwsConfig {

    @Bean
    fun s3Client(): S3Client {
        // Esto crea un cliente S3 estándar.
        // Automáticamente buscará las credenciales de AWS en las ubicaciones estándar
        // (variables de entorno, archivo ~/.aws/credentials, roles de IAM, etc.).
        return S3Client.builder().region(Region.US_EAST_1).build() // Puedes cambiar la región
    }
}