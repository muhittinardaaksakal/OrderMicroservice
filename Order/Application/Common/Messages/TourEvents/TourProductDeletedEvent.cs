using MediatR;
using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.TourEvents;

public class TourProductDeletedEvent : BaseMessage, INotification
{
    public Guid TourProductId { get; set; }
    public DateTime DeletedAt { get; set; }
}
