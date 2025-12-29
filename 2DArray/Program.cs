using System;

namespace Csharp
{
    class Project
    {
        static void Main(string[] args)
        {
            int[,] numbers = {
                {1, 2},
                {3, 4},
                {5, 6}
            };

            int[,] myArray = new int[2, 3]; //Luodaan kaksiulotteinen taulukko, jossa kaksi riviä ja kolme columnia

            Console.WriteLine(numbers[0, 1]); //Huom, molemmat samojen hakasulkujen sisään
        }
    }
}