using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;

namespace Order.Examples;

/// <summary>
/// Example of how other services can consume Order events
/// This shows how to create a notification service that listens to order events
/// </summary>
public class NotificationService
{
    private readonly IMessageConsumer _messageConsumer;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IMessageConsumer messageConsumer, ILogger<NotificationService> logger)
    {
        _messageConsumer = messageConsumer;
        _logger = logger;
    }

    /// <summary>
    /// Start listening to order events for notifications
    /// </summary>
    public async Task StartListeningToOrderEventsAsync(CancellationToken cancellationToken = default)
    {
        // Listen to order created events
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "order.created.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendOrderCreatedNotificationAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        // Listen to order confirmed events
        await _messageConsumer.StartConsumingAsync<OrderConfirmedEvent>(
            "order.confirmed.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendOrderConfirmedNotificationAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        // Listen to order cancelled events
        await _messageConsumer.StartConsumingAsync<OrderCancelledEvent>(
            "order.cancelled.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendOrderCancelledNotificationAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        _logger.LogInformation("Notification service started listening to order events");
    }

    private async Task SendOrderCreatedNotificationAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sending order created notification for order {OrderId}", orderEvent.OrderId);
        
        // Here you would integrate with email service, SMS service, etc.
        // Example: Send email to customer
        await Task.Delay(100, cancellationToken); // Simulate email sending
        
        _logger.LogInformation("Order created notification sent for order {OrderId}", orderEvent.OrderId);
    }

    private async Task SendOrderConfirmedNotificationAsync(OrderConfirmedEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sending order confirmed notification for order {OrderId}", orderEvent.OrderId);
        
        // Here you would send confirmation email, booking details, etc.
        await Task.Delay(100, cancellationToken); // Simulate email sending
        
        _logger.LogInformation("Order confirmed notification sent for order {OrderId}", orderEvent.OrderId);
    }

    private async Task SendOrderCancelledNotificationAsync(OrderCancelledEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sending order cancelled notification for order {OrderId}. Reason: {Reason}", 
            orderEvent.OrderId, orderEvent.Reason);
        
        // Here you would send cancellation email, refund information, etc.
        await Task.Delay(100, cancellationToken); // Simulate email sending
        
        _logger.LogInformation("Order cancelled notification sent for order {OrderId}", orderEvent.OrderId);
    }
}
