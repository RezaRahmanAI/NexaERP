using Microsoft.EntityFrameworkCore;
using NexaERP.Application.Interfaces;
using NexaERP.Domain.Entities;
using NexaERP.Infrastructure.Data;

namespace NexaERP.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Product>> GetAllCategoryWithProducts()
    {
        return await _context.Products.Include(p => p.Category)
            .ToListAsync();
    }
}