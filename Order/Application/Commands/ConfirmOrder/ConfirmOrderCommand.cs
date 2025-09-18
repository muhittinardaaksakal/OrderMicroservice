using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Commands.ConfirmOrder;

public record ConfirmOrderCommand(Guid OrderId) : IRequest<OrderDto>;
