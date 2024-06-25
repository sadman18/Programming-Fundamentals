//07 Miles to KM

//Read in a number of miles (double) and convert it to KM.
//Only show 2 decimal digits for the result in KM. (check the cheatsheet!)

//Conversion-- > km = miles * 1.609344

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem
//- If the amount of miles is negative or any other exception --> 'crazy input'

//Input/Output
//input:
//789.32
//output:
//1270.29 KM

//input:
//seventeen.three
//output:
//converting problem

using System;
using System.IO;

namespace _07MilesToKm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                
                string input = Console.ReadLine();

                if (double.TryParse(input, out double miles))
                {
                        // if negative
                    if (miles < 0)
                    {
                        Console.WriteLine("crazy input");
                    }
                    else
                    {
                        // conversion
                        double km = miles * 1.609344;
                        Console.WriteLine($"{km:F2} KM");
                    }
                }
                else
                {
                    Console.WriteLine("converting problem");
                }
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                Console.WriteLine($"Error: {ex.Message}");
            }

        }
    }
}
