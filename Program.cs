using System.Linq;
using OOP_Day01.Models;

List<Product> products = new List<Product>();

while (true)
{
    Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
    Console.WriteLine("1. Add Product");
    Console.WriteLine("2. View Products");
    Console.WriteLine("3. Find Product By Name");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("6. Low Stock Products");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    int choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            Product exist = products.Find(p => p.Id == id);

            if (exist != null)
            {
                Console.WriteLine("Product Id already exists.");
                break;
            }

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Product newProduct = new Product(id, name, price, quantity);

            if (newProduct.validate())
            {
                products.Add(newProduct);
                Console.WriteLine("Product added successfully.");
            }

            break;

        case 2:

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

        case 3:

            Console.Write("Enter product name: ");
            string keyword = Console.ReadLine();

            var result = products.Where(p =>
                p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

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

        case 4:

            Console.Write("Enter Product Id: ");
            int updateId = int.Parse(Console.ReadLine());

            Product updateProduct = products.Find(p => p.Id == updateId);

            if (updateProduct == null)
            {
                Console.WriteLine("Product not found.");
                break;
            }

            Console.WriteLine("1. Update Price");
            Console.WriteLine("2. Update Quantity");
            Console.Write("Choose: ");

            int updateChoice = int.Parse(Console.ReadLine());

            if (updateChoice == 1)
            {
                Console.Write("New Price: ");
                updateProduct.Price = decimal.Parse(Console.ReadLine());
            }
            else if (updateChoice == 2)
            {
                Console.Write("New Quantity: ");
                updateProduct.Quantity = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Updated successfully.");

            break;

        case 5:

            Console.Write("Enter Product Id: ");
            int deleteId = int.Parse(Console.ReadLine());

            Product deleteProduct = products.Find(p => p.Id == deleteId);

            if (deleteProduct == null)
            {
                Console.WriteLine("Product not found.");
            }
            else
            {
                products.Remove(deleteProduct);
                Console.WriteLine("Deleted successfully.");
            }

            break;

        case 6:

            Console.Write("Enter stock limit: ");
            int limit = int.Parse(Console.ReadLine());

            var lowStock = products.Where(p => p.Quantity < limit);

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

        case 0:
            return;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}