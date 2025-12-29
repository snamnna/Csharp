using System;

namespace CsharpHarjoitukset.Classes
{
    public class Book
    {
        public string title = "";
        public string author = "";
        public int pages;

        public Book() //With this, you can create book without parameters
        {

        }
        public Book(string aTitle, string aAuthor, int aPages) //Constructor, executing each time new book is created
        {
            Console.WriteLine(aTitle, aAuthor, aPages);
            
            title = aTitle;
            author = aAuthor;
            pages = aPages;
        }
    }
}
