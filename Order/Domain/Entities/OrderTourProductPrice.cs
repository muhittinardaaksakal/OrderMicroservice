using Order.Domain.Common;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

public class OrderTourProductPrice : BaseEntity
{
    public Guid TourProductId { get; private set; }
    public Money Amount { get; private set; }
    public Guid CurrencyId { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private OrderTourProductPrice() { } // EF Core

    public OrderTourProductPrice(Guid tourProductId, Money amount, Guid currencyId)
    {
        TourProductId = tourProductId;
        Amount = amount;
        CurrencyId = currencyId;
    }

    public void SoftDelete()
    {
        DeletedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void Restore()
    {
        DeletedAt = null;
        UpdateTimestamp();
    }

    public bool IsDeleted => DeletedAt.HasValue;
}
