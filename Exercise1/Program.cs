using System;

class Program
{
    static void Main()
    {
        Console.Write("What is your first name? ");
        string? firstName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(firstName))
        {
            Console.WriteLine("You must enter a first name.");
            return;
        }

        Console.Write("What is your last name? ");
        string? lastName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("You must enter a last name.");
            return;
        }

        Console.WriteLine($"Your name is {firstName}, {firstName} {lastName}.");
    }
}
