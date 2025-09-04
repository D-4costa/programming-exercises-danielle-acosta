using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        bool playAgain = true;

        while (playAgain)
        {
            int magicNumber = random.Next(1, 101);
            int guess = -1;
            int attempts = 0;

            Console.WriteLine("Guess My Number (1-100)!");

            while (guess != magicNumber)
            {
                Console.Write("What is your guess? ");
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out guess))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                attempts++;

                if (guess < magicNumber)
                {
                    Console.WriteLine("Higher");
                }
                else if (guess > magicNumber)
                {
                    Console.WriteLine("Lower");
                }
                else
                {
                    Console.WriteLine("You guessed it!");
                    Console.WriteLine($"Attempts: {attempts}");
                }
            }

            Console.Write("Play again? (yes/no): ");
            string? response = Console.ReadLine();
            playAgain = response?.Trim().ToLower() == "yes";
        }
    }
}
