//05 NameChange

//Read in a file about a person. Next, read in the name you want to replace the original one with.
//If the given name is not a name (e.g. a number), print out the following message: name is not a name. -->
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace _05_NameChange
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine(); //Lucy.txt  Anthony  ,  Sophia.txt 12
            StreamReader streamReader = File.OpenText(input);
            string read = streamReader.ReadToEnd(); 
            streamReader.Close();

            string[] store = input.Split(".");
            string name = Console.ReadLine();

            if(!int.TryParse(name,out int number))
            {
                Regex rx = new Regex($"{store[0]}", RegexOptions.IgnoreCase);
                Console.WriteLine(rx.Replace(read, name));

            }
            else
            {
                Console.WriteLine($"{number} is not a name.");
            }
            
            

        }
    }
}
