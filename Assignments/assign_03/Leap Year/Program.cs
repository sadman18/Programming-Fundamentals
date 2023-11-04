//03 Leap year
//Read in a year (integer) and print whether or not this year is/was a leap year.
//How to calculate a leap year:

//Has to be divisible by 4 but not 100
//Or
//Has to be divisible by 400
using System;

namespace leap_year
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int.TryParse(Console.ReadLine(), out int year);

            if ((year%400 == 0) || (year%4 == 0)&& (year%100 != 0))
            {
                Console.WriteLine($"{year} is a leap year");
            }
            else
            {
                Console.WriteLine($"{year} is not a leap year");
            }


        }
    }
}
