using Confluent.Kafka;
using Rules.Sync.Service;
using Rules.Sync.Service.Services;
using StackExchange.Redis;


var builder = Host.CreateApplicationBuilder(args);

// =================================================================
// 1. Configuración de Kafka (Consumidor)
// =================================================================
var consumerConfig = new ConsumerConfig();
builder.Configuration.GetSection("Kafka:ConsumerSettings").Bind(consumerConfig);
builder.Services.AddSingleton(consumerConfig);

// =================================================================
// 2. Configuración de Redis (Caché de Reglas y Vehículos)
// =================================================================
var redisConnectionString = builder.Configuration.GetValue<string>("Redis:ConnectionString") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));

// =================================================================
// 4. Registro de Servicios de Negocio
// =================================================================

// Registra los servicios de sincronización
builder.Services.AddSingleton<RuleSyncService>();
builder.Services.AddSingleton<VehicleSyncService>(); // Nuevo servicio para vehículos

// =================================================================
// 5. Registro de Workers (Servicios de Fondo)
// =================================================================

builder.Services.AddHostedService<KafkaRuleConsumerWorker>(); // Escucha cambios en reglas
builder.Services.AddHostedService<KafkaVehicleConsumerWorker>(); // Nuevo: Escucha cambios en vehículos
builder.Services.AddHostedService<DeviceSyncService>(); // Nuevo: Escucha cambios en dispositivos

// =================================================================
// 6. Construcción y Ejecución
// =================================================================

var app = builder.Build();
app.Run();