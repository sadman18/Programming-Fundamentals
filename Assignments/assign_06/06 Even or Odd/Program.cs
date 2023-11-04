//06 Even or Odd

//Read in an array of integers split by space. Check whether or not each number is even or odd.
//Output these results into an array in which Even or Odd take the place of the number it corresponds to.

using System;

namespace _06_Even_or_Odd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');  //5 -2 3 18 99 27 4 16   //-16 -18 13 6 2 1 -9 -67 35

            foreach (string inputNumber in input)
            {
                if (int.TryParse(inputNumber, out int number))
                {
                    oddEven(number);
                }
                else
                {
                    Console.WriteLine($"Invalid input: {inputNumber}");
                }
            }
        }

        static void oddEven(int number)
        {
            if (number % 2 != 0)
            {
                Console.Write("Odd" + " ");
            }
            else
            {
                Console.Write("Even" + " ");
            }
        }
    }
}
