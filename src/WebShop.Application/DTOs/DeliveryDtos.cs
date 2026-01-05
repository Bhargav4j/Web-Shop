namespace WebShop.Application.DTOs;

/// <summary>
/// Delivery DTO for read operations
/// </summary>
public class DeliveryDto
{
    public int DeliveryID { get; set; }
    public string DeliveryService { get; set; } = string.Empty;
    public double DeliveryPrice { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Delivery DTO for create operations
/// </summary>
public class DeliveryCreateDto
{
    public string DeliveryService { get; set; } = string.Empty;
    public double DeliveryPrice { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>
/// Delivery DTO for update operations
/// </summary>
public class DeliveryUpdateDto
{
    public string DeliveryService { get; set; } = string.Empty;
    public double DeliveryPrice { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}
