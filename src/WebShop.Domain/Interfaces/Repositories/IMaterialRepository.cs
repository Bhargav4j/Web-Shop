using WebShop.Domain.Entities;

namespace WebShop.Domain.Interfaces.Repositories;

/// <summary>
/// Repository interface for Material entity operations
/// </summary>
public interface IMaterialRepository
{
    Task<IEnumerable<Material>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Material> AddAsync(Material material, CancellationToken cancellationToken = default);
    Task UpdateAsync(Material material, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Material>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
