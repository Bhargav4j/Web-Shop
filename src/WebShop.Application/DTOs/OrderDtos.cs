namespace WebShop.Application.DTOs;

/// <summary>
/// Order DTO for read operations
/// </summary>
public class OrderDto
{
    public int OrderID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Town { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public double? SummaryPrice { get; set; }
    public DateTime OrderDate { get; set; }
    public int DeliveryID { get; set; }
    public string? DeliveryService { get; set; }
    public double? DeliveryPrice { get; set; }
    public List<OrderItemDto> OrderedItems { get; set; } = new List<OrderItemDto>();
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Order DTO for create operations
/// </summary>
public class OrderCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Town { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public double? SummaryPrice { get; set; }
    public int DeliveryID { get; set; }
    public List<OrderItemCreateDto> OrderedItems { get; set; } = new List<OrderItemCreateDto>();
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Order DTO for update operations
/// </summary>
public class OrderUpdateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Town { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public double? SummaryPrice { get; set; }
    public int DeliveryID { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}

/// <summary>
/// OrderItem DTO for read operations
/// </summary>
public class OrderItemDto
{
    public int OrderItemID { get; set; }
    public int ProductID { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}

/// <summary>
/// OrderItem DTO for create operations
/// </summary>
public class OrderItemCreateDto
{
    public int ProductID { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}
