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
            SayHi("Sanna");

        }

        static void SayHi(string name)
        {
            Console.WriteLine($"Hello {name}");
        }

    }
}
