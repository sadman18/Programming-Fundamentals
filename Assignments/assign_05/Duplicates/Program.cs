//05 Duplicates

//Read in a string and remove all duplicate characters from that string.
//Important: use of Linq-library is forbidden!
using System;
namespace Duplicates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            string store = "";
            foreach (char item in input)
            {
                if (!store.Contains(item))
                {
                    store += item;
                }

            }
            Console.WriteLine(store);

        }
    }
}   