using AutoMapper;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.DTOs;
using Order.Domain.Entities;
using Order.Domain.Repositories;
using Order.Domain.Services;

namespace Order.Application.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderDomainService _orderDomainService;
    private readonly ITourService _tourService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IMessagePublisher _messagePublisher;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IOrderDomainService orderDomainService,
        ITourService tourService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessagePublisher messagePublisher)
    {
        _orderRepository = orderRepository;
        _orderDomainService = orderDomainService;
        _tourService = tourService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _messagePublisher = messagePublisher;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Validate that the tour product exists and is available
        var tourProduct = await _tourService.GetTourProductAsync(request.TourProductId, cancellationToken);
        if (tourProduct == null)
            throw new ArgumentException($"Tour product with ID {request.TourProductId} not found");

        // Check if order can be created
        var canCreate = await _orderDomainService.CanCreateOrderAsync(request.TourProductId, cancellationToken);
        if (!canCreate)
            throw new InvalidOperationException("Cannot create order for this tour product");

        // Create the order
        var order = new Domain.Entities.Order(request.TourProductId, request.Notes);

        // Get tour product price and add it to the order
        var tourProductPrice = await _tourService.GetTourProductPriceAsync(request.TourProductId, cancellationToken);
        if (tourProductPrice != null)
        {
            var money = new Domain.ValueObjects.Money(tourProductPrice.Amount, tourProductPrice.Currency);
            // Note: In a real scenario, you'd need to get the currency ID from the currency service
            var currencyId = Guid.NewGuid(); // This should be resolved from the currency service
            order.AddTourProductPrice(request.TourProductId, money, currencyId);
        }

        // Save the order
        await _orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Publish order created event
        var orderCreatedEvent = new Application.Common.Messages.OrderEvents.OrderCreatedEvent
        {
            OrderId = order.Id,
            TourProductId = order.TourProductId,
            Status = order.Status.ToString(),
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount.Amount,
            Currency = order.TotalAmount.Currency,
            Notes = order.Notes
        };

        await _messagePublisher.PublishAsync(
            orderCreatedEvent, 
            "order.exchange", 
            "order.created", 
            cancellationToken);

        return _mapper.Map<OrderDto>(order);
    }
}
