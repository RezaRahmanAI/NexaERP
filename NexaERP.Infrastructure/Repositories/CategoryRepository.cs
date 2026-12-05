using Microsoft.EntityFrameworkCore;
using NexaERP.Application.Interfaces;
using NexaERP.Domain.Entities;
using NexaERP.Infrastructure.Data;

namespace NexaERP.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    
    private readonly ApplicationDbContext _dbContext;

    public CategoryRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<Category> GetByIdAsync(int id)
    {
        return await _dbContext.Categories.FindAsync(id);
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _dbContext.Categories.ToListAsync();
    }

    public async Task AddAsync(Category category)
    {
        await _dbContext.Categories.AddAsync(category);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _dbContext.Categories.Update(category);
        await _dbContext.SaveChangesAsync();
    }
}