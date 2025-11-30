# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia los archivos de proyecto y restaura las dependencias para aprovechar la caché de Docker
COPY ["Rules.Sync.Service/Rules.Sync.Service.csproj", "Rules.Sync.Service/"]
RUN dotnet restore "Rules.Sync.Service/Rules.Sync.Service.csproj"

# Copia el resto del código fuente y compila la aplicación
COPY . .
WORKDIR "/src/Rules.Sync.Service"
RUN dotnet build "Rules.Sync.Service.csproj" -c Release -o /app/build

# Etapa 2: Publicación
FROM build AS publish
RUN dotnet publish "Rules.Sync.Service.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Imagen Final
FROM mcr.microsoft.com/dotnet/runtime:8.0-alpine AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Rules.Sync.Service.dll"]
