namespace WebShop.Application.DTOs;

/// <summary>
/// Material DTO for read operations
/// </summary>
public class MaterialDto
{
    public int MaterialID { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Material DTO for create operations
/// </summary>
public class MaterialCreateDto
{
    public string MaterialName { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Material DTO for update operations
/// </summary>
public class MaterialUpdateDto
{
    public string MaterialName { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
}
