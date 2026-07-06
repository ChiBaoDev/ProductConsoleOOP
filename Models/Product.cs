    namespace OOP_Day01.Models;

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
        public bool validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                Console.WriteLine("Product name cannot be empty.");
                return false;
            }
            if (Price < 0)
            {
                Console.WriteLine("Product price cannot be negative.");
                return false;
            }
            if (Quantity < 0)
            {
                Console.WriteLine("Product quantity cannot be negative.");
                return false;
            }
            return true;
        }
        public decimal GetTotalValue()
        {
            return Price * Quantity;
        }
        public void IncreaseStock (int amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Amount to increase cannot be negative.");
                return;
            }
            Quantity += amount;
        }
        public void DecreaseStock(int amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Amount to decrease cannot be negative.");
                return;
            }
            if (amount > Quantity)
            {
                Console.WriteLine("Not enough stock to decrease by the specified amount.");
                return;
            }
            Quantity -= amount;
        }
        public override string ToString()
            {
                return $"Id: {Id}, Name: {Name}, Price: {Price}, Quantity: {Quantity}";
            }
    }