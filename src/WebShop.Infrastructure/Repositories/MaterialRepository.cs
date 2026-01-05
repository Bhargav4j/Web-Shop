using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Infrastructure.Data;

namespace WebShop.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Material entity
/// </summary>
public class MaterialRepository : IMaterialRepository
{
    private readonly WebShopDbContext _context;
    private readonly ILogger<MaterialRepository> _logger;

    public MaterialRepository(WebShopDbContext context, ILogger<MaterialRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<Material>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all materials");
            return await _context.Materials
                .Where(m => m.IsActive)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all materials");
            throw;
        }
    }

    public async Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting material by id: {MaterialId}", id);
            return await _context.Materials
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MaterialID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting material by id: {MaterialId}", id);
            throw;
        }
    }

    public async Task<Material> AddAsync(Material material, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Adding new material: {MaterialName}", material.MaterialName);
            _context.Materials.Add(material);
            await _context.SaveChangesAsync(cancellationToken);
            return material;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding material: {MaterialName}", material.MaterialName);
            throw;
        }
    }

    public async Task<Material> UpdateAsync(Material material, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating material: {MaterialId}", material.MaterialID);
            _context.Materials.Update(material);
            await _context.SaveChangesAsync(cancellationToken);
            return material;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating material: {MaterialId}", material.MaterialID);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting material: {MaterialId}", id);
            var material = await _context.Materials.FindAsync(new object[] { id }, cancellationToken);
            if (material != null)
            {
                material.IsActive = false;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting material: {MaterialId}", id);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Materials.AnyAsync(m => m.MaterialID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if material exists: {MaterialId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Material>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching materials with term: {SearchTerm}", searchTerm);
            return await _context.Materials
                .Where(m => m.IsActive && m.MaterialName.Contains(searchTerm))
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching materials with term: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
