using AutoMapper;
using Microsoft.Extensions.Logging;
using WebShop.Application.DTOs;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Application.Interfaces;

namespace WebShop.Application.Services;

/// <summary>
/// Service implementation for Order operations
/// </summary>
public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository repository,
        IMapper mapper,
        ILogger<OrderService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all orders");
            var orders = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllAsync");
            throw;
        }
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting order by id: {OrderId}", id);
            var order = await _repository.GetByIdAsync(id, cancellationToken);
            return order != null ? _mapper.Map<OrderDto>(order) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetByIdAsync for id: {OrderId}", id);
            throw;
        }
    }

    public async Task<OrderDto> CreateAsync(OrderCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating order for: {Email}", dto.Email);
            var order = _mapper.Map<Order>(dto);

            // Map order items
            if (dto.OrderedItems != null && dto.OrderedItems.Any())
            {
                order.OrderedItems = _mapper.Map<List<OrderItem>>(dto.OrderedItems);
            }

            var createdOrder = await _repository.AddAsync(order, cancellationToken);
            return _mapper.Map<OrderDto>(createdOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateAsync for order: {Email}", dto.Email);
            throw;
        }
    }

    public async Task<OrderDto> UpdateAsync(int id, OrderUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating order: {OrderId}", id);
            var existingOrder = await _repository.GetByIdAsync(id, cancellationToken);

            if (existingOrder == null)
            {
                throw new KeyNotFoundException($"Order with id {id} not found");
            }

            _mapper.Map(dto, existingOrder);
            existingOrder.OrderID = id;

            var updatedOrder = await _repository.UpdateAsync(existingOrder, cancellationToken);
            return _mapper.Map<OrderDto>(updatedOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateAsync for order: {OrderId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting order: {OrderId}", id);
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteAsync for order: {OrderId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching orders with term: {SearchTerm}", searchTerm);
            var orders = await _repository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SearchAsync with term: {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting orders by date range: {StartDate} to {EndDate}", startDate, endDate);
            var orders = await _repository.GetOrdersByDateRangeAsync(startDate, endDate, cancellationToken);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetOrdersByDateRangeAsync");
            throw;
        }
    }
}
