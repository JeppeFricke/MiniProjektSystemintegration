using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Airport.Services
{
    // Vi ændrer her klassen til at genbruge forbindelsen. 
    // Det er dyrt at åbne og lukke forbindelser hver gang vi sender en besked.
    public class RabbitPublisher : IRabbitPublisher, IDisposable
    {
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitPublisher()
        {
            _factory = new ConnectionFactory { HostName = "localhost" };
        }

        private async Task EnsureConnectedAsync()
        {
            if (_connection == null || !_connection.IsOpen)
            {
                _connection = await _factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();

                // Vi erklærer vores exchange her én gang.
                await _channel.ExchangeDeclareAsync(exchange: "flights", type: ExchangeType.Fanout);
            }
        }

        public async Task PublishAsync<T>(T message)
        {
            await EnsureConnectedAsync();

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            // Nu bruger vi den åbne kanal i stedet for at oprette en ny.
            await _channel!.BasicPublishAsync(exchange: "flights", routingKey: "", body: body);
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}