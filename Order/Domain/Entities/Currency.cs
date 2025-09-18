using Order.Domain.Common;

namespace Order.Domain.Entities;

public class Currency : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public decimal ExchangeRate { get; private set; }
    public bool IsActive { get; private set; }

    private Currency() { } // EF Core

    public Currency(string name, string code, decimal exchangeRate = 1.0m)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Currency name cannot be empty", nameof(name));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Currency code cannot be empty", nameof(code));

        if (exchangeRate <= 0)
            throw new ArgumentException("Exchange rate must be positive", nameof(exchangeRate));

        Name = name.Trim();
        Code = code.ToUpperInvariant().Trim();
        ExchangeRate = exchangeRate;
        IsActive = true;
    }

    public void UpdateExchangeRate(decimal newRate)
    {
        if (newRate <= 0)
            throw new ArgumentException("Exchange rate must be positive", nameof(newRate));

        ExchangeRate = newRate;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }
}
