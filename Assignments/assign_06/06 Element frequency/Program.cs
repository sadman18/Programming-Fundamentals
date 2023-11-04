//06 Element frequency
//Read in an array of characters. (Your're allowed to use .ToCharArray()) 
//Count for each character in the array the frequency of it's occurence.

//Tip: Use the ascii values and create an array of integers that houses every single possible character.
using System;
using System.Linq;

namespace _06_Element_frequency
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine(); //Hello World! //acdc
            string store = "";
            int count = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (!input.Contains(input[i]))
                {
                    count = 1;
                for (int j = i+1; j < input.Length; j++)
                {
                    if (input[i] == input[j])
                    {
                        count++;
                    }
                }
                }
                
                
                Console.WriteLine($"Character '{input[i]}': {count} times");
            }
                
                
                
           

        }
    }
}
