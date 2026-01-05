namespace WebShop.Application.DTOs;

/// <summary>
/// Product DTO for read operations
/// </summary>
public class ProductDto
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
    public string? MaterialName { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Product DTO for create operations
/// </summary>
public class ProductCreateDto
{
    public string LargeImgPath { get; set; } = string.Empty;
    public string ThumbImgPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public double PricePerMeter { get; set; }
    public double Diameter { get; set; }
    public int MaterialID { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Product DTO for update operations
/// </summary>
public class ProductUpdateDto
{
    public string LargeImgPath { get; set; } = string.Empty;
    public string ThumbImgPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public double PricePerMeter { get; set; }
    public double Diameter { get; set; }
    public int MaterialID { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}
