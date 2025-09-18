using Order.Domain.Common;
using Order.Domain.ValueObjects;
using Order.Domain.Events;

namespace Order.Domain.Entities;

public class Order : BaseEntity
{
    private readonly List<OrderTourProductPrice> _tourProductPrices = new();
    private readonly List<OrderTourProductPax> _tourProductPax = new();

    public Guid TourProductId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime OrderDate { get; private set; }
    public Money TotalAmount { get; private set; }
    public string? Notes { get; private set; }

    public IReadOnlyCollection<OrderTourProductPrice> TourProductPrices => _tourProductPrices.AsReadOnly();
    public IReadOnlyCollection<OrderTourProductPax> TourProductPax => _tourProductPax.AsReadOnly();

    private Order() { } // EF Core

    public Order(Guid tourProductId, string? notes = null)
    {
        TourProductId = tourProductId;
        Status = OrderStatus.Pending;
        OrderDate = DateTime.UtcNow;
        TotalAmount = new Money(0, "USD"); // Default currency
        Notes = notes;
    }

    public void AddTourProductPrice(Guid tourProductId, Money amount, Guid currencyId)
    {
        var orderTourProductPrice = new OrderTourProductPrice(tourProductId, amount, currencyId);
        _tourProductPrices.Add(orderTourProductPrice);
        
        RecalculateTotalAmount();
        UpdateTimestamp();
    }

    public void AddPax(PersonName name, DateOnly birthDate, Email email)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot add pax to a confirmed or cancelled order");

        var pax = new OrderTourProductPax(name, birthDate, email);
        _tourProductPax.Add(pax);
        
        UpdateTimestamp(); // Update timestamp to track changes
    }

    public void RemovePax(Guid paxId)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot remove pax from a confirmed or cancelled order");

        var pax = _tourProductPax.FirstOrDefault(p => p.Id == paxId);
        if (pax != null)
        {
            _tourProductPax.Remove(pax);
            UpdateTimestamp();
        }
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed");

        if (!_tourProductPrices.Any())
            throw new InvalidOperationException("Cannot confirm order without tour product prices");

        if (!_tourProductPax.Any())
            throw new InvalidOperationException("Cannot confirm order without passengers");

        Status = OrderStatus.Confirmed;
        UpdateTimestamp();

        // Raise domain event
        AddDomainEvent(new OrderConfirmedEvent(Id, TourProductId, TotalAmount));
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled");

        if (Status == OrderStatus.Confirmed)
        {
            // Business rule: confirmed orders might have different cancellation rules
            // For now, we allow cancellation but this could be more complex
        }

        Status = OrderStatus.Cancelled;
        Notes = string.IsNullOrWhiteSpace(Notes) ? reason : $"{Notes} | Cancelled: {reason}";
        UpdateTimestamp();

        // Raise domain event
        AddDomainEvent(new OrderCancelledEvent(Id, TourProductId, reason));
    }

    private void RecalculateTotalAmount()
    {
        if (!_tourProductPrices.Any())
        {
            TotalAmount = new Money(0, "USD");
            return;
        }

        // For simplicity, we'll assume all prices are in the same currency
        // In a real scenario, you might need currency conversion
        var total = _tourProductPrices.Sum(p => p.Amount.Amount);
        var currency = _tourProductPrices.First().Amount.Currency;
        TotalAmount = new Money(total, currency);
    }

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2
}
