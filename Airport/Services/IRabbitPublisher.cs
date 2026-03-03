namespace Airport.Services;

public interface IRabbitPublisher
{
    Task PublishAsync<T>(T message);
}