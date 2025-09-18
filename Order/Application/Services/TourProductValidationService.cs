using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.Requests;
using Order.Application.Common.Messages.Responses;

namespace Order.Application.Services;

public class TourProductValidationService
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<TourProductValidationService> _logger;

    public TourProductValidationService(
        IMessagePublisher messagePublisher,
        ILogger<TourProductValidationService> logger)
    {
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task<TourProductValidationResponse?> ValidateTourProductAsync(
        Guid tourProductId, 
        int paxCount, 
        DateTime requestedDate,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new TourProductValidationRequest
            {
                TourProductId = tourProductId,
                PaxCount = paxCount,
                RequestedDate = requestedDate
            };

            // Publish validation request
            await _messagePublisher.PublishAsync(
                request, 
                "validation.queue", 
                cancellationToken);

            _logger.LogInformation("Published tour product validation request for {TourProductId}", tourProductId);

            // In a real scenario, you would wait for a response or implement a request-response pattern
            // For now, we'll return a mock response
            return new TourProductValidationResponse
            {
                TourProductId = tourProductId,
                IsValid = true,
                Price = 1000.00m,
                Currency = "USD",
                AvailableSlots = 20
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate tour product {TourProductId}", tourProductId);
            return null;
        }
    }
}
