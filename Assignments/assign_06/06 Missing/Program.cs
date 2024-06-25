//06 Missing

//Read in an array of integers and find the missing number in that array.
//Note: use of Linq-library or Array-library is forbidden!

//Input/Output
//input:
//9 3 6 1 7 5 2 4 8
//output:
//There is no missing link!

//input:
//7 2 9 1 6 5 8 3
//output:
//4

using System;

namespace _06_Missing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();  //9 3 6 1 7 5 2 4 8  = none // 7 2 9 1 6 5 8 3  = 4
            string[] arrays = input.Split(' ');
            int[] numbers = new int[arrays.Length];
            int sum = 0;
            int actual = 0;
            int max = 0;
            int min = 0;
            for (int i = 0; i < arrays.Length; i++)
            {

                if (int.TryParse(arrays[i], out int number))
                {

                    actual += number;


                    if (number > max)
                    {
                        max = number;
                    }
                    if (number < min)
                    {
                        min = number;
                    }

                }

            }

            for (int j = min; j <= max; j++)
            {
                sum += j;
            }
            Console.WriteLine(sum - actual);


        }
    }
}
