using AutoMapper;
using MediatR;
using Order.Application.DTOs;
using Order.Domain.Repositories;

namespace Order.Application.Queries.GetOrdersByTourProduct;

public class GetOrdersByTourProductQueryHandler : IRequestHandler<GetOrdersByTourProductQuery, IEnumerable<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetOrdersByTourProductQueryHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByTourProductQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByTourProductIdAsync(request.TourProductId, cancellationToken);
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}
