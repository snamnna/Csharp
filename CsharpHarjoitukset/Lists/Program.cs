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
            int[] luckyNumbers = {4, 8, 15, 16, 23, 42};
            string[] friends = new string[3];
            friends[0] = "Jimmy";

            Console.WriteLine(luckyNumbers[0]);

            luckyNumbers[0] = 9;
            Console.WriteLine(luckyNumbers[0]);

            Console.WriteLine(friends[0]);

        }
    }
}
