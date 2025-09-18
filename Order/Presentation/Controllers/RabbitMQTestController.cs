using Microsoft.AspNetCore.Mvc;
using Order.Examples;

namespace Order.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RabbitMQTestController : ControllerBase
{
    private readonly RabbitMQTestScript _testScript;
    private readonly ILogger<RabbitMQTestController> _logger;

    public RabbitMQTestController(
        RabbitMQTestScript testScript,
        ILogger<RabbitMQTestController> logger)
    {
        _testScript = testScript;
        _logger = logger;
    }

    /// <summary>
    /// Test RabbitMQ message publishing
    /// </summary>
    [HttpPost("publish-order-events")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TestPublishingOrderEvents(CancellationToken cancellationToken)
    {
        try
        {
            await _testScript.TestPublishingOrderEventsAsync(cancellationToken);
            return Ok(new { message = "Order events published successfully. Check RabbitMQ Management UI." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish order events");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test RabbitMQ tour event publishing
    /// </summary>
    [HttpPost("publish-tour-events")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TestPublishingTourEvents(CancellationToken cancellationToken)
    {
        try
        {
            await _testScript.TestPublishingTourEventsAsync(cancellationToken);
            return Ok(new { message = "Tour events published successfully. Check RabbitMQ Management UI." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish tour events");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test RabbitMQ message consumption
    /// </summary>
    [HttpPost("start-consuming")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> StartConsumingMessages(CancellationToken cancellationToken)
    {
        try
        {
            await _testScript.TestConsumingMessagesAsync(cancellationToken);
            return Ok(new { message = "Message consumption started. Check application logs for consumed messages." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start message consumption");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Run all RabbitMQ tests
    /// </summary>
    [HttpPost("run-all-tests")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RunAllTests(CancellationToken cancellationToken)
    {
        try
        {
            await _testScript.RunAllTestsAsync(cancellationToken);
            return Ok(new { 
                message = "All RabbitMQ tests completed successfully!",
                instructions = new[] {
                    "Check RabbitMQ Management UI at http://localhost:15672",
                    "Check application logs for detailed message flow",
                    "Verify exchanges and queues are created",
                    "Monitor message publishing and consumption"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ tests failed");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get RabbitMQ connection status
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            status = "RabbitMQ integration is configured",
            rabbitmqManagementUrl = "http://localhost:15672",
            credentials = new { username = "guest", password = "guest" },
            exchanges = new[] { "order.exchange", "tour.exchange" },
            queues = new[] { "order.queue", "tour.queue", "validation.queue" },
            messageTypes = new[]
            {
                "OrderCreatedEvent",
                "OrderConfirmedEvent", 
                "OrderCancelledEvent",
                "TourProductUpdatedEvent",
                "TourProductDeletedEvent"
            }
        });
    }
}
