using System;

namespace CsharpHarjoitukset.StaticClassAttributes
{
    class Program
    {
        static void Main(string[] args)
        {
            Song song1 = new Song("Het", "Lusia Chebotina", 2.08);
            Console.WriteLine(song1.title);
            Console.WriteLine(Song.songCount); //Static attribute
            Console.WriteLine(song1.GetSongCount()); //Getter

            Song.SayHi("Sanna"); //Can use without instance
        }
    }
}