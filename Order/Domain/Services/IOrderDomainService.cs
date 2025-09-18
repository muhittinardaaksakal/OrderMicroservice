using Order.Domain.Entities;

namespace Order.Domain.Services;

public interface IOrderDomainService
{
    Task<bool> CanCreateOrderAsync(Guid tourProductId, CancellationToken cancellationToken = default);
    Task<bool> IsTourProductAvailableAsync(Guid tourProductId, int paxCount, CancellationToken cancellationToken = default);
    Task<decimal> CalculateOrderTotalAsync(Guid tourProductId, int adultCount, int childCount, CancellationToken cancellationToken = default);
}
