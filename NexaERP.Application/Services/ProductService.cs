using NexaERP.Application.Interfaces;
using NexaERP.Domain.Entities;

namespace NexaERP.Application.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task CreateProductAsync(string name,string sku, string description, decimal price, int categoryId)
    {
        var product = new Product(name, sku, description, price, categoryId);
        await _productRepository.AddAsync(product);
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllCategoryWithProducts();
    }
}