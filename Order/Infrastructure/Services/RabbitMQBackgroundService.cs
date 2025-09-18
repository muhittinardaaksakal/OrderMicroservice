using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.TourEvents;
using Order.Application.EventHandlers;

namespace Order.Infrastructure.Services;

public class RabbitMQBackgroundService : BackgroundService
{
    private readonly IMessageConsumer _messageConsumer;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMQBackgroundService> _logger;

    public RabbitMQBackgroundService(
        IMessageConsumer messageConsumer,
        IServiceProvider serviceProvider,
        ILogger<RabbitMQBackgroundService> logger)
    {
        _messageConsumer = messageConsumer;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting RabbitMQ background service");

        try
        {
            // Start consuming tour product events
            await _messageConsumer.StartConsumingAsync<TourProductUpdatedEvent>(
                "tour.product.updated.queue",
                async (message, cancellationToken) =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Publish(message, cancellationToken);
                },
                stoppingToken);

            await _messageConsumer.StartConsumingAsync<TourProductDeletedEvent>(
                "tour.product.deleted.queue",
                async (message, cancellationToken) =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Publish(message, cancellationToken);
                },
                stoppingToken);

            _logger.LogInformation("RabbitMQ background service started successfully");

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RabbitMQ background service");
            throw;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping RabbitMQ background service");
        await _messageConsumer.StopConsumingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}
