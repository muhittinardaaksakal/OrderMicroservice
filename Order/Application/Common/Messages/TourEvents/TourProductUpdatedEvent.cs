using MediatR;
using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.TourEvents;

public class TourProductUpdatedEvent : BaseMessage, INotification
{
    public Guid TourProductId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AdultLimit { get; set; }
    public int ChildLimit { get; set; }
    public bool IsActive { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
}
