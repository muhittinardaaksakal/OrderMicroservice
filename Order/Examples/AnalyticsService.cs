using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;

namespace Order.Examples;

/// <summary>
/// Example of how to create an analytics service that processes order events
/// This shows how to consume order events for business intelligence
/// </summary>
public class AnalyticsService
{
    private readonly IMessageConsumer _messageConsumer;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(IMessageConsumer messageConsumer, ILogger<AnalyticsService> logger)
    {
        _messageConsumer = messageConsumer;
        _logger = logger;
    }

    /// <summary>
    /// Start processing order events for analytics
    /// </summary>
    public async Task StartProcessingOrderEventsAsync(CancellationToken cancellationToken = default)
    {
        // Listen to all order events for analytics
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "analytics.order.created.queue",
            async (orderEvent, cancellationToken) =>
            {
                await ProcessOrderCreatedForAnalyticsAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        await _messageConsumer.StartConsumingAsync<OrderConfirmedEvent>(
            "analytics.order.confirmed.queue",
            async (orderEvent, cancellationToken) =>
            {
                await ProcessOrderConfirmedForAnalyticsAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        await _messageConsumer.StartConsumingAsync<OrderCancelledEvent>(
            "analytics.order.cancelled.queue",
            async (orderEvent, cancellationToken) =>
            {
                await ProcessOrderCancelledForAnalyticsAsync(orderEvent, cancellationToken);
            },
            cancellationToken);

        _logger.LogInformation("Analytics service started processing order events");
    }

    private async Task ProcessOrderCreatedForAnalyticsAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing order created event for analytics: Order {OrderId}, Tour {TourProductId}", 
            orderEvent.OrderId, orderEvent.TourProductId);

        // Here you would:
        // 1. Store the event in analytics database
        // 2. Update real-time dashboards
        // 3. Calculate metrics (orders per hour, popular tours, etc.)
        // 4. Trigger alerts if needed

        await Task.Delay(50, cancellationToken); // Simulate processing
        
        _logger.LogInformation("Analytics processed for order created: {OrderId}", orderEvent.OrderId);
    }

    private async Task ProcessOrderConfirmedForAnalyticsAsync(OrderConfirmedEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing order confirmed event for analytics: Order {OrderId}, Amount {Amount} {Currency}", 
            orderEvent.OrderId, orderEvent.TotalAmount, orderEvent.Currency);

        // Here you would:
        // 1. Update revenue metrics
        // 2. Calculate conversion rates
        // 3. Update tour product popularity scores
        // 4. Generate sales reports

        await Task.Delay(50, cancellationToken); // Simulate processing
        
        _logger.LogInformation("Analytics processed for order confirmed: {OrderId}", orderEvent.OrderId);
    }

    private async Task ProcessOrderCancelledForAnalyticsAsync(OrderCancelledEvent orderEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing order cancelled event for analytics: Order {OrderId}, Reason: {Reason}", 
            orderEvent.OrderId, orderEvent.Reason);

        // Here you would:
        // 1. Track cancellation reasons
        // 2. Calculate cancellation rates
        // 3. Update tour product performance metrics
        // 4. Generate cancellation reports

        await Task.Delay(50, cancellationToken); // Simulate processing
        
        _logger.LogInformation("Analytics processed for order cancelled: {OrderId}", orderEvent.OrderId);
    }
}
