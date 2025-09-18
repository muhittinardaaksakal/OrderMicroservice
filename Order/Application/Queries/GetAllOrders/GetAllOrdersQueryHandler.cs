using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.DTOs;
using Order.Infrastructure.Data;

namespace Order.Application.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly IMapper _mapper;
    private readonly OrderDbContext _context;

    public GetAllOrdersQueryHandler(IMapper mapper, OrderDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        // Clear change tracker to ensure fresh data
        _context.ChangeTracker.Clear();
        
        // Get all orders with their related data
        var orders = await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
            
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}
