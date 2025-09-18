using AutoMapper;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;
using Order.Domain.Events;
using DomainOrderConfirmedEvent = Order.Domain.Events.OrderConfirmedEvent;

namespace Order.Application.EventHandlers;

public class OrderConfirmedEventHandler : INotificationHandler<DomainOrderConfirmedEvent>
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderConfirmedEventHandler> _logger;

    public OrderConfirmedEventHandler(
        IMessagePublisher messagePublisher,
        IMapper mapper,
        ILogger<OrderConfirmedEventHandler> logger)
    {
        _messagePublisher = messagePublisher;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task Handle(DomainOrderConfirmedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var orderEvent = new Application.Common.Messages.OrderEvents.OrderConfirmedEvent
            {
                OrderId = notification.OrderId,
                TourProductId = notification.TourProductId,
                TotalAmount = notification.TotalAmount.Amount,
                Currency = notification.TotalAmount.Currency,
                PaxCount = 0, // This should be calculated from the order
                ConfirmedAt = notification.OccurredOn
            };

            // Publish to order exchange
            await _messagePublisher.PublishAsync(
                orderEvent, 
                "order.exchange", 
                "order.confirmed", 
                cancellationToken);

            _logger.LogInformation("Published OrderConfirmedEvent for order {OrderId}", notification.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish OrderConfirmedEvent for order {OrderId}", notification.OrderId);
            throw;
        }
    }
}
