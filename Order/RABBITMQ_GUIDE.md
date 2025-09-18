# RabbitMQ Microservice Communication Guide

This guide shows you how to use RabbitMQ for microservice communication with your Order service.

## 🚀 Quick Start

### 1. Start RabbitMQ
```bash
# Using Docker Compose (recommended)
docker-compose up -d

# Or install RabbitMQ locally
# Windows: choco install rabbitmq
# macOS: brew install rabbitmq
# Linux: apt-get install rabbitmq-server
```

### 2. Access RabbitMQ Management UI
- URL: http://localhost:15672
- Username: `guest`
- Password: `guest`

### 3. Run Your Order Service
```bash
dotnet run
```

## 📋 Message Flow Overview

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Tour Service  │    │   Order Service │    │ Other Services  │
│                 │    │                 │    │                 │
│ Publishes:      │    │ Publishes:      │    │ Consumes:       │
│ • Tour Updated  │───▶│ • Order Created │───▶│ • Notifications │
│ • Tour Deleted  │    │ • Order Confirmed│   │ • Analytics     │
│                 │    │ • Order Cancelled│   │ • Reporting     │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

## 🔄 How to Use RabbitMQ

### 1. Publishing Messages (Order Service)

Your Order service automatically publishes these events:

#### Order Created Event
```csharp
// Automatically published when creating an order
var orderCreatedEvent = new OrderCreatedEvent
{
    OrderId = order.Id,
    TourProductId = order.TourProductId,
    Status = "Pending",
    OrderDate = DateTime.UtcNow,
    TotalAmount = 1000.00m,
    Currency = "USD"
};

await _messagePublisher.PublishAsync(
    orderCreatedEvent, 
    "order.exchange", 
    "order.created", 
    cancellationToken);
```

#### Order Confirmed Event
```csharp
// Automatically published when confirming an order
var orderConfirmedEvent = new OrderConfirmedEvent
{
    OrderId = order.Id,
    TourProductId = order.TourProductId,
    TotalAmount = 1000.00m,
    Currency = "USD",
    PaxCount = 2,
    ConfirmedAt = DateTime.UtcNow
};

await _messagePublisher.PublishAsync(
    orderConfirmedEvent, 
    "order.exchange", 
    "order.confirmed", 
    cancellationToken);
```

### 2. Consuming Messages (Other Services)

#### Example: Notification Service
```csharp
public class NotificationService
{
    private readonly IMessageConsumer _messageConsumer;

    public async Task StartListeningAsync()
    {
        // Listen to order created events
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "order.created.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendWelcomeEmailAsync(orderEvent);
            },
            cancellationToken);

        // Listen to order confirmed events
        await _messageConsumer.StartConsumingAsync<OrderConfirmedEvent>(
            "order.confirmed.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendBookingConfirmationAsync(orderEvent);
            },
            cancellationToken);
    }
}
```

#### Example: Analytics Service
```csharp
public class AnalyticsService
{
    public async Task StartProcessingAsync()
    {
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "analytics.queue",
            async (orderEvent, cancellationToken) =>
            {
                await UpdateOrderMetricsAsync(orderEvent);
                await UpdateTourPopularityAsync(orderEvent.TourProductId);
            },
            cancellationToken);
    }
}
```

### 3. Tour Service Integration

Your Tour service should publish these events:

#### Tour Product Updated
```csharp
public class TourService
{
    public async Task UpdateTourProductAsync(TourProduct tourProduct)
    {
        // Update tour product in database
        await _tourRepository.UpdateAsync(tourProduct);

        // Publish event to notify other services
        var eventMessage = new TourProductUpdatedEvent
        {
            TourProductId = tourProduct.Id,
            StartDate = tourProduct.StartDate,
            EndDate = tourProduct.EndDate,
            AdultLimit = tourProduct.AdultLimit,
            ChildLimit = tourProduct.ChildLimit,
            IsActive = tourProduct.IsActive,
            Price = tourProduct.Price,
            Currency = tourProduct.Currency
        };

        await _messagePublisher.PublishAsync(
            eventMessage,
            "tour.exchange",
            "tour.product.updated",
            cancellationToken);
    }
}
```

