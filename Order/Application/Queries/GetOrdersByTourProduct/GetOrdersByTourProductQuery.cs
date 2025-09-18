using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Queries.GetOrdersByTourProduct;

public record GetOrdersByTourProductQuery(Guid TourProductId) : IRequest<IEnumerable<OrderDto>>;
