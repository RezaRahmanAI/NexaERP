using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexaERP.Application.Services;
using NexaERP.Domain.Entities;

namespace NexaERP.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }
    
    public record CreateProductRequest(string Name, decimal Price, string Sku, string Description, int CategoryId);

    [HttpPost]
    public async Task<ActionResult> CreateProduct([FromBody]CreateProductRequest request)
    {
        try
        {
            await _productService.CreateProductAsync(request.Name, request.Sku, request.Description, request.Price, request.CategoryId);
            return Ok(new { Message = "Product created successfully." });
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    } 

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        
        // Response DTO
        var response = products.Select(p => new
        {
            p.Id,
            p.Name,
            p.Price,
            p.Sku,
            p.Description,
            p.StockQuantity,
            CategoryName = p.Category?.Name
        });
        return Ok(response);
    }
}