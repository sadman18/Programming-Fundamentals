using System;
using System.Dynamic;
using System.IO;
using System.Reflection;

namespace _05HarryPotter02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Number of Lines? ");
            int lines = int.Parse(Console.ReadLine());
            int count = 0;
            string book = "Harry Potter and the Sorcerer.txt";
            //StreamWriter sr = File.CreateText($"harry-{lines}.txt");

            // create a new file with specified lines

            //foreach (string line in File.ReadLines(book))
            //{
            //    if (count<=lines)
            //    {
            //        sr.WriteLine(count + " " + line);
            //        count++;
            //    }
                
            //}
            //sr.Close();

            //option2
            //
            count = 0;
            StreamReader read = File.OpenText(book);
            StreamWriter write = File.CreateText($"harry-{lines}.txt");

            while (count <= lines)
            {

                write.WriteLine(count + " " + read.ReadLine());
                count++;
            }
            read.Close();
            write.Close();
        }
    }
}
