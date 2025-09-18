using Order.Application.Common.Messages;

namespace Order.Application.Common.Messages.Responses;

public class TourProductValidationResponse : BaseMessage
{
    public Guid TourProductId { get; set; }
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
    public int AvailableSlots { get; set; }
}
