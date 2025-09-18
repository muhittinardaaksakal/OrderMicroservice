using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid TourProductId,
    string? Notes = null
) : IRequest<OrderDto>;
