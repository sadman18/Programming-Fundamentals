using System;
using System.IO;
using System.Text.RegularExpressions;

namespace _05HarryPotterCharacters03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Read through file line by line
            string book = "Characters.csv";
            foreach (var item in File.ReadLines(book))
            {
                if (item.Contains("Gryffindor"))
                {
                    int first = item.IndexOf(';');
                    string substring  = item.Substring(first+1);

                    int second = substring.IndexOf(';');
                    Console.WriteLine(substring.Substring(0, second)); 

                }
            }

            //Regex for a birth year

            Regex rx = new Regex(@"[0-9]{4}");
            MatchCollection match = rx.Matches(File.ReadAllText(book));

            foreach (Match item in match)
            {
                Console.WriteLine(item.Value + " ");
            }
        }
    }
}
