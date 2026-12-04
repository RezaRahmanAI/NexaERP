using NexaERP.Application.Interfaces;
using NexaERP.Domain.Entities;

namespace NexaERP.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task CreateCategoryAsync(string name, string description)
    {
        // business logic
        
        // domain model obj
        var category = new Category(name, description);
        
        // interface save
        await _categoryRepository.AddAsync(category);
    }
}