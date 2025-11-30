namespace ManagementApi.Services;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, string operation, T payload);
}
