using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessTheNumberGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome Player to the guessing game. ");
            int compRandomNumber = RandomNumber(1, 100);
            int playerNumber;
            int numbersGuessed;
            compRandomNumber = RandomNumber(1, 100);
            Queue<int> guessQueue = new Queue<int>();
            Stack<int> guessStack = new Stack<int>();

            int attempts = 1;
            do
            {
                Console.Write("Please guess a number between 1 and 100: ");
                int.TryParse(Console.ReadLine(), out playerNumber);
                if (playerNumber > 100 || playerNumber < 0)
                { 
                    Console.WriteLine("Invalid Entry. Please enter a number between 1-100");
                } 
                else if(playerNumber < compRandomNumber)
                {
                    Console.WriteLine("Too low! Please try again.");
                }
                else if(playerNumber > compRandomNumber)
                {
                    Console.WriteLine("Too high! Please try again.");  
                }
                else if(playerNumber == compRandomNumber)
                {
                    Console.WriteLine($"Congratulations! You guessed the number correctly.");
                    Console.WriteLine($"You guessed the number {compRandomNumber} in {attempts} attempts.");
                    attempts++;
                    guessQueue.Enqueue(playerNumber);
                    guessStack.Push(playerNumber);
                    break;
                }
                attempts++;
                guessQueue.Enqueue(playerNumber);
                guessStack.Push(playerNumber);
            } while (playerNumber != compRandomNumber) ;                
            
            Console.Write("Queue: ");
            foreach(var guess in guessQueue)
            {
                Console.Write($"{guess}, ");
            }

            Console.Write("Stack: ");
            foreach( var guess in guessStack)
            {
                Console.Write($"{guess}, ");
            }
        }

        static int RandomNumber(int min, int max)
        {
            Random randomNumber = new Random();
            return randomNumber.Next(min, max + 1);
        }
    }
}
