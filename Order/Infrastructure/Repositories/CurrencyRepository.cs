using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Repositories;
using Order.Infrastructure.Data;

namespace Order.Infrastructure.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly OrderDbContext _context;

    public CurrencyRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<Currency?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .FirstOrDefaultAsync(c => c.Code == code.ToUpperInvariant(), cancellationToken);
    }

    public async Task<IEnumerable<Currency>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Currency> AddAsync(Currency currency, CancellationToken cancellationToken = default)
    {
        _context.Currencies.Add(currency);
        await _context.SaveChangesAsync(cancellationToken);
        return currency;
    }

    public async Task<Currency> UpdateAsync(Currency currency, CancellationToken cancellationToken = default)
    {
        _context.Currencies.Update(currency);
        await _context.SaveChangesAsync(cancellationToken);
        return currency;
    }
}
