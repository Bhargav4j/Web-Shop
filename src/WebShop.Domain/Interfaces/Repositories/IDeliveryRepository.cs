using WebShop.Domain.Entities;

namespace WebShop.Domain.Interfaces.Repositories;

/// <summary>
/// Repository interface for Delivery entity operations
/// </summary>
public interface IDeliveryRepository
{
    Task<IEnumerable<Delivery>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Delivery?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Delivery> AddAsync(Delivery delivery, CancellationToken cancellationToken = default);
    Task UpdateAsync(Delivery delivery, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Delivery>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
