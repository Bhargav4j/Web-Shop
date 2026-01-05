using AutoMapper;
using Microsoft.Extensions.Logging;
using WebShop.Application.DTOs;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Application.Interfaces;

namespace WebShop.Application.Services;

/// <summary>
/// Service implementation for Delivery operations
/// </summary>
public class DeliveryService : IDeliveryService
{
    private readonly IDeliveryRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<DeliveryService> _logger;

    public DeliveryService(
        IDeliveryRepository repository,
        IMapper mapper,
        ILogger<DeliveryService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<DeliveryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all delivery services");
            var deliveries = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<DeliveryDto>>(deliveries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllAsync");
            throw;
        }
    }

    public async Task<DeliveryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting delivery by id: {DeliveryId}", id);
            var delivery = await _repository.GetByIdAsync(id, cancellationToken);
            return delivery != null ? _mapper.Map<DeliveryDto>(delivery) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetByIdAsync for id: {DeliveryId}", id);
            throw;
        }
    }

    public async Task<DeliveryDto> CreateAsync(DeliveryCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating delivery service: {DeliveryService}", dto.DeliveryService);
            var delivery = _mapper.Map<Delivery>(dto);
            var createdDelivery = await _repository.AddAsync(delivery, cancellationToken);
            return _mapper.Map<DeliveryDto>(createdDelivery);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateAsync for delivery: {DeliveryService}", dto.DeliveryService);
            throw;
        }
    }

    public async Task<DeliveryDto> UpdateAsync(int id, DeliveryUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating delivery: {DeliveryId}", id);
            var existingDelivery = await _repository.GetByIdAsync(id, cancellationToken);

            if (existingDelivery == null)
            {
                throw new KeyNotFoundException($"Delivery with id {id} not found");
            }

            _mapper.Map(dto, existingDelivery);
            existingDelivery.DeliveryID = id;

            var updatedDelivery = await _repository.UpdateAsync(existingDelivery, cancellationToken);
            return _mapper.Map<DeliveryDto>(updatedDelivery);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateAsync for delivery: {DeliveryId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting delivery: {DeliveryId}", id);
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteAsync for delivery: {DeliveryId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<DeliveryDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching delivery services with term: {SearchTerm}", searchTerm);
            var deliveries = await _repository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<DeliveryDto>>(deliveries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SearchAsync with term: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
