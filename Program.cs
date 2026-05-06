using System;
using System.Collections.Generic;
using System.Linq;
using WordGame.Models;
using WordGame.Services;
using WordGame.Utilities;
using WordGame.Exceptions;

namespace WordGame
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Guidelines guide = new Guidelines();
            int Choice;

            do
            {
                Console.WriteLine("\nWelcome to 'FIND THE WORD'");
                Console.WriteLine("1. Show game rules");
                Console.WriteLine("2. Feedback Rules");
                Console.WriteLine("3. Performance comments");
                Console.WriteLine("4. Play a game");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                Choice = int.Parse(Console.ReadLine());

                switch (Choice)
                {
                    case 1:
                        guide.GameRules();
                        break;

                    case 2:
                        guide.FeedbackRules();
                        break;

                    case 3:
                        guide.ResultCriteria();
                        break;

                    case 4:
                        GameService game = new GameService();
                        while (true)
                        {
                            try
                            {
                                Console.Write("Enter guess: ");
                                string input = Console.ReadLine().ToUpper();

                                var result = game.ProcessGuess(input);

                               
                                for (int i = 0; i < result.Guess.Length; i++)
                                {
                                    if (result.Feedback[i] == 'G')
                                        Console.ForegroundColor = ConsoleColor.Green;
                                    else if (result.Feedback[i] == 'Y')
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                    else
                                        Console.ForegroundColor = ConsoleColor.DarkGray;

                                    Console.Write(result.Guess[i] + " ");
                                }

                                Console.ResetColor();
                                Console.WriteLine();

                                if (result.IsCorrect)
                                {
                                    int attempt = game.AttemptsUsed();

                                    string[] comments = {
                                        "Genius!", "Excellent!", "Great job!",
                                        "Good work!", "Nice try!", "That was close!"
                                    };

                                    Console.WriteLine(comments[attempt - 1]);
                                    break;
                                }

                                if (game.IsGameOver())
                                {
                                    Console.WriteLine($"Game Over! Word was {game.GetSecret()}");
                                    break;
                                }
                            }
                            catch (InvalidGuessException ex)
                            {
                                Console.WriteLine("Error: " + ex.Message);
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("Thank you for playing");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (Choice != 5); 
        }
    }
}