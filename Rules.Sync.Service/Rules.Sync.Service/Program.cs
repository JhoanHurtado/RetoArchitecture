using Confluent.Kafka;
using Rules.Sync.Service;
using Rules.Sync.Service.Services;
using StackExchange.Redis;


var builder = Host.CreateApplicationBuilder(args);

// Asegura que las variables de entorno (ej. KAFKA__BOOTSTRAP_SERVERS) se carguen en la configuración.
// Esto es crucial para que la configuración jerárquica (Kafka:BootstrapServers) funcione en K8s.
builder.Configuration.AddEnvironmentVariables();

// =================================================================
// 1. Configuración de Kafka (Consumidor)
// =================================================================
var consumerConfig = new ConsumerConfig();
builder.Configuration.GetSection("Kafka:ConsumerSettings").Bind(consumerConfig);
builder.Services.AddSingleton(consumerConfig);

// =================================================================
// 2. Configuración de Redis (Caché de Reglas y Vehículos)
// =================================================================
var redisConnectionString = builder.Configuration.GetValue<string>("Redis:ConnectionString") ?? "redis-service:6378";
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
builder.Services.AddHostedService<KafkaVehicleConsumerWorker>(); // Descomentado para activar el consumidor de vehículos
builder.Services.AddHostedService<DeviceSyncService>(); // Nuevo: Escucha cambios en dispositivos

// =================================================================
// 6. Construcción y Ejecución
// =================================================================

var app = builder.Build();
app.Run();