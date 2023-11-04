//04 Harmonic series

//Read in a nonnegative integer n and print out the n terms of the harmonic series and their sum (round to five digits).
//The harmonic series is a series starting at 1 and going to infinity of 1/n: 1 + 1 / 2 + 1 / 3...

//Input / Output
//input:
//7
//output:
//1 / 1 + 1 / 2 + 1 / 3 + 1 / 4 + 1 / 5 + 1 / 6 + 1 / 7
//sum = 2.59286

using System;

namespace _04_Harmonic_series
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double input = double.Parse(Console.ReadLine());
            double sum = 0;
            for (double i = 1; i <= input; i++)
            {
                double num = (1 / i);
                sum = sum + num;
                Console.Write($"1/{i}");
                if (i < input) // Add this condition to prevent the last "+" and space
                {
                    Console.Write(" + ");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"sum = {sum:F5}");
        }
    }
}
