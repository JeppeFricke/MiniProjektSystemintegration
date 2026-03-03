using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Airport.Services
{
    
    public class RabbitPublisher : IRabbitPublisher
    {
        private readonly ConnectionFactory _factory;

        public RabbitPublisher()
        {
            _factory = new ConnectionFactory { HostName = "localhost" };
        }

        public async Task PublishAsync<T>(T message)
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(exchange: "flights", type: ExchangeType.Fanout);

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(exchange: "flights", routingKey: "", body: body);
        }
    }

}