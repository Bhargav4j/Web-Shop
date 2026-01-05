using WebShop.Application.DTOs;

namespace WebShop.Application.Interfaces;

/// <summary>
/// Service interface for Delivery operations
/// </summary>
public interface IDeliveryService
{
    Task<IEnumerable<DeliveryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DeliveryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DeliveryDto> CreateAsync(DeliveryCreateDto dto, CancellationToken cancellationToken = default);
    Task<DeliveryDto> UpdateAsync(int id, DeliveryUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<DeliveryDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
