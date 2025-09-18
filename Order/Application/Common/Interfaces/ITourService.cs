namespace Order.Application.Common.Interfaces;

public interface ITourService
{
    Task<TourProductDto?> GetTourProductAsync(Guid tourProductId, CancellationToken cancellationToken = default);
    Task<bool> IsTourProductAvailableAsync(Guid tourProductId, int paxCount, CancellationToken cancellationToken = default);
    Task<TourProductPriceDto?> GetTourProductPriceAsync(Guid tourProductId, CancellationToken cancellationToken = default);
}

public class TourProductDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid TourId { get; set; }
    public int AdultLimit { get; set; }
    public int ChildLimit { get; set; }
    public string TourName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class TourProductPriceDto
{
    public Guid Id { get; set; }
    public Guid TourProductId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
}
