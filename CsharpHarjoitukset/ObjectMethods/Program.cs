using CsharpHarjoitukset.ObjectMethods;
using System;

namespace CsharpHarjoitukset
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("John", "Business", 4.8);
            Student student2 = new Student("Sandra", "ICT", 4.9);

            Console.WriteLine(student1.Field);
            Console.WriteLine(student2.name);

            Console.WriteLine(student1.HasHonors());
            Console.WriteLine(student2.HasHonors());
        }
    }
}