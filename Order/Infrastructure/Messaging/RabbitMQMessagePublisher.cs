using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Order.Application.Common.Interfaces;
using RabbitMQ.Client;
using System.Text;

namespace Order.Infrastructure.Messaging;

public class RabbitMQMessagePublisher : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly RabbitMQSettings _settings;
    private readonly ILogger<RabbitMQMessagePublisher> _logger;

    public RabbitMQMessagePublisher(
        IOptions<RabbitMQSettings> settings,
        ILogger<RabbitMQMessagePublisher> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public async Task PublishAsync<T>(T message, string exchange, string routingKey, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // Declare exchange if it doesn't exist
            _channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true, autoDelete: false);

            var messageBody = JsonConvert.SerializeObject(message, Formatting.Indented, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var body = Encoding.UTF8.GetBytes(messageBody);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.ContentType = "application/json";

            _channel.BasicPublish(
                exchange: exchange,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("Published message {MessageType} to exchange {Exchange} with routing key {RoutingKey}", 
                typeof(T).Name, exchange, routingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message {MessageType} to exchange {Exchange}", 
                typeof(T).Name, exchange);
            throw;
        }
    }

    public async Task PublishAsync<T>(T message, string queue, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // Declare queue if it doesn't exist
            _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);

            var messageBody = JsonConvert.SerializeObject(message, Formatting.Indented, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var body = Encoding.UTF8.GetBytes(messageBody);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.ContentType = "application/json";

            _channel.BasicPublish(
                exchange: string.Empty,
                routingKey: queue,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("Published message {MessageType} to queue {Queue}", 
                typeof(T).Name, queue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message {MessageType} to queue {Queue}", 
                typeof(T).Name, queue);
            throw;
        }
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
