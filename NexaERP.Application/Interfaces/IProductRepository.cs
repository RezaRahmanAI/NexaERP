using NexaERP.Domain.Entities;

namespace NexaERP.Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task<IEnumerable<Product>> GetAllCategoryWithProducts();
}