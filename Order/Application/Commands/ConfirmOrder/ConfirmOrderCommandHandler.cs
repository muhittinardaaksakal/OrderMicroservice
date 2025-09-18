using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;
using Order.Application.DTOs;
using Order.Domain.Repositories;
using Order.Infrastructure.Data;

namespace Order.Application.Commands.ConfirmOrder;

public class ConfirmOrderCommandHandler : IRequestHandler<ConfirmOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDomainEventService _domainEventService;
    private readonly OrderDbContext _context;

    public ConfirmOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDomainEventService domainEventService,
        OrderDbContext context)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _domainEventService = domainEventService;
        _context = context;
    }

    public async Task<OrderDto> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        // Clear change tracker to ensure fresh data
        _context.ChangeTracker.Clear();
        
        // Get order with fresh data from database to ensure all passengers are loaded
        var order = await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
            
        if (order == null)
            throw new ArgumentException($"Order with ID {request.OrderId} not found");

        order.Confirm();

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Publish domain events
        foreach (var domainEvent in order.DomainEvents)
        {
            await _domainEventService.PublishAsync(domainEvent, cancellationToken);
        }

        order.ClearDomainEvents();

        return _mapper.Map<OrderDto>(order);
    }
}
