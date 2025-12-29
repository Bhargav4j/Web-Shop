namespace WebShop.Domain.Entities;

/// <summary>
/// Represents a delivery service option
/// </summary>
public class Delivery
{
    public int DeliveryID { get; set; }
    public string DeliveryService { get; set; } = string.Empty;
    public double DeliveryPrice { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string CreatedBy { get; set; } = "System";
    public string? ModifiedBy { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
