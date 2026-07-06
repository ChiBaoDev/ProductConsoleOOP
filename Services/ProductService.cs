using OOP_Day01.Interfaces;
using OOP_Day01.Models;

namespace OOP_Day01.Services;
public class ProductService : IProductService
{
    private List<Product> products;

    public ProductService()
    {
        products = new List<Product>();
    }

    public void Add(Product product)
    {
        products.Add(product);
    }

    public List<Product> GetAll()
    {
        return products;
    }

    public Product GetById(int id)
    {
        return products.Find(p => p.Id == id);
    }

    public void Update(Product product)
    {
        int index = products.FindIndex(p => p.Id == product.Id);
        if (index != -1)
        {
            products[index] = product;
        }
    }

    public void Delete(int id)
    {
        Product product = GetById(id);
        if (product != null)
        {
            products.Remove(product);
        }
    }
    public decimal GetTotalInventoryValue()
{
    decimal total = 0;

    foreach (var product in products)
    {
        total += product.Price * product.Quantity;
    }

    return total;
}
}