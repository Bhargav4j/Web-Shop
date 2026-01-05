using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Infrastructure.Data;

namespace WebShop.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Delivery entity
/// </summary>
public class DeliveryRepository : IDeliveryRepository
{
    private readonly WebShopDbContext _context;
    private readonly ILogger<DeliveryRepository> _logger;

    public DeliveryRepository(WebShopDbContext context, ILogger<DeliveryRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<Delivery>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all delivery services");
            return await _context.Deliveries
                .Where(d => d.IsActive)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all delivery services");
            throw;
        }
    }

    public async Task<Delivery?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting delivery by id: {DeliveryId}", id);
            return await _context.Deliveries
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DeliveryID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery by id: {DeliveryId}", id);
            throw;
        }
    }

    public async Task<Delivery> AddAsync(Delivery delivery, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Adding new delivery service: {DeliveryService}", delivery.DeliveryService);
            _context.Deliveries.Add(delivery);
            await _context.SaveChangesAsync(cancellationToken);
            return delivery;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding delivery service: {DeliveryService}", delivery.DeliveryService);
            throw;
        }
    }

    public async Task<Delivery> UpdateAsync(Delivery delivery, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating delivery: {DeliveryId}", delivery.DeliveryID);
            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync(cancellationToken);
            return delivery;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating delivery: {DeliveryId}", delivery.DeliveryID);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting delivery: {DeliveryId}", id);
            var delivery = await _context.Deliveries.FindAsync(new object[] { id }, cancellationToken);
            if (delivery != null)
            {
                delivery.IsActive = false;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting delivery: {DeliveryId}", id);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Deliveries.AnyAsync(d => d.DeliveryID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if delivery exists: {DeliveryId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Delivery>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching deliveries with term: {SearchTerm}", searchTerm);
            return await _context.Deliveries
                .Where(d => d.IsActive && d.DeliveryService.Contains(searchTerm))
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching deliveries with term: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
