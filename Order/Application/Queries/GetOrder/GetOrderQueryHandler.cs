using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.DTOs;
using Order.Domain.Repositories;
using Order.Infrastructure.Data;

namespace Order.Application.Queries.GetOrder;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;
    private readonly OrderDbContext _context;

    public GetOrderQueryHandler(IOrderRepository orderRepository, IMapper mapper, OrderDbContext context)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
        _context = context;
    }

    public async Task<OrderDto?> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        // Clear change tracker to ensure fresh data
        _context.ChangeTracker.Clear();
        
        // Get order with fresh data from database
        var order = await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
            
        return order == null ? null : _mapper.Map<OrderDto>(order);
    }
}
