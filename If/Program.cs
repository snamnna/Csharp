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
            Console.WriteLine(GetMax(1, 1, 1));

        }

        static int GetMax(int num1, int num2, int num3)
        {
            if ((num1 >= num2) && (num1 >= num3))
            {
                return num1;
            }
            else if ((num2 >= num1) && (num2 >= num3))
            {
                return num2;
            }
            else
            {
                return num3;
            }

        }
    }
}
