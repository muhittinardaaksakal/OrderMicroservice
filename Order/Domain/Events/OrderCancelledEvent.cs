using MediatR;
using Order.Domain.Common;

namespace Order.Domain.Events;

public class OrderCancelledEvent : IDomainEvent, INotification
{
    public Guid OrderId { get; }
    public Guid TourProductId { get; }
    public string Reason { get; }
    public DateTime OccurredOn { get; }

    public OrderCancelledEvent(Guid orderId, Guid tourProductId, string reason)
    {
        OrderId = orderId;
        TourProductId = tourProductId;
        Reason = reason;
        OccurredOn = DateTime.UtcNow;
    }
}
