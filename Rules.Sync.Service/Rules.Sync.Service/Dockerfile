# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Rules.Sync.Service.csproj", "."]
RUN dotnet restore "Rules.Sync.Service.csproj"

COPY . .
WORKDIR "/src"

# Etapa 2: Publish
RUN dotnet publish "Rules.Sync.Service.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Instalar librerías nativas necesarias para Confluent.Kafka / librdkafka
RUN apt-get update && \
    apt-get install -y librdkafka-dev && \
    rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Rules.Sync.Service.dll"]