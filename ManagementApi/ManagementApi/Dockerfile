# =======================================================
# STAGE 1: BUILD (Compilación y Restauración de Paquetes)
# =======================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1. Copia todo el código fuente y proyecto antes de restaurar.
#    Esto asegura que cualquier archivo de configuración de NuGet (nuget.config) 
#    necesario para resolver paquetes esté disponible.
COPY . .

# 2. Restaura las dependencias.
RUN dotnet restore "ManagementApi.csproj"

# 3. Publica la aplicación. Eliminamos '--no-restore' para forzar al publish 
#    a verificar nuevamente las dependencias y resolver el error NETSDK1064.
RUN dotnet publish "ManagementApi.csproj" -c Release -o /app/publish 


# =======================================================
# STAGE 2: FINAL (Runtime ligero)
# =======================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Copia los artefactos publicados desde la etapa 'build'.
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Define el punto de entrada de la aplicación.
ENTRYPOINT ["dotnet", "ManagementApi.dll"]