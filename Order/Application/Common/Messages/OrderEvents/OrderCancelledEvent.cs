using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.OrderEvents;

public class OrderCancelledEvent : BaseMessage
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; }
}
