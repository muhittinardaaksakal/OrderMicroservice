using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;
using Order.Domain.Events;
using DomainOrderCancelledEvent = Order.Domain.Events.OrderCancelledEvent;

namespace Order.Application.EventHandlers;

public class OrderCancelledEventHandler : INotificationHandler<DomainOrderCancelledEvent>
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<OrderCancelledEventHandler> _logger;

    public OrderCancelledEventHandler(
        IMessagePublisher messagePublisher,
        ILogger<OrderCancelledEventHandler> logger)
    {
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task Handle(DomainOrderCancelledEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var orderEvent = new Application.Common.Messages.OrderEvents.OrderCancelledEvent
            {
                OrderId = notification.OrderId,
                TourProductId = notification.TourProductId,
                Reason = notification.Reason,
                CancelledAt = notification.OccurredOn
            };

            // Publish to order exchange
            await _messagePublisher.PublishAsync(
                orderEvent, 
                "order.exchange", 
                "order.cancelled", 
                cancellationToken);

            _logger.LogInformation("Published OrderCancelledEvent for order {OrderId}", notification.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish OrderCancelledEvent for order {OrderId}", notification.OrderId);
            throw;
        }
    }
}
