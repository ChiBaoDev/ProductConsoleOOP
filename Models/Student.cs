namespace OOP_Day01.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Student ID: {Id}, Name: {Name}, Age: {Age}");
    }
    public void DateOfBirth()
    {
        int currentYear = DateTime.Now.Year;
        int birthYear = currentYear - Age;
        Console.WriteLine($"Student {Name} was born in {birthYear}.");
    }
}