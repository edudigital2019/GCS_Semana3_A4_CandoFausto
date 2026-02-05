using InventoryApi.Models;

namespace InventoryApi.Services;

public class ProductStore
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> GetAll() => _products;

    public Product Add(Product p)
    {
        _products.Add(p);
        return p;
    }
}
