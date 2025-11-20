using System;

public class Student
{
    public string name;
    public int age;
    public string course;
    public static string collegeName = "Tech University";
}

public class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}

public class ParameterDemo
{
    public void Increase(ref int number)
    {
        number += 10;
    }

    public void GetFullName(out string fullname)
    {
        fullname = "John Smith";
    }

    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}

public class Player
{
    public string playerName;
    public int level;
    public int health;

    public Player()
    {
        Console.WriteLine("Default constructor has been called");
        playerName = "Unknown";
        level = 1;
        health = 100;
    }

    public Player(string name, int lvl, int hp)
    {
        playerName = name;
        level = lvl;
        health = hp;
    }
}

public enum DayType
{
    Weekday,
    Weekend
}

public record Book(string Title, string Author, double Price);

public class Program
{
    public static void Main()
    {
        // Task1
        Student s1 = new Student();
        s1.name = "Niruta";
        s1.age = 23;
        s1.course = "IT";

        Student s2 = new Student();
        s2.name = "Nabina";
        s2.age = 24;
        s2.course = "Information Technology";

        Console.WriteLine(" Student 1 ");
        Console.WriteLine("Name:" + s1.name);
        Console.WriteLine("Age:" + s1.age);
        Console.WriteLine("Course:" + s1.course);

        Console.WriteLine(" Student 2 ");
        Console.WriteLine("Name:" + s2.name);
        Console.WriteLine("Age:" + s2.age);
        Console.WriteLine("Course:" + s2.course);

        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);

        // Task2
        Calculator calc = new Calculator();
        calc.PrintWelcome();

        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition:" + sum);

        int product1 = calc.Multiply(5, 3);
        Console.WriteLine("Multiplication (5*3):" + product1);

        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default):" + product2);

        // Task3
        ParameterDemo demo = new ParameterDemo();

        int value = 5;
        Console.WriteLine("Value before Increase:" + value);
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase:" + value);

        string myName;
        demo.GetFullName(out myName);
        Console.WriteLine("Full Name:" + myName);

        int totalSum = demo.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum of all numbers:" + totalSum);

        // Task4
        Player p1 = new Player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name:" + p1.playerName);
        Console.WriteLine("Level:" + p1.level);
        Console.WriteLine("Health:" + p1.health);

        Console.WriteLine("-------------------");

        Player p2 = new Player("Niru", 5, 100);
        Console.WriteLine("Player 2 details:");
        Console.WriteLine("Name:" + p2.playerName);
        Console.WriteLine("Level:" + p2.level);
        Console.WriteLine("Health:" + p2.health);

        // Task5
        Console.Write("Enter a day:");
        string inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }
        Console.WriteLine("It is:" + dayType);

        Book b1 = new Book("C# Basics", "Oskar Nepal", 450.50);
        Book b2 = b1 with { Title = "Advanced C#", Price = 550.75 };

        Console.WriteLine("\n---- First Book ---");
        Console.WriteLine($"Title: {b1.Title}");
        Console.WriteLine($"Author: {b1.Author}");
        Console.WriteLine($"Price: {b1.Price}");

        var (title, author, price) = b2;
        Console.WriteLine("\n--- Second Book (Deconstructed) ---");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");

        // Task6
        Console.Write("Enter marks:");
        int marksValue;
        if (!int.TryParse(Console.ReadLine(), out marksValue))
        {
            Console.WriteLine("Invalid input for marks.");
            return;
        }

        Console.Write("Enter total:");
        int totalValue;
        if (!int.TryParse(Console.ReadLine(), out totalValue))
        {
            Console.WriteLine("Invalid input for total.");
            return;
        }

        if (totalValue == 0)
        {
            Console.WriteLine("Total cannot be zero.");
            return;
        }

        double percentage = (double)marksValue / totalValue * 100;
        Console.WriteLine("Percentage = " + percentage.ToString("F2") + "%");
    }
}