using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Messages.OrderEvents;
using Order.Application.Common.Messages.TourEvents;

namespace Order.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceCommunicationController : ControllerBase
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly IMessageConsumer _messageConsumer;
    private readonly ITourService _tourService;
    private readonly ILogger<ServiceCommunicationController> _logger;

    public ServiceCommunicationController(
        IMessagePublisher messagePublisher,
        IMessageConsumer messageConsumer,
        ITourService tourService,
        ILogger<ServiceCommunicationController> logger)
    {
        _messagePublisher = messagePublisher;
        _messageConsumer = messageConsumer;
        _tourService = tourService;
        _logger = logger;
    }

    /// <summary>
    /// Order Service'den Tour Service'e event gönder
    /// </summary>
    [HttpPost("send-order-event")]
    public async Task<IActionResult> SendOrderEvent([FromBody] SendOrderEventRequest request)
    {
        try
        {
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = request.OrderId,
                TourProductId = request.TourProductId,
                Status = request.Status,
                OrderDate = DateTime.UtcNow,
                TotalAmount = request.TotalAmount,
                Currency = request.Currency,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _messagePublisher.PublishAsync(
                orderEvent,
                "order.exchange",
                "order.created"
            );

            _logger.LogInformation("Order event sent: {OrderId}", request.OrderId);
            return Ok(new { message = "Order event sent successfully", orderId = request.OrderId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send order event");
            return StatusCode(500, new { error = "Failed to send order event" });
        }
    }

    /// <summary>
    /// Tour Service'den gelen event'i simüle et
    /// </summary>
    [HttpPost("simulate-tour-event")]
    public async Task<IActionResult> SimulateTourEvent([FromBody] SimulateTourEventRequest request)
    {
        try
        {
            switch (request.EventType.ToLower())
            {
                case "updated":
                    var updatedEvent = new TourProductUpdatedEvent
                    {
                        TourProductId = request.TourProductId,
                        StartDate = request.StartDate ?? DateTime.UtcNow.AddDays(30),
                        EndDate = request.EndDate ?? DateTime.UtcNow.AddDays(37),
                        AdultLimit = request.AdultLimit ?? 25,
                        ChildLimit = request.ChildLimit ?? 15,
                        IsActive = request.IsActive ?? true,
                        Price = request.Price ?? 1200.00m,
                        Currency = request.Currency ?? "USD"
                    };

                    await _messagePublisher.PublishAsync(
                        updatedEvent,
                        "tour.exchange",
                        "tour.product.updated"
                    );
                    break;

                case "deleted":
                    var deletedEvent = new TourProductDeletedEvent
                    {
                        TourProductId = request.TourProductId,
                        DeletedAt = DateTime.UtcNow
                    };

                    await _messagePublisher.PublishAsync(
                        deletedEvent,
                        "tour.exchange",
                        "tour.product.deleted"
                    );
                    break;

                default:
                    return BadRequest(new { error = "Invalid event type. Use 'updated' or 'deleted'" });
            }

            _logger.LogInformation("Tour event simulated: {EventType} for {TourProductId}", 
                request.EventType, request.TourProductId);
            
            return Ok(new { message = $"Tour {request.EventType} event sent successfully", tourProductId = request.TourProductId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to simulate tour event");
            return StatusCode(500, new { error = "Failed to simulate tour event" });
        }
    }

    /// <summary>
    /// HTTP ile Tour Service'e istek gönder
    /// </summary>
    [HttpGet("tour-product/{tourProductId}")]
    public async Task<IActionResult> GetTourProduct(Guid tourProductId)
    {
        try
        {
            _logger.LogInformation("🎯 ServiceCommunicationController: GetTourProduct called with {TourProductId}", tourProductId);
            
            var tourProduct = await _tourService.GetTourProductAsync(tourProductId);
            
            _logger.LogInformation("📦 ServiceCommunicationController: TourService returned {Result}", tourProduct != null ? "tour product" : "null");
            
            if (tourProduct == null)
            {
                _logger.LogWarning("❌ ServiceCommunicationController: Tour product not found for {TourProductId}", tourProductId);
                return NotFound(new { message = "Tour product not found" });
            }

            _logger.LogInformation("✅ ServiceCommunicationController: Successfully returning tour product for {TourProductId}", tourProductId);
            return Ok(tourProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get tour product {TourProductId}", tourProductId);
            return StatusCode(500, new { error = "Failed to get tour product" });
        }
    }

    /// <summary>
    /// Tour product'ın müsait olup olmadığını kontrol et
    /// </summary>
    [HttpGet("tour-product/{tourProductId}/availability")]
    public async Task<IActionResult> CheckAvailability(Guid tourProductId, [FromQuery] int paxCount = 2)
    {
        try
        {
            var isAvailable = await _tourService.IsTourProductAvailableAsync(tourProductId, paxCount);
            
            return Ok(new { 
                tourProductId, 
                paxCount, 
                isAvailable,
                message = isAvailable ? "Tour product is available" : "Tour product is not available"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check availability for tour product {TourProductId}", tourProductId);
            return StatusCode(500, new { error = "Failed to check availability" });
        }
    }

    /// <summary>
    /// Tour product fiyatını al
    /// </summary>
    [HttpGet("tour-product/{tourProductId}/price")]
    public async Task<IActionResult> GetTourProductPrice(Guid tourProductId)
    {
        try
        {
            var price = await _tourService.GetTourProductPriceAsync(tourProductId);
            
            if (price == null)
            {
                return NotFound(new { message = "Tour product price not found" });
            }

            return Ok(price);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get tour product price {TourProductId}", tourProductId);
            return StatusCode(500, new { error = "Failed to get tour product price" });
        }
    }

    /// <summary>
    /// RabbitMQ mesaj tüketimini başlat
    /// </summary>
    [HttpPost("start-consuming")]
    public async Task<IActionResult> StartConsuming()
    {
        try
        {
            // Order events için tüketim başlat
            await _messageConsumer.StartConsumingAsync<TourProductUpdatedEvent>(
                "order.tour.updated.queue",
                async (tourEvent, cancellationToken) =>
                {
                    _logger.LogInformation("📥 Received TourProductUpdatedEvent: {TourProductId}, Active: {IsActive}",
                        tourEvent.TourProductId, tourEvent.IsActive);
                    
                    // Burada order service'de tour product güncellemesi işlenir
                    // Örneğin: pending order'ları iptal et
                }
            );

            await _messageConsumer.StartConsumingAsync<TourProductDeletedEvent>(
                "order.tour.deleted.queue",
                async (tourEvent, cancellationToken) =>
                {
                    _logger.LogInformation("📥 Received TourProductDeletedEvent: {TourProductId}",
                        tourEvent.TourProductId);
                    
                    // Burada order service'de tour product silinmesi işlenir
                    // Örneğin: tüm pending order'ları iptal et
                }
            );

            _logger.LogInformation("Message consumption started");
            return Ok(new { message = "Message consumption started successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start message consumption");
            return StatusCode(500, new { error = "Failed to start message consumption" });
        }
    }
}

// Request DTOs
public class SendOrderEventRequest
{
    public Guid OrderId { get; set; }
    public Guid TourProductId { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Notes { get; set; }
}

public class SimulateTourEventRequest
{
    public string EventType { get; set; } = string.Empty; // "updated" or "deleted"
    public Guid TourProductId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? AdultLimit { get; set; }
    public int? ChildLimit { get; set; }
    public bool? IsActive { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
}
