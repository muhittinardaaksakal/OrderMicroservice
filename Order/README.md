# Order Service

A microservice for managing tour orders built with Domain Driven Design (DDD) and Hexagonal Architecture principles.

## Architecture Overview

This service follows a clean architecture pattern with the following layers:

### Domain Layer (`Domain/`)
- **Entities**: Core business objects (Order, OrderTourProductPrice, OrderTourProductPax, Currency)
- **Value Objects**: Immutable objects (Money, Email, PersonName)
- **Domain Events**: Events that occur within the domain (OrderConfirmedEvent, OrderCancelledEvent)
- **Domain Services**: Business logic that doesn't belong to a single entity
- **Repositories**: Interfaces for data access

### Application Layer (`Application/`)
- **Commands**: Use cases that modify state (CreateOrder, AddPaxToOrder, ConfirmOrder)
- **Queries**: Use cases that read data (GetOrder, GetOrdersByTourProduct)
- **DTOs**: Data transfer objects for API communication
- **Interfaces**: Contracts for external services
- **Mappings**: AutoMapper profiles for object mapping
- **Validators**: FluentValidation rules for input validation

### Infrastructure Layer (`Infrastructure/`)
- **Data**: Entity Framework DbContext and configurations
- **Repositories**: Concrete implementations of domain repositories
- **Services**: External service implementations (TourService, DomainEventService)
- **Dependency Injection**: Service registration

### Presentation Layer (`Presentation/`)
- **Controllers**: REST API endpoints
- **Models**: Request/response models

## Features

- ✅ Create orders for tour products
- ✅ Add passengers to orders
- ✅ Confirm orders
- ✅ Get order details
- ✅ Get orders by tour product
- ✅ Currency management
- ✅ Domain events handling
- ✅ **RabbitMQ integration for microservice communication**
- ✅ **Asynchronous message publishing and consuming**
- ✅ **Event-driven architecture**
- ✅ Input validation
- ✅ Logging with Serilog
- ✅ Swagger documentation

## API Endpoints

### Orders
- `GET /api/orders/{id}` - Get order by ID
- `GET /api/orders/tour-product/{tourProductId}` - Get orders by tour product
- `POST /api/orders` - Create new order
- `POST /api/orders/{orderId}/pax` - Add passenger to order
- `POST /api/orders/{orderId}/confirm` - Confirm order

### Currencies
- `GET /api/currencies` - Get all active currencies
- `GET /api/currencies/{id}` - Get currency by ID
- `GET /api/currencies/code/{code}` - Get currency by code

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQL Server LocalDB (or SQL Server)
- RabbitMQ server
- Tour microservice running on port 7001

### Running the Application

1. **Start RabbitMQ and SQL Server** (using Docker Compose)
   ```bash
   docker-compose up -d
   ```

2. **Clone and navigate to the project**
   ```bash
   cd Order
   ```

3. **Restore packages**
   ```bash
   dotnet restore
   ```

4. **Update connection string** in `appsettings.json` if needed

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access Swagger UI**
   Navigate to `https://localhost:7000/swagger` (or the port shown in console)

7. **Access RabbitMQ Management UI**
   Navigate to `http://localhost:15672` (guest/guest)

### Database

The application uses Entity Framework Core with SQL Server. The database will be created automatically on first run using `EnsureCreatedAsync()`.

For production, consider using migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Configuration

### Connection String
Update the `DefaultConnection` in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OrderDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Tour Service Integration
Configure the tour service URL in `appsettings.json`:
```json
{
  "TourService": {
    "BaseUrl": "https://localhost:7001/"
  }
}
```

### RabbitMQ Configuration
Configure RabbitMQ settings in `appsettings.json`:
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

## Domain Model

Based on the provided ERD, the service manages:

- **Orders**: Main order entity with status tracking
- **OrderTourProductPrice**: Pricing information for orders
- **OrderTourProductPax**: Passenger information
- **Currency**: Currency management

### Business Rules

1. Orders can only be created for existing tour products
2. Orders must have at least one passenger to be confirmed
3. Orders must have pricing information to be confirmed
4. Only pending orders can be modified
5. Confirmed orders can be cancelled with a reason

## Testing

The service includes comprehensive validation and error handling:

- Input validation using FluentValidation
- Business rule validation in domain services
- Proper HTTP status codes and error messages
- Structured logging for debugging

## RabbitMQ Messaging

The service uses RabbitMQ for asynchronous microservice communication:

### Published Events
- **OrderCreatedEvent**: When a new order is created
- **OrderConfirmedEvent**: When an order is confirmed
- **OrderCancelledEvent**: When an order is cancelled

### Consumed Events
- **TourProductUpdatedEvent**: Updates from tour service
- **TourProductDeletedEvent**: Deletion notifications from tour service

### Message Queues
- `order.exchange`: Order-related events
- `tour.exchange`: Tour-related events
- `validation.queue`: Tour product validation requests

### Event-Driven Features
- Automatic order cancellation when tour products are deleted
- Real-time updates when tour product information changes
- Asynchronous validation requests to tour service

## Dependencies

- **MediatR**: CQRS pattern implementation
- **AutoMapper**: Object mapping
- **FluentValidation**: Input validation
- **Entity Framework Core**: Data access
- **RabbitMQ.Client**: Message broker integration
- **Serilog**: Structured logging
- **Swagger**: API documentation

## Hexagonal Architecture Benefits

1. **Testability**: Each layer can be tested independently
2. **Maintainability**: Clear separation of concerns
3. **Flexibility**: Easy to swap implementations
4. **Domain Focus**: Business logic is isolated and protected
5. **Technology Independence**: Domain layer doesn't depend on external frameworks
