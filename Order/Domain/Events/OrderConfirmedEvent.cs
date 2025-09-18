using MediatR;
using Order.Domain.Common;
using Order.Domain.ValueObjects;

namespace Order.Domain.Events;

public class OrderConfirmedEvent : IDomainEvent, INotification
{
    public Guid OrderId { get; }
    public Guid TourProductId { get; }
    public Money TotalAmount { get; }
    public DateTime OccurredOn { get; }

    public OrderConfirmedEvent(Guid orderId, Guid tourProductId, Money totalAmount)
    {
        OrderId = orderId;
        TourProductId = tourProductId;
        TotalAmount = totalAmount;
        OccurredOn = DateTime.UtcNow;
    }
}
