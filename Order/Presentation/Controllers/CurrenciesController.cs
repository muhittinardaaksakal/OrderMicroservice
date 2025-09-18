using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs;
using Order.Domain.Repositories;

namespace Order.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrenciesController : ControllerBase
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly ILogger<CurrenciesController> _logger;

    public CurrenciesController(ICurrencyRepository currencyRepository, ILogger<CurrenciesController> logger)
    {
        _currencyRepository = currencyRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all active currencies
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active currencies</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CurrencyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CurrencyDto>>> GetActiveCurrencies(CancellationToken cancellationToken)
    {
        var currencies = await _currencyRepository.GetAllActiveAsync(cancellationToken);
        var currencyDtos = currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            Code = c.Code,
            ExchangeRate = c.ExchangeRate,
            IsActive = c.IsActive
        });

        return Ok(currencyDtos);
    }

    /// <summary>
    /// Get currency by ID
    /// </summary>
    /// <param name="id">Currency ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Currency details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CurrencyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CurrencyDto>> GetCurrency(Guid id, CancellationToken cancellationToken)
    {
        var currency = await _currencyRepository.GetByIdAsync(id, cancellationToken);
        
        if (currency == null)
        {
            return NotFound($"Currency with ID {id} not found");
        }

        var currencyDto = new CurrencyDto
        {
            Id = currency.Id,
            Name = currency.Name,
            Code = currency.Code,
            ExchangeRate = currency.ExchangeRate,
            IsActive = currency.IsActive
        };

        return Ok(currencyDto);
    }

    /// <summary>
    /// Get currency by code
    /// </summary>
    /// <param name="code">Currency code (e.g., USD, EUR)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Currency details</returns>
    [HttpGet("code/{code}")]
    [ProducesResponseType(typeof(CurrencyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CurrencyDto>> GetCurrencyByCode(string code, CancellationToken cancellationToken)
    {
        var currency = await _currencyRepository.GetByCodeAsync(code, cancellationToken);
        
        if (currency == null)
        {
            return NotFound($"Currency with code {code} not found");
        }

        var currencyDto = new CurrencyDto
        {
            Id = currency.Id,
            Name = currency.Name,
            Code = currency.Code,
            ExchangeRate = currency.ExchangeRate,
            IsActive = currency.IsActive
        };

        return Ok(currencyDto);
    }
}
