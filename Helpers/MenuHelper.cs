namespace OOP_Day01.Helpers;

public static class MenuHelper
{
    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }

            Console.WriteLine("Invalid number. Please try again.");
        }
    }

    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out decimal value))
            {
                return value;
            }

            Console.WriteLine("Invalid decimal number. Please try again.");
        }
    }

    public static string ReadString(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Input cannot be empty.");
        }
    }

    public static double ReadDouble(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out double value))
            {
                return value;
            }

            Console.WriteLine("Invalid number. Please try again.");
        }
    }

    public static bool ReadYesNo(string message)
    {
        while (true)
        {
            Console.Write($"{message} (Y/N): ");

            string? input = Console.ReadLine()?.Trim().ToUpper();

            if (input == "Y")
                return true;

            if (input == "N")
                return false;

            Console.WriteLine("Please enter Y or N.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    public static void Clear()
    {
        Console.Clear();
    }
}