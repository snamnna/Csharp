using System;
using System.Numerics;

namespace FirstProject
{
    class Project
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Give a basenumber: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Give a power number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("The answer is: " + GetPow(num1, num2));
        }

        static double GetPow(double num1, double num2)
        {
            double power = Math.Pow(num1, num2);
            return power;
        }
    }
}