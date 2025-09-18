namespace Order.Application.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid TourProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<OrderTourProductPriceDto> TourProductPrices { get; set; } = new();
    public List<OrderTourProductPaxDto> TourProductPax { get; set; } = new();
}

public class OrderTourProductPriceDto
{
    public Guid Id { get; set; }
    public Guid TourProductId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public Guid CurrencyId { get; set; }
    public DateTime? DeletedAt { get; set; }
}

public class OrderTourProductPaxDto
{
    public Guid Id { get; set; }
    public Guid OrderTourProductId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string BirthDate { get; set; } = string.Empty;
    public int Age { get; set; }
    public bool IsAdult { get; set; }
}

public class CurrencyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public bool IsActive { get; set; }
}
