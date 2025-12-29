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
            Console.Write("Enter a number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter a operator: ");
            string op = Console.ReadLine();

            Console.Write("Enter a number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(Calculate(op, num1, num2));

        }

        static double Calculate(string op, double num1, double num2)
        {
            if(op == "+")
            {
                return num1 + num2;
            }else if(op == "-")
            {
                return num1 - num2;
            }else if(op == "*")
            {
                return num1 * num2;
            }else if (op == "/")
            {
                return (num1 / num2);
            }else if (op == "%")
            {
                return (num1 % num2);
            }
            else
            {
                return -1;
            }

        }
    }
}
