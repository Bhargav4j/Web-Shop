using AutoMapper;
using Microsoft.Extensions.Logging;
using WebShop.Application.DTOs;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Application.Interfaces;

namespace WebShop.Application.Services;

/// <summary>
/// Service implementation for Material operations
/// </summary>
public class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<MaterialService> _logger;

    public MaterialService(
        IMaterialRepository repository,
        IMapper mapper,
        ILogger<MaterialService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<MaterialDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all materials");
            var materials = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<MaterialDto>>(materials);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllAsync");
            throw;
        }
    }

    public async Task<MaterialDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting material by id: {MaterialId}", id);
            var material = await _repository.GetByIdAsync(id, cancellationToken);
            return material != null ? _mapper.Map<MaterialDto>(material) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetByIdAsync for id: {MaterialId}", id);
            throw;
        }
    }

    public async Task<MaterialDto> CreateAsync(MaterialCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating material: {MaterialName}", dto.MaterialName);
            var material = _mapper.Map<Material>(dto);
            var createdMaterial = await _repository.AddAsync(material, cancellationToken);
            return _mapper.Map<MaterialDto>(createdMaterial);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateAsync for material: {MaterialName}", dto.MaterialName);
            throw;
        }
    }

    public async Task<MaterialDto> UpdateAsync(int id, MaterialUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating material: {MaterialId}", id);
            var existingMaterial = await _repository.GetByIdAsync(id, cancellationToken);

            if (existingMaterial == null)
            {
                throw new KeyNotFoundException($"Material with id {id} not found");
            }

            _mapper.Map(dto, existingMaterial);
            existingMaterial.MaterialID = id;

            var updatedMaterial = await _repository.UpdateAsync(existingMaterial, cancellationToken);
            return _mapper.Map<MaterialDto>(updatedMaterial);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateAsync for material: {MaterialId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting material: {MaterialId}", id);
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteAsync for material: {MaterialId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<MaterialDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching materials with term: {SearchTerm}", searchTerm);
            var materials = await _repository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<MaterialDto>>(materials);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SearchAsync with term: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
