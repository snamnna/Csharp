using System;

namespace FirstProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please try to guess a word that relates to water and a hero: ");
            string guess = Console.ReadLine();
            string correctWord = "Aquaman";
            isGuessCorrect(guess, correctWord);
        }

        static Boolean isGuessCorrect(string guess, string correctWord)
        {
            
            Boolean result = true;

            while (guess != correctWord)
            {
                result = false;
                Console.WriteLine("Incorrect, " +  guess + " isn't correct, try again: ");
                guess = Console.ReadLine();
            }

            Console.WriteLine("Congratulations!");

            return result;
        }
    }
}