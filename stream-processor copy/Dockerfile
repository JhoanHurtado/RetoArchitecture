# Usa la imagen base de Java (JRE) con Eclipse Temurin para un ambiente estable
FROM eclipse-temurin:21-jre-alpine
WORKDIR /app

# Copia el JAR compilado de tu proyecto Kotlin (ajusta el nombre si es necesario)
COPY target/stream-processor-0.0.1-SNAPSHOT.jar app.jar

# Ejecuta la aplicación Spring Boot
ENTRYPOINT ["java", "-jar", "app.jar"]