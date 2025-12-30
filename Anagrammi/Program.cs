using System;
using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;

namespace Csharp
{
    class Program
    {
        static void Main(string[] args)
        {
            IsAnagram("sanna", "annas");

        }

        public static bool IsAnagram(string s, string t)
        {
            Dictionary<char, int> characters1 = new Dictionary<char, int>();
            Dictionary<char, int> characters2 = new Dictionary<char, int>();
            //List<string> words = new List<string>();
            string[] words = new string[2];
            

            bool isAnagram = false;


            foreach(char i in s)
            {
                if (characters1.ContainsKey(i))
                {
                    Console.WriteLine("In s: " + characters1[i]);
                    characters1[i]++;
                }
                else
                {
                    characters1.Add(i, 1);
                }
            }

            foreach (char i in t)
            {
                if (characters2.ContainsKey(i))
                {
                    Console.WriteLine("In t: " + characters1[i]);
                    characters2[i]++;
                }
                else
                {
                    characters2.Add(i, 1);
                }
            }

            if(characters1.Count != characters2.Count)
            {
                isAnagram = false;
            }

            
            

            return isAnagram;
        }
    }
}