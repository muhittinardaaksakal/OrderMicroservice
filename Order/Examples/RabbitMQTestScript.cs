using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;
using Order.Application.Common.Messages.TourEvents;

namespace Order.Examples;

/// <summary>
/// Test script to demonstrate RabbitMQ message publishing and consuming
/// Run this to test your RabbitMQ integration
/// </summary>
public class RabbitMQTestScript
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly IMessageConsumer _messageConsumer;
    private readonly ILogger<RabbitMQTestScript> _logger;

    public RabbitMQTestScript(
        IMessagePublisher messagePublisher,
        IMessageConsumer messageConsumer,
        ILogger<RabbitMQTestScript> logger)
    {
        _messagePublisher = messagePublisher;
        _messageConsumer = messageConsumer;
        _logger = logger;
    }

    /// <summary>
    /// Test publishing order events
    /// </summary>
    public async Task TestPublishingOrderEventsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("=== Testing Order Event Publishing ===");

        // Test Order Created Event
        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = Guid.NewGuid(),
            TourProductId = Guid.NewGuid(),
            Status = "Pending",
            OrderDate = DateTime.UtcNow,
            TotalAmount = 1500.00m,
            Currency = "USD",
            Notes = "Test order created via RabbitMQ"
        };

        await _messagePublisher.PublishAsync(
            orderCreatedEvent,
            "order.exchange",
            "order.created",
            cancellationToken);

        _logger.LogInformation("✅ Published OrderCreatedEvent: {OrderId}", orderCreatedEvent.OrderId);

        // Test Order Confirmed Event
        var orderConfirmedEvent = new OrderConfirmedEvent
        {
            OrderId = orderCreatedEvent.OrderId,
            TourProductId = orderCreatedEvent.TourProductId,
            TotalAmount = 1500.00m,
            Currency = "USD",
            PaxCount = 2,
            ConfirmedAt = DateTime.UtcNow
        };

        await _messagePublisher.PublishAsync(
            orderConfirmedEvent,
            "order.exchange",
            "order.confirmed",
            cancellationToken);

        _logger.LogInformation("✅ Published OrderConfirmedEvent: {OrderId}", orderConfirmedEvent.OrderId);

        // Test Order Cancelled Event
        var orderCancelledEvent = new OrderCancelledEvent
        {
            OrderId = orderCreatedEvent.OrderId,
            TourProductId = orderCreatedEvent.TourProductId,
            Reason = "Customer requested cancellation",
            CancelledAt = DateTime.UtcNow
        };

        await _messagePublisher.PublishAsync(
            orderCancelledEvent,
            "order.exchange",
            "order.cancelled",
            cancellationToken);

        _logger.LogInformation("✅ Published OrderCancelledEvent: {OrderId}", orderCancelledEvent.OrderId);
    }

    /// <summary>
    /// Test publishing tour events (simulating Tour service)
    /// </summary>
    public async Task TestPublishingTourEventsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("=== Testing Tour Event Publishing ===");

        var tourProductId = Guid.NewGuid();

        // Test Tour Product Updated Event
        var tourUpdatedEvent = new TourProductUpdatedEvent
        {
            TourProductId = tourProductId,
            StartDate = DateTime.UtcNow.AddDays(30),
            EndDate = DateTime.UtcNow.AddDays(37),
            AdultLimit = 25,
            ChildLimit = 15,
            IsActive = true,
            Price = 1200.00m,
            Currency = "USD"
        };

        await _messagePublisher.PublishAsync(
            tourUpdatedEvent,
            "tour.exchange",
            "tour.product.updated",
            cancellationToken);

        _logger.LogInformation("✅ Published TourProductUpdatedEvent: {TourProductId}", tourProductId);

        // Test Tour Product Deleted Event
        var tourDeletedEvent = new TourProductDeletedEvent
        {
            TourProductId = tourProductId,
            DeletedAt = DateTime.UtcNow
        };

        await _messagePublisher.PublishAsync(
            tourDeletedEvent,
            "tour.exchange",
            "tour.product.deleted",
            cancellationToken);

        _logger.LogInformation("✅ Published TourProductDeletedEvent: {TourProductId}", tourProductId);
    }

    /// <summary>
    /// Test consuming messages
    /// </summary>
    public async Task TestConsumingMessagesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("=== Testing Message Consumption ===");

        // Start consuming order events
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "test.order.created.queue",
            async (orderEvent, cancellationToken) =>
            {
                _logger.LogInformation("📥 Consumed OrderCreatedEvent: {OrderId}, Amount: {Amount} {Currency}",
                    orderEvent.OrderId, orderEvent.TotalAmount, orderEvent.Currency);
            },
            cancellationToken);

        await _messageConsumer.StartConsumingAsync<OrderConfirmedEvent>(
            "test.order.confirmed.queue",
            async (orderEvent, cancellationToken) =>
            {
                _logger.LogInformation("📥 Consumed OrderConfirmedEvent: {OrderId}, Pax: {PaxCount}",
                    orderEvent.OrderId, orderEvent.PaxCount);
            },
            cancellationToken);

        await _messageConsumer.StartConsumingAsync<TourProductUpdatedEvent>(
            "test.tour.updated.queue",
            async (tourEvent, cancellationToken) =>
            {
                _logger.LogInformation("📥 Consumed TourProductUpdatedEvent: {TourProductId}, Active: {IsActive}",
                    tourEvent.TourProductId, tourEvent.IsActive);
            },
            cancellationToken);

        _logger.LogInformation("✅ Started consuming messages from test queues");
    }

    /// <summary>
    /// Run all tests
    /// </summary>
    public async Task RunAllTestsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("🚀 Starting RabbitMQ Integration Tests");

        try
        {
            // Test publishing
            await TestPublishingOrderEventsAsync(cancellationToken);
            await Task.Delay(1000, cancellationToken); // Wait between tests

            await TestPublishingTourEventsAsync(cancellationToken);
            await Task.Delay(1000, cancellationToken);

            // Test consuming
            await TestConsumingMessagesAsync(cancellationToken);

            _logger.LogInformation("✅ All RabbitMQ tests completed successfully!");
            _logger.LogInformation("📊 Check RabbitMQ Management UI at http://localhost:15672 to see the messages");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ RabbitMQ tests failed");
            throw;
        }
    }
}
