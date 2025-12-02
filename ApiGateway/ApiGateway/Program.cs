using System.Diagnostics;
using System.Text.Json;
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

// -------------------- CONFIGURACIÓN JSON --------------------
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
});

// -------------------- SERVICIOS --------------------

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => 
{
    var connStr = "redis-service:6378";
    Console.WriteLine($"[Startup] Redis -> Intentando conectar a: {connStr}");

    var options = ConfigurationOptions.Parse(connStr);
    options.AbortOnConnectFail = false;

    var redis = ConnectionMultiplexer.Connect(options);
    Console.WriteLine($"[Startup] Redis -> Estado: {redis.GetStatus()}");

    return redis;
});

// Kafka Producer
builder.Services.AddSingleton<IProducer<string, string>>(sp =>
{
    var kafkaConn = builder.Configuration.GetConnectionString("Kafka");
    Console.WriteLine($"[Startup] Kafka -> Config: {kafkaConn}");

    var config = new ProducerConfig 
    { 
        BootstrapServers = kafkaConn,
        MessageTimeoutMs = 5000,
        Acks = Acks.All
    };

    return new ProducerBuilder<string, string>(config).Build();
});

// Servicios propios
builder.Services.AddSingleton<EnrichmentService>();
builder.Services.AddSingleton<EventBusService>();

// Auth
builder.Services.AddAuthentication("ApiKey")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>("ApiKey", null);
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

// ===================== ENDPOINT =====================
app.MapPost("/api/v1/telemetry", async (
    SignalInput input, 
    EnrichmentService enricher, 
    EventBusService bus,
    HttpContext context) =>
{
    var rid = Guid.NewGuid().ToString("N"); // Request ID
    var sw = Stopwatch.StartNew();

    Console.WriteLine($"\n===============================");
    Console.WriteLine($"[REQ {rid}] 📥 Nueva solicitud recibida");
    Console.WriteLine($"[REQ {rid}] Header User-Agent: {context.Request.Headers["User-Agent"]}");
    Console.WriteLine($"[REQ {rid}] Body recibido: {JsonSerializer.Serialize(input)}");
    Console.WriteLine($"[REQ {rid}] Inicio procesamiento...");

    // A. Validación
    Console.WriteLine($"[REQ {rid}] Paso A: Validando input...");

    if (!MiniValidator.TryValidate(input, out var errors))
    {
        Console.WriteLine($"[REQ {rid}] ❌ Validación fallida: {JsonSerializer.Serialize(errors)}");
        return Results.ValidationProblem(errors);
    }

    Console.WriteLine($"[REQ {rid}] ✔ Validación OK");

    // B. Enriquecimiento con Redis
    Console.WriteLine($"[REQ {rid}] Paso B: Consultando Redis por DeviceId={input.DeviceId}");

    var redisStart = Stopwatch.StartNew();
    var vehiculoId = await enricher.GetVehiculoIdAsync(input.DeviceId);
    redisStart.Stop();

    Console.WriteLine($"[REQ {rid}] Redis Latencia: {redisStart.ElapsedMilliseconds}ms");
    Console.WriteLine($"[REQ {rid}] VehiculoId obtenido: {vehiculoId}");

    if (vehiculoId is null)
    {
        Console.WriteLine($"[REQ {rid}] ❌ Dispositivo NO autorizado");
        return Results.Problem(statusCode: 403, detail: "Device not linked");
    }

    // C. Transformación
    Console.WriteLine($"[REQ {rid}] Paso C: Transformando señal...");

    var enrichedSignal = new SignalEnriched(
        VehiculoId: vehiculoId.Value,
        DeviceId: input.DeviceId,
        Lat: input.Lat,
        Lon: input.Lon,
        Velocidad: input.Velocidad,
        EventType: input.EventType,
        TimestampMs: new DateTimeOffset(input.Timestamp ?? DateTime.UtcNow)
            .ToUnixTimeMilliseconds()
    );

    var enrichedJson = JsonSerializer.Serialize(enrichedSignal);
    Console.WriteLine($"[REQ {rid}] Señal enriquecida: {enrichedJson}");
    Console.WriteLine($"[REQ {rid}] Payload size: {System.Text.Encoding.UTF8.GetByteCount(enrichedJson)} bytes");

    // D. Publicación en Kafka
    Console.WriteLine($"[REQ {rid}] Paso D: Publicando en Kafka...");

    try
    {
        var kafkaSw = Stopwatch.StartNew();
        await bus.PublishAsync(enrichedSignal);
        kafkaSw.Stop();

        Console.WriteLine($"[REQ {rid}] Kafka OK. Latencia: {kafkaSw.ElapsedMilliseconds}ms");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[REQ {rid}] ❌ ERROR Kafka: {ex}");
        return Results.Problem(statusCode: 500, detail: "Kafka error");
    }

    // E. Respuesta
    sw.Stop();
    Console.WriteLine($"[REQ {rid}] ✔ Request finalizada en {sw.ElapsedMilliseconds}ms");
    Console.WriteLine($"===============================\n");

    return Results.Accepted();
})
.RequireAuthorization();

app.Run();
