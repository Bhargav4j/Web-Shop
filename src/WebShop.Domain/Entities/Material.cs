namespace WebShop.Domain.Entities;

/// <summary>
/// Represents a material type for fishing cords
/// </summary>
public class Material
{
    public int MaterialID { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string CreatedBy { get; set; } = "System";
    public string? ModifiedBy { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
