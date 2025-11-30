# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia los archivos de proyecto y restaura las dependencias
COPY ["ManagementApi/ManagementApi.csproj", "ManagementApi/"]
RUN dotnet restore "ManagementApi/ManagementApi.csproj"

# Copia el resto del código fuente y compila la aplicación
COPY . .
WORKDIR "/src/ManagementApi"
RUN dotnet build "ManagementApi.csproj" -c Release -o /app/build

# Etapa 2: Publicación
FROM build AS publish
RUN dotnet publish "ManagementApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Imagen Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ManagementApi.dll"]
