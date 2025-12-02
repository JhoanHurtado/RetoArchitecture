# =======================================================
# STAGE 1: BUILD
# =======================================================
# Usamos la versión 10.0 del SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar proyecto y restaurar paquetes
COPY ApiGateway.csproj .
RUN dotnet restore

# Copiar todo el código
COPY . .

# Publicar sin AOT
RUN dotnet publish "ApiGateway.csproj" -c Release -o /app/publish

# =======================================================
# STAGE 2: FINAL (Runtime completo)
# =======================================================
# Usamos la versión 10.0 del runtime de ASP.NET
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# AÑADIDO: Instalar la librería nativa librdkafka1 desde los repositorios de Debian
# Esto es esencial para que Confluent.Kafka funcione en Linux.
RUN apt-get update && apt-get install -y librdkafka1

# Copiar la publicación del build
COPY --from=build /app/publish .

# Puerto expuesto
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Variables de entorno para Kafka y Redis
ENV KAFKA_BOOTSTRAP_SERVERS=kafka-service:9092
ENV REDIS_CONNECTION=redis-service.ccs-system.svc.cluster.local:6379

# Ejecutable
ENTRYPOINT ["dotnet", "ApiGateway.dll"]
