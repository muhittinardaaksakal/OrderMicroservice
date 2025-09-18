using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.OrderEvents;

public class OrderConfirmedEvent : BaseMessage
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int PaxCount { get; set; }
    public DateTime ConfirmedAt { get; set; }
}
