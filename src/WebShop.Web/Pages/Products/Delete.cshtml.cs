using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebShop.Application.DTOs;
using WebShop.Application.Interfaces;

namespace WebShop.Web.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ILogger<DeleteModel> _logger;

    public DeleteModel(IProductService productService, ILogger<DeleteModel> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [BindProperty]
    public ProductDto? Product { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            Product = await _productService.GetByIdAsync(id);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading product for delete, id: {ProductId}", id);
            return RedirectToPage("./Index");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Product == null)
        {
            return NotFound();
        }

        try
        {
            await _productService.DeleteAsync(Product.ProductID);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product");
            ModelState.AddModelError(string.Empty, "An error occurred while deleting the product.");
            return Page();
        }
    }
}
