//07 Magic

//Read a 2D array and calculate the sum per column. If all sums are equal, you are dealing with a
//magic matrix! The first number to read is the number of rows, after that you can just read in every row!

//Make your program as bulletproof as possible and print out the right message according to this list:
//-IndexOutOfRangeException: index out of range
//- DivideByZeroException: don't divide by zero!
//- FormatException: not the right format
//- OverflowException: just too much
//- Any other exception: crazy input

//Input/Output
//input:
//3
//2 7 0
//8 4 1
//1 0 10
//output:
//It's magic! 
//explanation
//2 + 8 + 1 = 11
//7 + 4 + 0 = 11
//0 + 1 + 10 = 11
//all columns have a sum of 11 so 'it's magic'

//input:
//2
//11 11 18 15 2
//13 13 1 4 6
//output:
//No magic here!

using System;

namespace _07_MagicNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input = int.Parse(Console.ReadLine());
            int[,] arr = new int[input, input];

            for (int i = 0; i < input; i++) // Rows
            {
                for (int j = 0; j < input; j++) // Columns
                {
                    string numbers = Console.ReadLine();

                    if (int.TryParse(numbers, out int number))
                    {
                        arr[i, j] = number;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer.");
                        j--; // Decrement j to re-enter the current column
                    }
                }
            }

            // Print the matrix
            Console.WriteLine("The entered matrix is:");
            int[] sum = new int[input];
            int temp = 0;

            for (int i = 0; i < input; i++) // Rows
            {
                for (int j = 0; j < input; j++) // Columns
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine(); // Move to the next row after printing each row
            }

            for (int i = 0; i < input; i++) // Rows
            {

                for (int j = 0; j < input; j++) // Columns
                {
                    sum[i] += arr[j, i];
                    temp = sum[i];

                }
                

            }

            foreach (var item in sum)
            {
                
                if (temp!=item)
                {
                    Console.WriteLine("ehhhh");
                    break;
                }
                else
                {
                    Console.WriteLine("magic");
                    break;

                }

            }


        }
    }
}
