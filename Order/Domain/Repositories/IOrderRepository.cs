using Order.Domain.Entities;

namespace Order.Domain.Repositories;

public interface IOrderRepository
{
    Task<Domain.Entities.Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Order>> GetByTourProductIdAsync(Guid tourProductId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Order>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Order> AddAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Order> UpdateAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
