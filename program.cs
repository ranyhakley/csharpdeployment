// program.cs - A simple C# number guessing console game.

using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("     Welcome to the Guess the Number Game!        ");
        Console.WriteLine("--------------------------------------------------");

        bool playAgain = true;
        Random random = new Random();

        while (playAgain)
        {
            // Generate a random number between 1 and 100
            int numberToGuess = random.Next(1, 101);
            int userGuess = 0;
            int guessCount = 0;
            bool isCorrect = false;

            Console.WriteLine("\nI have selected a number between 1 and 100. Can you guess it?");

            while (!isCorrect)
            {
                Console.Write("Enter your guess: ");
                string input = Console.ReadLine();

                // Validate the user's input
                if (int.TryParse(input, out userGuess))
                {
                    guessCount++;

                    // Provide hints based on the guess
                    if (userGuess < numberToGuess)
                    {
                        Console.WriteLine("Your guess is too low. Try again!");
                    }
                    else if (userGuess > numberToGuess)
                    {
                        Console.WriteLine("Your guess is too high. Try again!");
                    }
                    else
                    {
                        isCorrect = true;
                    }
                }
                else
                {
                    // Handle invalid input
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }

            Console.WriteLine($"\nCongratulations! You guessed the number in {guessCount} attempts.");

            // Ask the user if they want to play again
            Console.Write("Do you want to play again? (yes/no): ");
            string playAgainInput = Console.ReadLine().ToLower();

            if (playAgainInput != "yes")
            {
                playAgain = false;
            }
        }

        Console.WriteLine("\nThank you for playing! Goodbye.");
    }
}