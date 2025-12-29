using Microsoft.Extensions.Logging;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Domain.Interfaces.Services;

namespace WebShop.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repository, ILogger<ProductService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving all products");
            return await _repository.GetAllAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.GetAllAsync");
            throw;
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving product {ProductId}", id);
            return await _repository.GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.GetByIdAsync for id {ProductId}", id);
            throw;
        }
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating new product");
            product.CreatedDate = DateTime.UtcNow;
            product.IsActive = true;
            return await _repository.AddAsync(product, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.CreateAsync");
            throw;
        }
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating product {ProductId}", product.ProductID);
            product.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(product, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.UpdateAsync for id {ProductId}", product.ProductID);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting product {ProductId}", id);
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.DeleteAsync for id {ProductId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching products with term {SearchTerm}", searchTerm);
            return await _repository.SearchAsync(searchTerm, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.SearchAsync");
            throw;
        }
    }

    public async Task<IEnumerable<Product>> GetByMaterialIdAsync(int materialId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving products by material {MaterialId}", materialId);
            return await _repository.GetByMaterialIdAsync(materialId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProductService.GetByMaterialIdAsync for material {MaterialId}", materialId);
            throw;
        }
    }
}