#### Tour Product Deleted
```csharp
public async Task DeleteTourProductAsync(Guid tourProductId)
{
    // Delete tour product from database
    await _tourRepository.DeleteAsync(tourProductId);

    // Publish event to notify other services
    var eventMessage = new TourProductDeletedEvent
    {
        TourProductId = tourProductId,
        DeletedAt = DateTime.UtcNow
    };

    await _messagePublisher.PublishAsync(
        eventMessage,
        "tour.exchange",
        "tour.product.deleted",
        cancellationToken);
}
```

## 🎯 Message Types

### Order Events (Published by Order Service)
- **OrderCreatedEvent**: New order created
- **OrderConfirmedEvent**: Order confirmed by customer
- **OrderCancelledEvent**: Order cancelled

### Tour Events (Published by Tour Service)
- **TourProductUpdatedEvent**: Tour product information updated
- **TourProductDeletedEvent**: Tour product deleted

### Validation Messages
- **TourProductValidationRequest**: Request to validate tour product
- **TourProductValidationResponse**: Response with validation results

## 🔧 Configuration

### RabbitMQ Settings (appsettings.json)
```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "OrderExchange": "order.exchange",
    "TourExchange": "tour.exchange",
    "OrderQueue": "order.queue",
    "TourQueue": "tour.queue",
    "ValidationQueue": "validation.queue"
  }
}
```

### Exchanges and Queues
- **order.exchange**: Order-related events
- **tour.exchange**: Tour-related events
- **validation.queue**: Tour product validation requests

## 📊 Monitoring

### RabbitMQ Management UI
1. Go to http://localhost:15672
2. Login with guest/guest
3. Check:
   - **Exchanges**: See all exchanges and their bindings
   - **Queues**: Monitor queue lengths and message rates
   - **Connections**: View active connections
   - **Messages**: Inspect message content

### Application Logs
Your Order service logs all RabbitMQ activities:
```
[INFO] Published OrderCreatedEvent for order 123e4567-e89b-12d3-a456-426614174000
[INFO] Received TourProductUpdatedEvent for tour product 987fcdeb-51a2-43d1-9f12-123456789abc
[INFO] Cancelled order 123e4567-e89b-12d3-a456-426614174000 due to deleted tour product
```

## 🧪 Testing

### Manual Testing
1. **Create an order** via API
2. **Check RabbitMQ Management UI** for published messages
3. **Update a tour product** in Tour service
4. **Verify order cancellation** if tour is deleted

### Integration Testing
```csharp
[Test]
public async Task OrderCreatedEvent_ShouldBePublished()
{
    // Arrange
    var command = new CreateOrderCommand(tourProductId: Guid.NewGuid());
    
    // Act
    var result = await _mediator.Send(command);
    
    // Assert
    // Verify message was published to RabbitMQ
    // Check RabbitMQ Management UI or use test containers
}
```

## 🚨 Error Handling

### Message Publishing Errors
- Messages are logged with full error details
- Publishing failures don't break the main flow
- Consider implementing retry mechanisms

### Message Consumption Errors
- Failed messages are rejected and requeued
- Dead letter queues can be configured for failed messages
- All errors are logged for debugging

## 🔒 Security

### Production Considerations
- Change default RabbitMQ credentials
- Use SSL/TLS for connections
- Implement proper authentication
- Configure firewall rules

### Example Production Configuration
```json
{
  "RabbitMQ": {
    "HostName": "rabbitmq.production.com",
    "Port": 5671,
    "UserName": "order-service",
    "Password": "secure-password",
    "VirtualHost": "/production",
    "UseSsl": true
  }
}
```

## 📈 Best Practices

1. **Idempotent Consumers**: Make sure message handlers can be safely retried
2. **Message Ordering**: Don't rely on message order unless using single queue
3. **Dead Letter Queues**: Configure DLQ for failed messages
4. **Monitoring**: Set up alerts for queue lengths and processing rates
5. **Testing**: Use test containers for integration testing
6. **Documentation**: Document all message contracts and flows

## 🎉 You're Ready!

Your Order service is now fully equipped with RabbitMQ! You can:

✅ **Publish order events** automatically  
✅ **Consume tour events** for real-time updates  
✅ **Integrate with other services** via messages  
✅ **Monitor message flow** via RabbitMQ Management UI  
✅ **Scale horizontally** with multiple consumers  

Start by running your Order service and checking the RabbitMQ Management UI to see the message flow in action!
