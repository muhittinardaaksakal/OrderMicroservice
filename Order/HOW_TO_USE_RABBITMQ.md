# 🐰 How to Use RabbitMQ with Your Order Service

## 🚀 Quick Start (5 Minutes)

### Step 1: Start RabbitMQ
```bash
# Start RabbitMQ and SQL Server
docker-compose up -d

# Verify RabbitMQ is running
curl http://localhost:15672
```

### Step 2: Run Your Order Service
```bash
dotnet run
```

### Step 3: Test RabbitMQ Integration
```bash
# Test all RabbitMQ functionality
curl -X POST https://localhost:7000/api/rabbitmqtest/run-all-tests
```

### Step 4: Monitor Messages
- Open RabbitMQ Management UI: http://localhost:15672
- Login: guest/guest
- Check Exchanges and Queues tabs

## 📋 What Happens Automatically

### When You Create an Order:
1. **Order Created** → Publishes `OrderCreatedEvent` to RabbitMQ
2. **Order Confirmed** → Publishes `OrderConfirmedEvent` to RabbitMQ  
3. **Order Cancelled** → Publishes `OrderCancelledEvent` to RabbitMQ

### When Tour Service Updates:
1. **Tour Product Updated** → Order service receives `TourProductUpdatedEvent`
2. **Tour Product Deleted** → Order service automatically cancels related orders

## 🎯 How to Use in Your Applications

### 1. For Tour Service Integration

Your Tour service should publish these events:

```csharp
// When updating a tour product
var tourUpdatedEvent = new TourProductUpdatedEvent
{
    TourProductId = tourProductId,
    StartDate = newStartDate,
    EndDate = newEndDate,
    AdultLimit = 20,
    ChildLimit = 10,
    IsActive = true,
    Price = 1200.00m,
    Currency = "USD"
};

await _messagePublisher.PublishAsync(
    tourUpdatedEvent,
    "tour.exchange",
    "tour.product.updated",
    cancellationToken);
```

### 2. For Notification Service

Create a service that listens to order events:

```csharp
public class NotificationService
{
    public async Task StartListeningAsync()
    {
        // Listen to order events
        await _messageConsumer.StartConsumingAsync<OrderCreatedEvent>(
            "notification.order.created.queue",
            async (orderEvent, cancellationToken) =>
            {
                await SendWelcomeEmailAsync(orderEvent);
            },
            cancellationToken);
    }
}
```

### 3. For Analytics Service

Track order metrics:

```csharp
public class AnalyticsService
{
    public async Task StartProcessingAsync()
    {
        await _messageConsumer.StartConsumingAsync<OrderConfirmedEvent>(
            "analytics.order.confirmed.queue",
            async (orderEvent, cancellationToken) =>
            {
                await UpdateRevenueMetricsAsync(orderEvent);
            },
            cancellationToken);
    }
}
```

## 🔧 API Endpoints for Testing

### Test RabbitMQ Integration
```bash
# Test order event publishing
POST /api/rabbitmqtest/publish-order-events

# Test tour event publishing  
POST /api/rabbitmqtest/publish-tour-events

# Start message consumption
POST /api/rabbitmqtest/start-consuming

# Run all tests
POST /api/rabbitmqtest/run-all-tests

# Check status
GET /api/rabbitmqtest/status
```

### Create Real Orders (Triggers RabbitMQ Events)
```bash
# Create an order (automatically publishes OrderCreatedEvent)
POST /api/orders
{
  "tourProductId": "123e4567-e89b-12d3-a456-426614174000",
  "notes": "Test order"
}

# Add passenger (updates order)
POST /api/orders/{orderId}/pax
{
  "firstName": "John",
  "lastName": "Doe", 
  "email": "john@example.com",
  "birthDate": "1990-01-01"
}

# Confirm order (publishes OrderConfirmedEvent)
POST /api/orders/{orderId}/confirm
```

## 📊 Monitoring & Debugging

### RabbitMQ Management UI
- **URL**: http://localhost:15672
- **Login**: guest/guest
- **Check**:
  - Exchanges tab: See `order.exchange` and `tour.exchange`
  - Queues tab: Monitor message counts
  - Connections tab: Verify your service is connected

### Application Logs
Your Order service logs all RabbitMQ activities:
```
[INFO] Published OrderCreatedEvent for order 123e4567-e89b-12d3-a456-426614174000
[INFO] Received TourProductUpdatedEvent for tour product 987fcdeb-51a2-43d1-9f12-123456789abc
[INFO] Cancelled order 123e4567-e89b-12d3-a456-426614174000 due to deleted tour product
```

### Health Checks
```bash
# Check if RabbitMQ is accessible
curl http://localhost:15672/api/overview

# Check your service status
curl https://localhost:7000/api/rabbitmqtest/status
```

## 🔄 Message Flow Examples

### Complete Order Flow:
```
1. Customer creates order → OrderCreatedEvent published
2. Customer adds passengers → Order updated
3. Customer confirms order → OrderConfirmedEvent published
4. Tour service updates product → TourProductUpdatedEvent consumed
5. Tour service deletes product → TourProductDeletedEvent consumed → Orders cancelled
```

### Integration with Other Services:
```
Order Service → OrderConfirmedEvent → Notification Service → Send confirmation email
Order Service → OrderConfirmedEvent → Analytics Service → Update revenue metrics
Order Service → OrderConfirmedEvent → Inventory Service → Reserve resources
Tour Service → TourProductUpdatedEvent → Order Service → Update pricing
```

## 🛠️ Configuration

### Environment Variables (Optional)
```bash
# Override RabbitMQ settings
export RabbitMQ__HostName=your-rabbitmq-server
export RabbitMQ__UserName=your-username
export RabbitMQ__Password=your-password
```

### Production Settings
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

## 🚨 Troubleshooting

### Common Issues:

1. **RabbitMQ Connection Failed**
   - Check if RabbitMQ is running: `docker ps`
   - Verify connection string in appsettings.json
   - Check firewall settings

2. **Messages Not Appearing**
   - Check RabbitMQ Management UI
   - Verify exchange and queue names
   - Check application logs for errors

3. **Messages Not Consumed**
   - Ensure consumer is started
   - Check queue bindings in RabbitMQ Management UI
   - Verify message format matches expected type

### Debug Commands:
```bash
# Check RabbitMQ status
docker logs order-rabbitmq

# Check your service logs
dotnet run --verbosity detailed

# Test RabbitMQ connectivity
telnet localhost 5672
```

## 🎉 You're Ready!

Your Order service now has full RabbitMQ integration! You can:

✅ **Publish events** when orders are created/confirmed/cancelled  
✅ **Consume events** from Tour service for real-time updates  
✅ **Integrate with other services** via message queues  
✅ **Monitor message flow** via RabbitMQ Management UI  
✅ **Test everything** via the test endpoints  

**Next Steps:**
1. Run the test endpoints to verify everything works
2. Check RabbitMQ Management UI to see the message flow
3. Integrate your Tour service to publish events
4. Create other services that consume order events

**Happy Messaging! 🐰📨**
