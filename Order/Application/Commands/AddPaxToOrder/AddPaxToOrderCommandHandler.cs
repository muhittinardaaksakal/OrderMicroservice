using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;
using Order.Application.DTOs;
using Order.Domain.Entities;
using Order.Domain.Repositories;
using Order.Domain.ValueObjects;
using Order.Infrastructure.Data;

namespace Order.Application.Commands.AddPaxToOrder;

public class AddPaxToOrderCommandHandler : IRequestHandler<AddPaxToOrderCommand, OrderTourProductPaxDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly OrderDbContext _context;

    public AddPaxToOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        OrderDbContext context)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    public async Task<OrderTourProductPaxDto> Handle(AddPaxToOrderCommand request, CancellationToken cancellationToken)
    {
        // Get the order with its passengers
        var order = await _context.Orders
            .Include(o => o.TourProductPax)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
            
        if (order == null)
            throw new ArgumentException($"Order with ID {request.OrderId} not found");

        var name = new PersonName(request.FirstName, request.LastName);
        var email = new Email(request.Email);
        var birthDate = DateOnly.Parse(request.BirthDate);

        // Create new passenger directly with OrderId
        var newPax = new OrderTourProductPax(request.OrderId, name, birthDate, email);
        
        // Add passenger to database directly
        _context.OrderTourProductPax.Add(newPax);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<OrderTourProductPaxDto>(newPax);
    }
}
