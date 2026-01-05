using WebShop.Application.DTOs;

namespace WebShop.Application.Interfaces;

/// <summary>
/// Service interface for Material operations
/// </summary>
public interface IMaterialService
{
    Task<IEnumerable<MaterialDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MaterialDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<MaterialDto> CreateAsync(MaterialCreateDto dto, CancellationToken cancellationToken = default);
    Task<MaterialDto> UpdateAsync(int id, MaterialUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MaterialDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
