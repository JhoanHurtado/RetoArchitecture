using System.Text.Json.Serialization;
using ApiGateway.Auth;
using ApiGateway.Json;
using ApiGateway.Models;
using ApiGateway.Services;
using Confluent.Kafka;
using Microsoft.AspNetCore.Authentication;
using MiniValidation;
using StackExchange.Redis;

var builder = WebApplication.CreateSlimBuilder(args);

// --- CONFIGURACIÓN DE SERIALIZACIÓN JSON GLOBAL ---
builder.Services.ConfigureHttpJsonOptions(options =>
{
    // Usamos el contexto generado para mejorar el rendimiento de serialización
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
});

// --- 1. CONFIGURACIÓN DE SERVICIOS ---

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => 
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!));

// Kafka Producer
builder.Services.AddSingleton<IProducer<string, string>>(sp =>
{
    var config = new ProducerConfig { BootstrapServers = builder.Configuration.GetConnectionString("Kafka") };
    return new ProducerBuilder<string, string>(config).Build();
});

// Servicios Propios
builder.Services.AddSingleton<EnrichmentService>();
builder.Services.AddSingleton<EventBusService>();

// Autenticación
builder.Services.AddAuthentication("ApiKey")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>("ApiKey", null);
builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
// --- 2. MIDDLEWARE ---
app.UseAuthentication();
app.UseAuthorization();

// --- 3. ENDPOINT ---

app.MapPost("/api/v1/telemetry", async (
    SignalInput input, 
    EnrichmentService enricher, 
    EventBusService bus, 
    HttpContext context) =>
{
    // A. VALIDACIÓN DE DATOS (Annotations)
    if (!MiniValidator.TryValidate(input, out var errors))
    {
        return Results.ValidationProblem(errors);
    }

    // B. ENRIQUECIMIENTO (Consulta a Redis)
    // Buscamos a qué vehículo pertenece este GPS
    var vehiculoId = await enricher.GetVehiculoIdAsync(input.DeviceId);

    if (vehiculoId == null)
    {
        // 403 Forbidden: El dispositivo no está autorizado/mapeado en el sistema
        return Results.Problem(
            statusCode: 403, 
            detail: $"Device {input.DeviceId} not linked to any vehicle.");
    }

    // C. TRANSFORMACIÓN
    var enrichedSignal = new SignalEnriched(
        VehiculoId: vehiculoId.Value,
        DeviceId: input.DeviceId,
        Lat: input.Lat,
        Lon: input.Lon,
        Velocidad: input.Velocidad,
        EventType: input.EventType,
        TimestampMs: new DateTimeOffset(input.Timestamp ?? DateTime.UtcNow).ToUnixTimeMilliseconds()
    );

    // D. PUBLICACIÓN EN KAFKA (Fire and Forget controlado)
    // No esperamos el ACK total de Kafka para responder al cliente (para velocidad),
    // pero ProduceAsync maneja el buffer internamente.
    await bus.PublishAsync(enrichedSignal);

    // E. RESPUESTA EXITOSA
    return Results.Accepted(); 
})
.RequireAuthorization(); // Protege el endpoint

app.Run();
