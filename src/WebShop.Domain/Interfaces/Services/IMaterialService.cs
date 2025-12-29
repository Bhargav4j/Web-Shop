using WebShop.Domain.Entities;

namespace WebShop.Domain.Interfaces.Services;

/// <summary>
/// Service interface for Material business logic
/// </summary>
public interface IMaterialService
{
    Task<IEnumerable<Material>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Material> CreateAsync(Material material, CancellationToken cancellationToken = default);
    Task UpdateAsync(Material material, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Material>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
