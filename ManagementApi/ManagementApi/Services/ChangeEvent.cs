namespace ManagementApi.Models;

/// <summary>
/// Un contenedor genérico para eventos de cambio de datos (CDC) que se publicarán en Kafka.
/// </summary>
/// <typeparam name="T">El tipo del payload del evento.</typeparam>
public class ChangeEvent<T>
{
    public string Operation { get; set; } = string.Empty;
    public T Payload { get; set; } = default!;
}