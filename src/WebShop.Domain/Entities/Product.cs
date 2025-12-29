namespace WebShop.Domain.Entities;

/// <summary>
/// Represents a fishing cord product in the system
/// </summary>
public class Product
{
    public int ProductID { get; set; }
    public string LargeImgPath { get; set; } = string.Empty;
    public string ThumbImgPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public double PricePerMeter { get; set; }
    public double Diameter { get; set; }
    public int MaterialID { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string CreatedBy { get; set; } = "System";
    public string? ModifiedBy { get; set; }

    public virtual Material? Material { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
