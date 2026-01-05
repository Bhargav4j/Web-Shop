namespace WebShop.Domain.Entities;

/// <summary>
/// Role entity - Note: This will be replaced with ASP.NET Core Identity
/// </summary>
public class Role
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }

    // Navigation properties
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
