using Order.Application.Common.Interfaces;
using Order.Domain.Services;

namespace Order.Infrastructure.Services;

public class OrderDomainService : IOrderDomainService
{
    private readonly ITourService _tourService;

    public OrderDomainService(ITourService tourService)
    {
        _tourService = tourService;
    }

    public async Task<bool> CanCreateOrderAsync(Guid tourProductId, CancellationToken cancellationToken = default)
    {
        // Check if tour product exists and is available
        var tourProduct = await _tourService.GetTourProductAsync(tourProductId, cancellationToken);
        return tourProduct != null;
    }

    public async Task<bool> IsTourProductAvailableAsync(Guid tourProductId, int paxCount, CancellationToken cancellationToken = default)
    {
        var tourProduct = await _tourService.GetTourProductAsync(tourProductId, cancellationToken);
        if (tourProduct == null)
            return false;

        // Check if the tour product has enough capacity
        var totalLimit = tourProduct.AdultLimit + tourProduct.ChildLimit;
        return paxCount <= totalLimit;
    }

    public async Task<decimal> CalculateOrderTotalAsync(Guid tourProductId, int adultCount, int childCount, CancellationToken cancellationToken = default)
    {
        var tourProductPrice = await _tourService.GetTourProductPriceAsync(tourProductId, cancellationToken);
        if (tourProductPrice == null)
            return 0;

        // Simple calculation - in a real scenario, you might have different prices for adults and children
        var totalPax = adultCount + childCount;
        return tourProductPrice.Amount * totalPax;
    }
}
