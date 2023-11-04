//06 Insert

//Read in a sorted array and a value. Insert the value in the right place and print out the new array.
//Note: use of Linq-library or Array-library is forbidden!

//Input / Output
//input:
//-9 -4 -1 2 13 25 83
//- 7
//output:
//-9 -7 -4 -1 2 13 25 83

//input:
//2 3 4 5 6 7 8 9 11 12 13 14 15 16 17
//10
//output:
//2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17
using System;

namespace Insert
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');
            int[] numbers = new int[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                numbers[i] = int.Parse(input[i]);
            }
            int value = int.Parse(Console.ReadLine());
            int[] newNumbers = new int[numbers.Length + 1];

            int newIndex = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < value)
                {
                    newNumbers[newIndex] = numbers[i];
                    newIndex++;
                }
                else
                {
                    break;
                }
            }

            newNumbers[newIndex] = value;
            newIndex++;

            for (int i = newIndex; i < newNumbers.Length; i++)
            {
                newNumbers[i] = numbers[i - 1];
            }

            foreach (int element in newNumbers)
            {
                Console.Write(element + " ");
            }
        }
    }
}
