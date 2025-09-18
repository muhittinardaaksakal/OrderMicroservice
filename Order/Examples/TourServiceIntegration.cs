using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.TourEvents;

namespace Order.Examples;

/// <summary>
/// Example of how the Tour service should integrate with Order service via RabbitMQ
/// This is a reference implementation showing what the Tour service should do
/// </summary>
public class TourServiceIntegration
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<TourServiceIntegration> _logger;

    public TourServiceIntegration(IMessagePublisher messagePublisher, ILogger<TourServiceIntegration> logger)
    {
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    /// <summary>
    /// Example: Tour service should call this when a tour product is updated
    /// </summary>
    public async Task PublishTourProductUpdatedAsync(
        Guid tourProductId,
        DateTime startDate,
        DateTime endDate,
        int adultLimit,
        int childLimit,
        bool isActive,
        decimal? price = null,
        string? currency = null,
        CancellationToken cancellationToken = default)
    {
        var eventMessage = new TourProductUpdatedEvent
        {
            TourProductId = tourProductId,
            StartDate = startDate,
            EndDate = endDate,
            AdultLimit = adultLimit,
            ChildLimit = childLimit,
            IsActive = isActive,
            Price = price,
            Currency = currency
        };

        await _messagePublisher.PublishAsync(
            eventMessage,
            "tour.exchange",
            "tour.product.updated",
            cancellationToken);

        _logger.LogInformation("Published TourProductUpdatedEvent for tour product {TourProductId}", tourProductId);
    }

    /// <summary>
    /// Example: Tour service should call this when a tour product is deleted
    /// </summary>
    public async Task PublishTourProductDeletedAsync(
        Guid tourProductId,
        CancellationToken cancellationToken = default)
    {
        var eventMessage = new TourProductDeletedEvent
        {
            TourProductId = tourProductId,
            DeletedAt = DateTime.UtcNow
        };

        await _messagePublisher.PublishAsync(
            eventMessage,
            "tour.exchange",
            "tour.product.deleted",
            cancellationToken);

        _logger.LogInformation("Published TourProductDeletedEvent for tour product {TourProductId}", tourProductId);
    }
}
