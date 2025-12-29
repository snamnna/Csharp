using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please try to guess a word that relates to water and a hero, you have 3 guesses: ");
            string guess = Console.ReadLine();
            string correctWord = "Aquaman";
            isGuessCorrect(guess, correctWord);
        }

        static Boolean isGuessCorrect(string guess, string correctWord)
        {
            
            Boolean result = true;
            int guessCount = 1;

            while ((guess != correctWord) && guessCount < 3)
            {
                Console.WriteLine("Guess count in the beginning of the while loop: " + guessCount);
                result = false;
                Console.WriteLine("Incorrect, " +  guess + " isn't correct, try again: ");
                guess = Console.ReadLine();
                guessCount++;
                Console.WriteLine("Guess count in the end of the while loop: " + guessCount);
            }

            if(guessCount >= 3)
            {
                Console.WriteLine("You lose the game!");
            }
            else
            {
                Console.WriteLine("Congratulations!");
            }
                

            return result;
        }
    }
}