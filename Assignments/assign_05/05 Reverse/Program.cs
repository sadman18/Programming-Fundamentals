using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace _05_Reverse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();               //Max.txt   //Sophia.txt

            StreamReader sr = File.OpenText(input);
            string read = sr.ReadToEnd();
            sr.Close();

            string[] reads = read.Split("\n");

            for (int i = reads.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(reads[i]);
            }


            string pattern = input.Split(".")[0];
            Regex regx = new Regex($"reverse_{pattern}.txt");
            StreamWriter stream = File.CreateText($"reverse_{input.Split(".")[0]}.txt");
            for (int i = reads.Length - 1; i >= 0; i--)
            {
                stream.WriteLine(reads[i]);
            }
            stream.Close();

            //Console.WriteLine($"reverse_{input.Split(".")[0]}.txt");

        }
    }
}               
