//06 Second

//Read in an array of numbers (separated by a space), and find the second largest element.

//Note: use of Linq-library or Array-library is forbidden!
using System;

namespace _06_SecondLrg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(" ");      //15 13 18 19 26 35 22 33 21 27     33  //3 1 2 7 4 8 4 3 5 2 7 9 6 1       8
            int[] numbers = new int[input.Length];
            int secondHigh=0;
            int max=0;
            for (int i = 0; i < input.Length; i++)
            {
                if (int.TryParse(input[i], out int number))
                {
                    numbers[i] = number;
                }
                // sorting left

                if (max < number)     
                {
                    secondHigh = max;
                    max = number;
                }
                else if (secondHigh<number && secondHigh<max)
                {
                    secondHigh = number;
                }
                

            }
            Console.WriteLine(secondHigh);


        }
    }
}
