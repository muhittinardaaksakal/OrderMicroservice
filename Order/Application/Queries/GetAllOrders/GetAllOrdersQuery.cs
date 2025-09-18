using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Queries.GetAllOrders;

public record GetAllOrdersQuery : IRequest<IEnumerable<OrderDto>>;
