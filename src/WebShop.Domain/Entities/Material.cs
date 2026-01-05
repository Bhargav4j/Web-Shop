namespace WebShop.Domain.Entities;

/// <summary>
/// Material entity for product materials
/// </summary>
public class Material
{
    public int MaterialID { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }

    // Navigation properties
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
