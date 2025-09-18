using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Order.Application.Common.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Order.Infrastructure.Messaging;

public class RabbitMQMessageConsumer : IMessageConsumer, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly RabbitMQSettings _settings;
    private readonly ILogger<RabbitMQMessageConsumer> _logger;
    private readonly Dictionary<string, EventingBasicConsumer> _consumers = new();

    public RabbitMQMessageConsumer(
        IOptions<RabbitMQSettings> settings,
        ILogger<RabbitMQMessageConsumer> logger)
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

    public async Task StartConsumingAsync<T>(string queue, Func<T, CancellationToken, Task> handler, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // Declare queue if it doesn't exist
            _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);

            var consumer = new EventingBasicConsumer(_channel);
            _consumers[queue] = consumer;

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var deserializedMessage = JsonConvert.DeserializeObject<T>(message);
                    if (deserializedMessage != null)
                    {
                        await handler(deserializedMessage, cancellationToken);
                        _channel.BasicAck(ea.DeliveryTag, false);
                        
                        _logger.LogInformation("Successfully processed message {MessageType} from queue {Queue}", 
                            typeof(T).Name, queue);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to deserialize message from queue {Queue}", queue);
                        _channel.BasicNack(ea.DeliveryTag, false, false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message from queue {Queue}", queue);
                    
                    // Reject and requeue the message
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(queue, autoAck: false, consumer);

            _logger.LogInformation("Started consuming messages from queue {Queue} for type {MessageType}", 
                queue, typeof(T).Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start consuming from queue {Queue}", queue);
            throw;
        }
    }

    public async Task StopConsumingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
        foreach (var consumer in _consumers.Values)
        {
            _channel.BasicCancel(consumer.ConsumerTags.FirstOrDefault() ?? string.Empty);
        }
            _consumers.Clear();

            _logger.LogInformation("Stopped all message consumers");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping message consumers");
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
