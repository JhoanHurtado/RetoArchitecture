using Action.Orchestrator;
using Action.Orchestrator.Services;
using Confluent.Kafka;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.Retry;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        var configuration = hostContext.Configuration;

        // 1. Configurar el consumidor de Kafka desde appsettings.json / variables de entorno
        var consumerConfig = new ConsumerConfig();
        configuration.GetSection("Kafka:ConsumerSettings").Bind(consumerConfig);
        services.AddSingleton(consumerConfig);

        // 2. Configurar y registrar HttpClient con políticas de resiliencia (Polly)
        // Esto es crucial para la fiabilidad al llamar a otros microservicios.
        services.AddHttpClient<ActionOrchestratorService>(client =>
            {
                var baseUrl = configuration.GetValue<string>("Orchestration:BaseUrl");
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    client.BaseAddress = new Uri(baseUrl);
                }
            })
            // Usamos la nueva API de Polly v8 para resiliencia
            .AddResilienceHandler("default-resilience", (builder, context) =>
            {
                // Obtenemos el logger desde el IServiceProvider que nos da el contexto de construcción.
                var logger = context.ServiceProvider.GetRequiredService<ILogger<ActionOrchestratorService>>();

                builder.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    BackoffType = DelayBackoffType.Exponential,
                    Delay = TimeSpan.FromSeconds(2),
                    OnRetry = (OnRetryArguments<HttpResponseMessage> args) => 
                    {
                        logger.LogWarning("Reintentando llamada HTTP. Intento {AttemptNumber}. Razón: {StatusCode}", 
                            args.AttemptNumber + 1, 
                            args.Outcome.Result?.StatusCode);
                            
                        // OnRetry ahora debe devolver un ValueTask.
                        return ValueTask.CompletedTask;
                    },
                    ShouldHandle = new PredicateBuilder<HttpResponseMessage>().Handle<HttpRequestException>().HandleResult(r => !r.IsSuccessStatusCode)
                });
                builder.AddTimeout(TimeSpan.FromSeconds(15)); // Timeout general por petición
            });

        // 3. Registrar el servicio de orquestación
        services.AddSingleton<ActionOrchestratorService>();

        // 4. Registrar el Worker que escucha a Kafka
        services.AddHostedService<KafkaActionConsumerWorker>();
    })
    .Build();

host.Run();
