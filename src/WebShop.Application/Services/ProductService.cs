using AutoMapper;
using Microsoft.Extensions.Logging;
using WebShop.Application.DTOs;
using WebShop.Application.Interfaces;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;

namespace WebShop.Application.Services;

/// <summary>
/// Service implementation for Product operations
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository repository,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all products");
            var products = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllAsync");
            throw;
        }
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting product by id: {ProductId}", id);
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            return product != null ? _mapper.Map<ProductDto>(product) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetByIdAsync for id: {ProductId}", id);
            throw;
        }
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating product: {ProductName}", dto.Name);
            var product = _mapper.Map<Product>(dto);
            var createdProduct = await _repository.AddAsync(product, cancellationToken);
            return _mapper.Map<ProductDto>(createdProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateAsync for product: {ProductName}", dto.Name);
            throw;
        }
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating product: {ProductId}", id);
            var existingProduct = await _repository.GetByIdAsync(id, cancellationToken);

            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with id {id} not found");
            }

            _mapper.Map(dto, existingProduct);
            existingProduct.ProductID = id;

            var updatedProduct = await _repository.UpdateAsync(existingProduct, cancellationToken);
            return _mapper.Map<ProductDto>(updatedProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateAsync for product: {ProductId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting product: {ProductId}", id);
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteAsync for product: {ProductId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<ProductDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching products with term: {SearchTerm}", searchTerm);
            var products = await _repository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SearchAsync with term: {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<(IEnumerable<ProductDto> Products, int TotalCount)> GetProductsPagedAsync(int materialId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting paged products - Material: {MaterialId}, Page: {PageNumber}, Size: {PageSize}",
                materialId, pageNumber, pageSize);

            var products = await _repository.GetProductsPagedAsync(materialId, pageNumber, pageSize, cancellationToken);
            var totalCount = await _repository.GetTotalCountAsync(materialId, cancellationToken);

            return (_mapper.Map<IEnumerable<ProductDto>>(products), totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetProductsPagedAsync");
            throw;
        }
    }
}
