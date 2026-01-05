using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebShop.Domain.Entities;
using WebShop.Domain.Interfaces.Repositories;
using WebShop.Infrastructure.Data;

namespace WebShop.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Order entity
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly WebShopDbContext _context;
    private readonly ILogger<OrderRepository> _logger;

    public OrderRepository(WebShopDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting all orders");
            return await _context.Orders
                .Include(o => o.Delivery)
                .Include(o => o.OrderedItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.IsActive)
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all orders");
            throw;
        }
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting order by id: {OrderId}", id);
            return await _context.Orders
                .Include(o => o.Delivery)
                .Include(o => o.OrderedItems)
                    .ThenInclude(oi => oi.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order by id: {OrderId}", id);
            throw;
        }
    }

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Adding new order for: {Email}", order.Email);
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);
            return order;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding order for: {Email}", order.Email);
            throw;
        }
    }

    public async Task<Order> UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating order: {OrderId}", order.OrderID);
            _context.Orders.Update(order);
            await _context.SaveChangesAsync(cancellationToken);
            return order;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order: {OrderId}", order.OrderID);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting order: {OrderId}", id);
            var order = await _context.Orders.FindAsync(new object[] { id }, cancellationToken);
            if (order != null)
            {
                order.IsActive = false;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting order: {OrderId}", id);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Orders.AnyAsync(o => o.OrderID == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if order exists: {OrderId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Order>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching orders with term: {SearchTerm}", searchTerm);
            return await _context.Orders
                .Include(o => o.Delivery)
                .Include(o => o.OrderedItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.IsActive &&
                    (o.FirstName.Contains(searchTerm) ||
                     o.LastName.Contains(searchTerm) ||
                     o.Email.Contains(searchTerm) ||
                     o.PhoneNumber.Contains(searchTerm)))
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching orders with term: {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<IEnumerable<Order>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting orders by date range: {StartDate} to {EndDate}", startDate, endDate);
            return await _context.Orders
                .Include(o => o.Delivery)
                .Include(o => o.OrderedItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.IsActive && o.OrderDate >= startDate && o.OrderDate <= endDate)
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orders by date range");
            throw;
        }
    }
}
