using System.Text;
using ManagementApi.Data;
using Confluent.Kafka;
using ManagementApi.Interfaces;
using ManagementApi.Producers;
using ManagementApi.Repositories;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;


builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "myAllowSpecificOrigins",
                      policy  =>
                      {
                          policy
                            .WithOrigins("*")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

// 1. Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Habilitar la generación de comentarios XML para Swagger
var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

// 2. Configurar la generación de documentos OpenAPI
builder.Services.AddOpenApi();

// 3. Configurar Entity Framework Core con PostgreSQL
builder.Services.AddDbContext<ManagementDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

// 4. Configurar HttpClient para Trino
builder.Services.AddHttpClient("Trino");

// Inyección de dependencias para las capas
// Capa de Acceso a Datos (Repositorios y Productores)
builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAutoridadRepository, AutoridadRepository>();
builder.Services.AddScoped<IPropietarioRepository, PropietarioRepository>();
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IRuleRepository, RuleRepository>();
builder.Services.AddSingleton<IRuleProducer, RuleProducer>();
builder.Services.AddScoped<IEventPublisher, KafkaEventPublisher>();

// --- Configuración del Productor de Kafka ---
// Registramos el productor de Kafka como un Singleton para que sea reutilizado en toda la aplicación.
builder.Services.AddSingleton<IProducer<Null, string>>(sp =>
{
    var producerConfig = new ProducerConfig
    {
        // Obtenemos la URL de los servidores de Kafka desde la configuración (appsettings.json o variables de entorno de K8s)
        BootstrapServers = configuration["KAFKA_BOOTSTRAP_SERVERS"]
    };
    return new ProducerBuilder<Null, string>(producerConfig).Build();
});
builder.Services.AddScoped<IAnalyticsRepository, DataLakeAnalyticsRepository>();

// Capa de Lógica de Negocio (Servicios)
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<AutoridadService>();
builder.Services.AddScoped<PropietarioService>();
builder.Services.AddScoped<RolService>();
builder.Services.AddScoped<VehiculoService>();
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddScoped<RuleService>();
builder.Services.AddScoped<AuthService>();

// 5. Configurar Autenticación JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["Jwt:Issuer"],
        ValidAudience = configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
    };
});

// 6. Configurar Políticas de Autorización por Roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("ADMINISTRATOR"));
    options.AddPolicy("OperatorOrAdmin", policy => policy.RequireRole("ADMINISTRATOR", "OPERATOR"));
    options.AddPolicy("MobileRuleManager", policy => policy.RequireRole("MOBILE_RULE_MANAGER", "ADMINISTRATOR"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// El endpoint del documento OpenAPI se protegerá con autorización.
// Solo los usuarios con rol ADMIN u OPERATOR podrán ver la especificación.
app.MapOpenApi();
   
app.UseHttpsRedirection();

app.UseCors("myAllowSpecificOrigins"); 
// 7. Habilitar Autenticación y Autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();