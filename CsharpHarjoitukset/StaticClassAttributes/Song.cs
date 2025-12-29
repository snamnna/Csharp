using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpHarjoitukset.StaticClassAttributes
{
    class Song
    {
        public string title;
        public string artist;
        public double duration;
        //Static attribute, you can use Song.songCount
        public static int songCount = 0;

        public Song(string aTitle, string aArtist, double aDuration)
        {
            title = aTitle;
            artist = aArtist;
            duration = aDuration;
            songCount++;
        }

        public int GetSongCount()
        {
            return songCount;
        }

        public static void SayHi(string name) //Static method
        {
            Console.WriteLine("Hi " + name);
        }
    }
}
