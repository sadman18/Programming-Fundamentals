//04 Factorial

//Read in a nonnegative integer n (if not, print out 'crazy input') and calculate its factorial n!. The factorial formula is given by n! = 1 * 2 * 3 * ... *n

//Some examples:
//0! = 1
//1! = 1
//2! = 1 * 2 = 2
//3! = 1 * 2 * 3 = 6...
using System;

namespace _04Factorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                int fact = 1;
                for (int i = 1; i <= number; i++)
                {
                    fact *= i;
                }
                Console.WriteLine(fact);
            }
            else
            {
                Console.WriteLine("crazy input");
            }
        }
    }
}
