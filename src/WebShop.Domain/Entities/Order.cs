namespace WebShop.Domain.Entities;

/// <summary>
/// Order entity for customer orders
/// </summary>
public class Order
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
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }

    // Navigation properties
    public virtual ICollection<OrderItem> OrderedItems { get; set; } = new List<OrderItem>();
    public virtual Delivery? Delivery { get; set; }
}
