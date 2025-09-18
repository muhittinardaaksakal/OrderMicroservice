using MediatR;

namespace Order.Application.Common.Contracts;

// Tour Service Event Contracts
public class TourCreatedEvent : INotification
{
    public Guid TourId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class TourProductCreatedEvent : INotification
{
    public Guid TourProductId { get; set; }
    public Guid TourId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AdultLimit { get; set; }
    public int ChildLimit { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class TourProductUpdatedEvent : INotification
{
    public Guid TourProductId { get; set; }
    public Guid TourId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AdultLimit { get; set; }
    public int ChildLimit { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class TourProductDeletedEvent : INotification
{
    public Guid TourProductId { get; set; }
    public Guid TourId { get; set; }
    public DateTime DeletedAt { get; set; }
}

// Order Service Event Contracts (for Tour Service to consume)
public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderConfirmedEvent
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int PaxCount { get; set; }
    public DateTime ConfirmedAt { get; set; }
}

public class OrderCancelledEvent
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; }
}
