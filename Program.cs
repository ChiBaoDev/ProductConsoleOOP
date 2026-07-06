using System.Linq;
using OOP_Day01.Helpers;
using OOP_Day01.Interfaces;
using OOP_Day01.Models;
using OOP_Day01.Services;

IProductService service = new ProductService();

while (true)
{
    Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
    Console.WriteLine("1. Add Product");
    Console.WriteLine("2. View Products");
    Console.WriteLine("3. Find Product By Name");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("6. Low Stock Products");
    Console.WriteLine("7. Total Inventory Value");
    Console.WriteLine("0. Exit");

    int choice = MenuHelper.ReadInt("Choose: ");

    switch (choice)
    {
        case 1:
        {
            int id = MenuHelper.ReadInt("Id: ");

            if (service.GetById(id) != null)
            {
                Console.WriteLine("Product Id already exists.");
                break;
            }

            string name = MenuHelper.ReadString("Name: ");
            decimal price = MenuHelper.ReadDecimal("Price: ");
            int quantity = MenuHelper.ReadInt("Quantity: ");

            Product product = new Product(id, name, price, quantity);

            if (product.Validate())
            {
                service.Add(product);
                Console.WriteLine("Product added successfully.");
            }

            break;
        }

        case 2:
        {
            List<Product> products = service.GetAll();

            if (products.Count == 0)
            {
                Console.WriteLine("No products.");
                break;
            }

            foreach (Product product in products)
            {
                Console.WriteLine(product);
            }

            break;
        }

        case 3:
        {
            string keyword = MenuHelper.ReadString("Enter product name: ");

            var result = service.GetAll()
                                .Where(p => p.Name.Contains(keyword,
                                StringComparison.OrdinalIgnoreCase));

            if (!result.Any())
            {
                Console.WriteLine("Product not found.");
            }
            else
            {
                foreach (Product product in result)
                {
                    Console.WriteLine(product);
                }
            }

            break;
        }

        case 4:
        {
            int id = MenuHelper.ReadInt("Enter Product Id: ");

            Product product = service.GetById(id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                break;
            }

            Console.WriteLine("1. Update Price");
            Console.WriteLine("2. Update Quantity");

            int option = MenuHelper.ReadInt("Choose: ");

            if (option == 1)
            {
                product.Price = MenuHelper.ReadDecimal("New Price: ");
            }
            else if (option == 2)
            {
                product.Quantity = MenuHelper.ReadInt("New Quantity: ");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                break;
            }

            service.Update(product);

            Console.WriteLine("Updated successfully.");
            break;
        }

        case 5:
        {
            int id = MenuHelper.ReadInt("Enter Product Id: ");

            if (service.GetById(id) == null)
            {
                Console.WriteLine("Product not found.");
            }
            else
            {
                service.Delete(id);
                Console.WriteLine("Deleted successfully.");
            }

            break;
        }

        case 6:
        {
            int limit = MenuHelper.ReadInt("Enter stock limit: ");

            var lowStock = service.GetAll()
                                  .Where(p => p.Quantity < limit);

            if (!lowStock.Any())
            {
                Console.WriteLine("No low stock products.");
            }
            else
            {
                foreach (Product product in lowStock)
                {
                    Console.WriteLine(product);
                }
            }

            break;
        }
        case 7:
        {
            decimal totalValue = service.GetTotalInventoryValue();
            Console.WriteLine($"Total Inventory Value: {totalValue:C}");
            break;
        }
        case 0:
            return;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    MenuHelper.Pause();
    MenuHelper.Clear();
}