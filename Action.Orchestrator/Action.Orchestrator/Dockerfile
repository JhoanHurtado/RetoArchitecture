# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Action.Orchestrator.csproj", "."]
RUN dotnet restore "./Action.Orchestrator.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "Action.Orchestrator.csproj" -c Release -o /app/build

# Etapa 2: Publicación
FROM build AS publish
RUN dotnet publish "Action.Orchestrator.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Action.Orchestrator.dll"]
