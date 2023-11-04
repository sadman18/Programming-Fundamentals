//Read in a non-negative integer (print out 'crazy input' if the input is not given correctly) and check if it is a Curzon Number.
using System;
class Program
{
    static void Main(string[] args)
    {
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
        {
            double condition1 = (2 * n) + 1;
            double condition2 = Math.Pow(2, n) + 1;
            bool cond = false;

            if (condition2 % condition1 == 0)
            {
                cond = true;
                Console.WriteLine($"{cond}");
            }
            else
            {
                Console.WriteLine($"{cond}");
            }
        }
        else
        {
            Console.WriteLine("crazy input");
        }
    }
}
