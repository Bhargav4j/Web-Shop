namespace WebShop.Domain.Entities;

/// <summary>
/// Product entity representing fishing cord products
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
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }

    // Navigation properties
    public virtual Material? Material { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
