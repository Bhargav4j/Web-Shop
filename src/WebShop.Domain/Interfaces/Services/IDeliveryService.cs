using WebShop.Domain.Entities;

namespace WebShop.Domain.Interfaces.Services;

/// <summary>
/// Service interface for Delivery business logic
/// </summary>
public interface IDeliveryService
{
    Task<IEnumerable<Delivery>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Delivery?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Delivery> CreateAsync(Delivery delivery, CancellationToken cancellationToken = default);
    Task UpdateAsync(Delivery delivery, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Delivery>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
