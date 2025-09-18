using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Repositories;
using Order.Infrastructure.Data;

namespace Order.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Domain.Entities.Order>> GetByTourProductIdAsync(Guid tourProductId, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .Where(o => o.TourProductId == tourProductId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Domain.Entities.Order>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(o => o.TourProductPrices)
            .Include(o => o.TourProductPax)
            .Where(o => o.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<Domain.Entities.Order> AddAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<Domain.Entities.Order> UpdateAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default)
    {
        // Clear the change tracker to avoid concurrency issues
        _context.ChangeTracker.Clear();
        
        // Re-attach the entity and mark as modified
        _context.Attach(order);
        _context.Entry(order).State = EntityState.Modified;
        
        // Also handle related entities
        foreach (var pax in order.TourProductPax)
        {
            _context.Attach(pax);
            _context.Entry(pax).State = EntityState.Modified;
        }
        
        foreach (var price in order.TourProductPrices)
        {
            _context.Attach(price);
            _context.Entry(price).State = EntityState.Modified;
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
