using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace OOP_Depedency_Injection_Assignments
{
    public interface IGameEngine
    {
        public void Play();
    }

    public class GuessNumberGame : IGameEngine
    {
        public void Play()
        {
            int range;
            bool isGuessed = false;
            int playerGuess;

            Console.WriteLine("Playing Guess Number Game...");
            Console.WriteLine("Starting the game.");
            Console.WriteLine("Please enter the range you wanna guess in");
            while (!int.TryParse(Console.ReadLine(), out range) || range <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid range.");
            }
            Console.WriteLine($"A random number between 1 and {range} has been generated. Player, start guessing!");
            while (!isGuessed)
            {
                int randomNumber = new Random().Next(1, range + 1);
                Console.WriteLine("Player, please enter your guess:");
                while (!int.TryParse(Console.ReadLine(), out playerGuess) || playerGuess < 1 || playerGuess > range)
                {
                    Console.WriteLine($"Invalid input. Please enter a valid guess between 1 and {range}.");
                }
                if (playerGuess == randomNumber)
                {
                    Console.WriteLine($"Player guessed the number {randomNumber} correctly!");
                    isGuessed = true;
                    break;
                }
                else
                {
                    Console.WriteLine($"Player guessed {playerGuess}. Try again!");
                }
            }
        }
    }

    public class RockPaperScissorsGame : IGameEngine
    {
        public void Play()
        {
            Console.WriteLine("Playing Rock Paper Scissors Game...");
            Console.WriteLine("Starting the game.");
            string[] choices = { "Rock", "Paper", "Scissors" };
            Random random = new Random();
            while (true)
            {
                Console.WriteLine("Please enter your choice (Rock, Paper, Scissors) or type 'exit' to quit:");
                string? playerChoice = Console.ReadLine()!;
                if (playerChoice.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Exiting the game.");
                    break;
                }
                if (!choices.Contains(playerChoice, StringComparer.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }
                string computerChoice = choices[random.Next(choices.Length)];
                Console.WriteLine($"Computer chose: {computerChoice}");
                if (playerChoice.Equals(computerChoice, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("It's a tie!");
                }
                else if ((playerChoice.Equals("Rock", StringComparison.OrdinalIgnoreCase) && computerChoice.Equals("Scissors", StringComparison.OrdinalIgnoreCase)) ||
                         (playerChoice.Equals("Paper", StringComparison.OrdinalIgnoreCase) && computerChoice.Equals("Rock", StringComparison.OrdinalIgnoreCase)) ||
                         (playerChoice.Equals("Scissors", StringComparison.OrdinalIgnoreCase) && computerChoice.Equals("Paper", StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Player wins!");
                }
                else
                {
                    Console.WriteLine("Computer wins!");
                }
            }
        }
    }

    public class GameRunner : IGameEngine
    {
        private readonly IGameEngine _gameEngine;
        public GameRunner(IGameEngine gameEngine)
        {
            _gameEngine = gameEngine;
        }
        public void Play()
        {
            _gameEngine.Play();
            Console.WriteLine("Game played successfully.");
        }
    }
}
