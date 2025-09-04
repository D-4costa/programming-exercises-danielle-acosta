using System;

class Program
{
    static void DisplayMessage()
    {
        Console.WriteLine("Welcome to the program!");
    }

    static void DisplayPersonalMessage(string name)
    {
        Console.WriteLine($"Hello {name}, nice to meet you!");
    }

    static int AddNumbers(int a, int b)
    {
        return a + b;
    }

    static void Main()
    {
        DisplayMessage();

        Console.Write("What is your name? ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("You must enter a name.");
            return;
        }

        DisplayPersonalMessage(name);

        Console.Write("Enter the first number: ");
        int.TryParse(Console.ReadLine(), out int num1);

        Console.Write("Enter the second number: ");
        int.TryParse(Console.ReadLine(), out int num2);

        int sum = AddNumbers(num1, num2);
        Console.WriteLine($"The sum is: {sum}");
    }
}
