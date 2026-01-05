namespace WebShop.Domain.Entities;

/// <summary>
/// Delivery entity for delivery services
/// </summary>
public class Delivery
{
    public int DeliveryID { get; set; }
    public string DeliveryService { get; set; } = string.Empty;
    public double DeliveryPrice { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }

    // Navigation properties
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
