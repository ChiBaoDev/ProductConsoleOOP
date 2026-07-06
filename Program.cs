
using OOP_Day01.Models;

for(int i = 0; i < 5; i++)
{
    Product product = new Product(i + 1, $"Product {i + 1}", (i + 1) * 10.00m, (i + 1) * 2);
    Console.WriteLine($"Product: {product.Name}, Total Value: {product.GetTotalValue()}");
}

Student student1 = new Student(1, "Alice", 20);
student1.DateOfBirth();