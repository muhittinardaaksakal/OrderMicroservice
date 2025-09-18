using Order.Domain.Entities;

namespace Order.Domain.Repositories;

public interface ICurrencyRepository
{
    Task<Currency?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<Currency>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<Currency> AddAsync(Currency currency, CancellationToken cancellationToken = default);
    Task<Currency> UpdateAsync(Currency currency, CancellationToken cancellationToken = default);
}
