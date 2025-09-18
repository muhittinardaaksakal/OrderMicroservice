using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Queries.GetOrder;

public record GetOrderQuery(Guid OrderId) : IRequest<OrderDto?>;
