using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.OrderEvents;

public class OrderCreatedEvent : BaseMessage
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
