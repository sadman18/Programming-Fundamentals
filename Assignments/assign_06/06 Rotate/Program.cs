
//06 Rotate

//Read in an array of integers and rotate it a specified number (never greater than array length!) of places to the left.

//Note: use of Linq - library or Array-library is forbidden!
//Hint: write it down, and calculate new indices of every element!

//Input / Output
//input:
//27 8 3 9 12 41 36 15
//3
//output:
//9 12 41 36 15 27 8 3

//input:
//9 8 7 6 5 4 3 2 1
//5
//output:
//4 3 2 1 9 8 7 6 5

using System;

namespace _06_Rotate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            string[] inputArray = input.Split(" "); //27 8 3 9 12 41 36 15   3  // 9 8 7 6 5 4 3 2 1  5

            string store = "";
            int[] numbers = new int[inputArray.Length];

            for (int i = 0; i < inputArray.Length; i++)
            {
                if (int.TryParse(inputArray[i], out int number))
                {
                    numbers[i] = number;
                    store += number.ToString() + " ";
                }
            }
            int where = int.Parse(Console.ReadLine());

            //Console.WriteLine(store);

            int index=-1;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == where)
                {
                    index = i;
                    break;
                }
            }
            Console.WriteLine(index);

        }
    }
}
