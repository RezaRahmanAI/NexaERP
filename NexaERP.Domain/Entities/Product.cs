namespace NexaERP.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Sku { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public decimal StockQuantity { get; private set; }
    public int CategoryId { get; private set; }
    // Navigation Property
    public Category Category { get; private set; }
    
    // ctor
    public Product(string name, string sku, string description, decimal price, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required");
        if (price < 0)
            throw new ArgumentException("Product price cannot be negative");
        
        Name = name.Trim();
        Sku = sku;
        Description = description;
        Price = price;
        CategoryId = categoryId;
        StockQuantity = 0;
    }
    
    // Business Logic : Stock Update way
    public void UpdateStockQty(decimal newStockQuantity)
    {
        if (newStockQuantity <= 0)
            throw new ArgumentException("Quantity to add must be greater than 0");
        StockQuantity += newStockQuantity;
    }

    public void RemoveStkQty(decimal qty)
    {
        if (qty <= 0)
            throw new ArgumentException("Quantity to remove must be greater than 0");
        StockQuantity -= qty;
    }
}