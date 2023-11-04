//04 Largest

//Read in a series of numbers (stop when you reach 'X') and print out the largest element.

using System;

namespace _04Largest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int largest = int.MinValue; // Initialize largest to the smallest possible integer value

            string input;

            do
            {
                input = Console.ReadLine();

                if (input != "X")
                {
                    if (int.TryParse(input, out int number))
                    {
                        if (number > largest)
                        {
                            largest = number;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input.");
                    }
                }
            } while (input != "X");
              
            Console.WriteLine(largest);
          
        }
    }
}
