using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebShop.Application.DTOs;
using WebShop.Application.Interfaces;

namespace WebShop.Web.Pages.Products;

public class EditModel : PageModel
{
    private readonly IProductService _productService;
    private readonly IMaterialService _materialService;
    private readonly ILogger<EditModel> _logger;

    public EditModel(
        IProductService productService,
        IMaterialService materialService,
        ILogger<EditModel> logger)
    {
        _productService = productService;
        _materialService = materialService;
        _logger = logger;
    }

    [BindProperty]
    public ProductEditModel Input { get; set; } = new ProductEditModel();

    public SelectList Materials { get; set; } = new SelectList(new List<MaterialDto>(), "MaterialID", "MaterialName");

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            Input = new ProductEditModel
            {
                ProductID = product.ProductID,
                Name = product.Name,
                Description = product.Description,
                SKU = product.SKU,
                PricePerMeter = product.PricePerMeter,
                Diameter = product.Diameter,
                MaterialID = product.MaterialID,
                LargeImgPath = product.LargeImgPath,
                ThumbImgPath = product.ThumbImgPath
            };

            await LoadMaterialsAsync();
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading product for edit, id: {ProductId}", id);
            return RedirectToPage("./Index");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadMaterialsAsync();
            return Page();
        }

        try
        {
            var dto = new ProductUpdateDto
            {
                Name = Input.Name,
                Description = Input.Description,
                SKU = Input.SKU,
                PricePerMeter = Input.PricePerMeter,
                Diameter = Input.Diameter,
                MaterialID = Input.MaterialID,
                LargeImgPath = Input.LargeImgPath,
                ThumbImgPath = Input.ThumbImgPath,
                ModifiedBy = "Admin" // In production, use actual user identity
            };

            await _productService.UpdateAsync(Input.ProductID, dto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product");
            ModelState.AddModelError(string.Empty, "An error occurred while updating the product.");
            await LoadMaterialsAsync();
            return Page();
        }
    }

    private async Task LoadMaterialsAsync()
    {
        var materials = await _materialService.GetAllAsync();
        Materials = new SelectList(materials, "MaterialID", "MaterialName");
    }

    public class ProductEditModel
    {
        public int ProductID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public double PricePerMeter { get; set; }

        [Required]
        [Range(0.1, double.MaxValue)]
        public double Diameter { get; set; }

        [Required]
        public int MaterialID { get; set; }

        [Required]
        [StringLength(100)]
        public string LargeImgPath { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ThumbImgPath { get; set; } = string.Empty;
    }
}
