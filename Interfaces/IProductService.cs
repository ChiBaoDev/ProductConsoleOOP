using OOP_Day01.Models;

namespace OOP_Day01.Interfaces;
public interface IProductService
{
    void Add(Product product);

    List<Product> GetAll();

    Product GetById(int id);

    void Update(Product product);

    void Delete(int id);

    decimal GetTotalInventoryValue();
}