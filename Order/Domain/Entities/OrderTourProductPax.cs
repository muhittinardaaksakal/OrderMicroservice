using Order.Domain.Common;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

public class OrderTourProductPax : BaseEntity
{
    public Guid OrderTourProductId { get; private set; }
    public PersonName Name { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public Email Email { get; private set; }

    private OrderTourProductPax() { } // EF Core

    public OrderTourProductPax(PersonName name, DateOnly birthDate, Email email)
    {
        Name = name;
        BirthDate = birthDate;
        Email = email;
    }

    public OrderTourProductPax(Guid orderTourProductId, PersonName name, DateOnly birthDate, Email email)
    {
        OrderTourProductId = orderTourProductId;
        Name = name;
        BirthDate = birthDate;
        Email = email;
    }

    public int Age => DateTime.UtcNow.Year - BirthDate.Year;

    public bool IsAdult => Age >= 18;

    public bool IsChild => Age < 18;
}
