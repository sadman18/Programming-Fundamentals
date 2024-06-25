//08 Find

//Find all duck numbers from a sequence and print them out in sorted order. A duck number is a number that contains a 0 in (but doesn't start with a 0!).

//Make your program as bulletproof as possible, otherwise, print 'crazy input'.



//Input/Output
//input:
//10,11,20,1.09,100
//output:
//1.09 10 20 100

//input:
//happy,sad,this is a 0,0.9, 10.9
//output:
//10.9

using System;
using System.Collections.Generic;

namespace _08_Find
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            string[] numbers = input.Split(',');

            List<double> duckNumbers = new List<double>();

            foreach (string nums in numbers)
            {
                if (double.TryParse(nums,out double num))
                {
                    if (IsDuckNumber(num.ToString()))
                    {
                        duckNumbers.Add(double.Parse(num.ToString()));
                    }
                }
                
            }
            if (duckNumbers.Count > 0)
            {
                duckNumbers.Sort();
                string arr = (string.Join(" ", duckNumbers));
                Console.WriteLine(arr + " ");
            }
            else
            {
                Console.WriteLine("crazy input");
            }
        }

        static bool IsDuckNumber(string number)
        {
            return number.Contains('0') && !number.StartsWith("0");
        }
    }
}

