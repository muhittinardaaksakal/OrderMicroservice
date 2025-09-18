using MediatR;
using Order.Application.Common.Contracts;
using Order.Application.Common.Interfaces;
using Order.Domain.Repositories;

namespace Order.Application.EventHandlers;

public class TourCreatedEventHandler : INotificationHandler<TourCreatedEvent>
{
    private readonly ILogger<TourCreatedEventHandler> _logger;

    public TourCreatedEventHandler(ILogger<TourCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(TourCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received TourCreatedEvent: Tour {TourId} - {TourName}", 
            notification.TourId, notification.TourName);

        // Here you could implement business logic like:
        // - Update local cache of available tours
        // - Notify other services
        // - Update analytics

        await Task.CompletedTask;
    }
}

public class TourProductCreatedEventHandler : INotificationHandler<TourProductCreatedEvent>
{
    private readonly ILogger<TourProductCreatedEventHandler> _logger;

    public TourProductCreatedEventHandler(ILogger<TourProductCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(TourProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received TourProductCreatedEvent: Product {TourProductId} for Tour {TourId} - {TourName}", 
            notification.TourProductId, notification.TourId, notification.TourName);

        // Here you could implement business logic like:
        // - Update local cache of available tour products
        // - Validate pricing
        // - Update inventory

        await Task.CompletedTask;
    }
}

public class TourProductUpdatedEventHandler : INotificationHandler<TourProductUpdatedEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<TourProductUpdatedEventHandler> _logger;

    public TourProductUpdatedEventHandler(
        IOrderRepository orderRepository,
        ILogger<TourProductUpdatedEventHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Handle(TourProductUpdatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received TourProductUpdatedEvent: Product {TourProductId} for Tour {TourId}", 
            notification.TourProductId, notification.TourId);

        // Business logic: Cancel pending orders if tour product is no longer active
        if (!notification.IsActive)
        {
            var pendingOrders = await _orderRepository.GetByTourProductIdAsync(notification.TourProductId, cancellationToken);
            var ordersToCancel = pendingOrders.Where(o => o.Status == Domain.Entities.OrderStatus.Pending);

            foreach (var order in ordersToCancel)
            {
                order.Cancel("Tour product is no longer available");
                await _orderRepository.UpdateAsync(order, cancellationToken);
                
                _logger.LogInformation("Cancelled order {OrderId} due to inactive tour product {TourProductId}", 
                    order.Id, notification.TourProductId);
            }
        }

        _logger.LogInformation("Processed TourProductUpdatedEvent for tour product {TourProductId}", 
            notification.TourProductId);
    }
}

public class TourProductDeletedEventHandler : INotificationHandler<TourProductDeletedEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<TourProductDeletedEventHandler> _logger;

    public TourProductDeletedEventHandler(
        IOrderRepository orderRepository,
        ILogger<TourProductDeletedEventHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task Handle(TourProductDeletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received TourProductDeletedEvent: Product {TourProductId} for Tour {TourId}", 
            notification.TourProductId, notification.TourId);

        // Business logic: Cancel all pending orders for deleted tour products
        var pendingOrders = await _orderRepository.GetByTourProductIdAsync(notification.TourProductId, cancellationToken);
        var ordersToCancel = pendingOrders.Where(o => o.Status == Domain.Entities.OrderStatus.Pending);

        foreach (var order in ordersToCancel)
        {
            order.Cancel("Tour product has been deleted");
            await _orderRepository.UpdateAsync(order, cancellationToken);
            
            _logger.LogInformation("Cancelled order {OrderId} due to deleted tour product {TourProductId}", 
                order.Id, notification.TourProductId);
        }

        _logger.LogInformation("Processed TourProductDeletedEvent for tour product {TourProductId}", 
            notification.TourProductId);
    }
}
