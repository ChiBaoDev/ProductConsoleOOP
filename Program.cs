
using OOP_Day01.Models;

for(int i = 0; i < 5; i++)
{
    Product product = new Product(i + 1, $"Product {i + 1}", (i + 1) * 10.00m, (i + 1) * 2);
    Console.WriteLine($"Product: {product.Name}, Total Value: {product.GetTotalValue()}");
}
Product product6 = new Product(6, "Laptop", 1000.00m, -1);
if (product6.validate())
{
    Console.WriteLine($"Product: {product6.Name}, Total Value: {product6.GetTotalValue()}");
}
Product product7 = new Product(7, "", 500.00m, 5);
if (product7.validate())
product7.IncreaseStock(-2);
product7.DecreaseStock(10);
Student student1 = new Student(1, "Alice", 20);
student1.DateOfBirth();