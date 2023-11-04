//06 Swap

//Read in an intiger, indicating a square array. Next, read in every element of this 2D-array string by string, split with a space.
//Lastly, swap around the rows and columns and print out your new array.

//Note: use of Linq-library or Array-library is forbidden!

//input:
//4
//9 7 5 3
//1 2 3 4
//5 6 7 8
//1 9 1 9
//output:
//9 1 5 1
//7 2 6 9
//5 3 7 1
//3 4 8 9

using System;

namespace _06_Swap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input = int.Parse(Console.ReadLine());
            int[,] squares = new int[input, input];

            for (int i = 0; i < input; i++)
            {
                string[] row = Console.ReadLine().Split(" ");
                for (int j = 0; j < input; j++)
                {
                    squares[i,j] += int.Parse(row[j]); 
                }

            }
            for (int i = 0; i < input; i++)
            {
                for (int j = 0; j < input; j++)
                {
                    Console.Write(squares[j, i] + " "); 
                }
                Console.WriteLine();
            }

        }
    }
}
