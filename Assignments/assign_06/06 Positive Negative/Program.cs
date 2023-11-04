//06 Positive and Negative

//Read in a string of numbers split by a space. Split the original array into 2 arrays. 
//1 that contains the positive numbers including 0 and the other containing the negative numbers.
using System;

namespace _06_Positive_Negative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string array = Console.ReadLine();    //3 -5 0 2 28 -1 -17 288 -99 -4   //9 1 8 2 -3 7 4 6 -5

            string pos = "";
            string neg = "";
            foreach (var item in array.Split(" "))
            {
                if (int.TryParse(item,out int number ))
                {
                    if (number < 0)
                    {
                        neg += number.ToString() + " ";
                    }
                    else
                    {
                        pos += number.ToString() + " ";       
                    }
                }

            }
            Console.Write(pos);
            Console.WriteLine();
            Console.Write(neg);

        }
    }
}
