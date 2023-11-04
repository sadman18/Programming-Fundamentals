using System;
using System.IO;
using System.Text.RegularExpressions;

namespace _05_SplitEmUp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string file = Console.ReadLine(); //queen.txt coppens.txt

            StreamReader read = File.OpenText(file);
            string text = read.ReadToEnd();
            read.Close();

            string[] store = new string[2];

            for (int i = 0; i < 2; i++) 
            {
                for (int j = i; j < text.Length; j+=2)
                {
                    store[i] += text[j];
                }
                Console.WriteLine(store[i]);
               
            }
          
            

            //string lower = text.ToLower();
            //Regex mypattern = new Regex(lower);
            //MatchCollection matches = mypattern.Matches(text);

            //Console.WriteLine($"{matches.Count} occurrences of {file}");
        }
    }
}
