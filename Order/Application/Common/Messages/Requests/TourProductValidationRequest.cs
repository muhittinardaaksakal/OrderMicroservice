using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.Requests;

public class TourProductValidationRequest : BaseMessage
{
    public Guid TourProductId { get; set; }
    public int PaxCount { get; set; }
    public DateTime RequestedDate { get; set; }
}
