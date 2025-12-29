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
            int cubedNumber = CubeNumber(5);
            Console.WriteLine(cubedNumber);

        }

        static int CubeNumber(int number)
        {
            int cubed = number * number * number;
            return cubed;
        }

    }
}
