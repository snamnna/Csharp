using System;
using System.Security.Cryptography.X509Certificates;

namespace CsharpHarjoitukset.Classes
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("Harry Potter", "JK Rowling", 400);
            Book book2 = new Book("Lord of the rings", "Tolkien", 600);
            Book book3 = new Book();

            book2.title = "Uusi title";

            Console.WriteLine(book2.title);

        }
    }
}