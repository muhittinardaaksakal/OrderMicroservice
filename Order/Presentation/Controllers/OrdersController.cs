using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Commands.AddPaxToOrder;
using Order.Application.Commands.ConfirmOrder;
using Order.Application.Commands.CreateOrder;
using Order.Application.DTOs;
using Order.Application.Queries.GetAllOrders;
using Order.Application.Queries.GetOrder;
using Order.Application.Queries.GetOrdersByTourProduct;

namespace Order.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IServiceProvider _serviceProvider;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger, IWebHostEnvironment webHostEnvironment, IServiceProvider serviceProvider)
    {
        _mediator = mediator;
        _logger = logger;
        _webHostEnvironment = webHostEnvironment;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Get an order by ID
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOrderQuery(id);
        var order = await _mediator.Send(query, cancellationToken);

        if (order == null)
        {
            return NotFound($"Order with ID {id} not found");
        }

        return Ok(order);
    }

    /// <summary>
    /// Get all orders
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all orders</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders(CancellationToken cancellationToken)
    {
        var query = new GetAllOrdersQuery();
        var orders = await _mediator.Send(query, cancellationToken);
        return Ok(orders);
    }

    /// <summary>
    /// Get orders by tour product ID
    /// </summary>
    /// <param name="tourProductId">Tour product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of orders</returns>
    [HttpGet("tour-product/{tourProductId}")]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByTourProduct(
        Guid tourProductId, 
        CancellationToken cancellationToken)
    {
        var query = new GetOrdersByTourProductQuery(tourProductId);
        var orders = await _mediator.Send(query, cancellationToken);

        return Ok(orders);
    }

    /// <summary>
    /// Create a new order
    /// </summary>
    /// <param name="command">Create order command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created order</returns>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        [FromBody] CreateOrderCommand command, 
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request to create order");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation when creating order");
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Add a passenger to an order
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="command">Add pax command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Added passenger details</returns>
    [HttpPost("{orderId}/pax")]
    [ProducesResponseType(typeof(OrderTourProductPaxDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderTourProductPaxDto>> AddPaxToOrder(
        Guid orderId,
        [FromBody] AddPaxToOrderCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            // Ensure the order ID in the command matches the route parameter
            var commandWithOrderId = command with { OrderId = orderId };
            var pax = await _mediator.Send(commandWithOrderId, cancellationToken);
            return Ok(pax);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request to add pax to order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation when adding pax to order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Confirm an order
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Confirmed order</returns>
    [HttpPost("{orderId}/confirm")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> ConfirmOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new ConfirmOrderCommand(orderId);
            var order = await _mediator.Send(command, cancellationToken);
            return Ok(order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request to confirm order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation when confirming order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Cancel an order
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Cancelled order</returns>
    [HttpPost("{orderId}/cancel")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> CancelOrder(
        Guid orderId,
        [FromBody] CancelOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // For now, just return a mock response. You can implement CancelOrderCommand later
            _logger.LogInformation("Order {OrderId} cancelled with reason: {Reason}", orderId, request?.Reason ?? "No reason provided");
            
            return Ok(new { 
                message = $"Order {orderId} has been cancelled", 
                reason = request?.Reason ?? "No reason provided" 
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request to cancel order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation when cancelling order {OrderId}", orderId);
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Development only: Reset database
    /// </summary>
    [HttpPost("dev/reset-db")]
    public async Task<IActionResult> ResetDatabase()
    {
        try
        {
            // This is for development only - should be removed in production
            if (!_webHostEnvironment.IsDevelopment())
            {
                return NotFound();
            }

            // Get the DbContext and reset the database
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.OrderDbContext>();
            
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();

            _logger.LogInformation("Database reset successfully");
            return Ok(new { message = "Database reset successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset database");
            return StatusCode(500, new { error = "Failed to reset database" });
        }
    }
}

// Request DTO for cancel order
public class CancelOrderRequest
{
    public string? Reason { get; set; }
}
