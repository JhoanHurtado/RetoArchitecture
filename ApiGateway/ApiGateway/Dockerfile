# -------------------------------------------------------------
# FASE 1: BUILD (AOT)
# -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Define arquitectura del contenedor explícitamente (opcional)
ARG TARGETARCH=arm64

WORKDIR /src

RUN apt-get update && apt-get install -y \
    clang \
    lld \
    zlib1g-dev \
    libkrb5-dev \
    && rm -rf /var/lib/apt/lists/*

COPY ApiGateway.csproj .
RUN dotnet restore

COPY . .

# Compilar como AOT ARM64
RUN dotnet publish "ApiGateway.csproj" \
    -c Release \
    -r linux-arm64 \
    --self-contained true \
    /p:PublishAot=true \
    -o /app/publish

# -------------------------------------------------------------
# FASE FINAL (runtime-deps ARM64 AUTO-DETECT)
# -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/runtime-deps:10.0

WORKDIR /app
COPY --from=build /app/publish/ApiGateway /app/ApiGateway

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["/app/ApiGateway"]