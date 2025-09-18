using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.Common;

namespace Order.Infrastructure.Services;

public class DomainEventService : IDomainEventService
{
    private readonly IMediator _mediator;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<DomainEventService> _logger;

    public DomainEventService(
        IMediator mediator, 
        IMessagePublisher messagePublisher,
        ILogger<DomainEventService> logger)
    {
        _mediator = mediator;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        try
        {
            // Publish to MediatR for internal event handling
            await _mediator.Publish(domainEvent, cancellationToken);
            
            // Also publish to RabbitMQ for external services
            await _messagePublisher.PublishAsync(
                domainEvent, 
                "order.exchange", 
                $"order.{domainEvent.GetType().Name.ToLower()}", 
                cancellationToken);
                
            _logger.LogInformation("Published domain event {EventType} to both MediatR and RabbitMQ", 
                domainEvent.GetType().Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish domain event {EventType}", domainEvent.GetType().Name);
            throw;
        }
    }
}
