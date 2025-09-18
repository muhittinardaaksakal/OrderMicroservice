using MediatR;
using Order.Application.DTOs;

namespace Order.Application.Commands.AddPaxToOrder;

public record AddPaxToOrderCommand(
    Guid OrderId,
    string FirstName,
    string LastName,
    string Email,
    string BirthDate
) : IRequest<OrderTourProductPaxDto>;
