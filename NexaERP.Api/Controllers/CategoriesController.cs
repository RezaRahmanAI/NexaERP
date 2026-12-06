using Microsoft.AspNetCore.Mvc;
using NexaERP.Application.Services;

namespace NexaERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : Controller
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    
    public record CreateCategoryRequest(string Name, string Description);

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        try
        {
            await _categoryService.CreateCategoryAsync(request.Name, request.Description);
            return Ok(new { message = "Category created successfully" });    
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }
    
    // GET
    public IActionResult Index()
    {
        return View();
    }
}