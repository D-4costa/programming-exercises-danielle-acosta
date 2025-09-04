using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your grade percentage: ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("You must enter a number.");
            return;
        }

        if (!int.TryParse(input, out int grade))
        {
            Console.WriteLine("Invalid number entered.");
            return;
        }

        string letter;
        if (grade >= 90) letter = "A";
        else if (grade >= 80) letter = "B";
        else if (grade >= 70) letter = "C";
        else if (grade >= 60) letter = "D";
        else letter = "F";

        // Stretch challenge: +/-
        int lastDigit = grade % 10;
        if (letter != "F" && grade >= 60)
        {
            if (lastDigit >= 7) letter += "+";
            else if (lastDigit < 3) letter += "-";
        }

        Console.WriteLine($"Your grade is: {letter}");

        if (grade >= 70) Console.WriteLine("Congratulations! You passed the course.");
        else Console.WriteLine("Better luck next time!");
    }
}
