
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
// input:
//3 9 2 8 1 7 4 5
//2
//output:
//2 8 1 7 4 5 3 9

using System;

namespace _06_Rotate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            try
            {
                string input = Console.ReadLine();
                string[] inputArray = input.Split(" "); //27 8 3 9 12 41 36 15   3  // 9 8 7 6 5 4 3 2 1  5

                string store1 = "";
                string store2 = "";
                int index = 0;
                int[] numbers = new int[inputArray.Length];
                //converting to int (converter)

                for (int i = 0; i < inputArray.Length; i++)
                {
                    if (int.TryParse(inputArray[i], out int number))
                    {
                        numbers[i] += number;
                    }
                    else
                    {
                        throw new Exception();
                    }
                }

                int rotate = int.Parse(Console.ReadLine());


                //rotating with loop
                //for (int i = 0; i < numbers.Length; i++)
                //{
                //    if (numbers[i] == where)
                //    {
                //        index = i;
                //        for (int j = 0; j < where; j++)
                //        {
                //            store1 += numbers[j] + " ";
                //        }
                //        for (int k = where; k < numbers.Length; k++)
                //        {
                //            store2 += numbers[k] + " ";
                //        }
                //    }
                //}

                for (int i = 0; i < rotate; i++)
                {
                    for (int j = numbers.Length-1; j >0; j--)
                    {
                        store1 += numbers[numbers.Length - 1] + " ";
                    }
                }
                Console.WriteLine( store1);

            }
            catch (Exception)
            {

                Console.WriteLine("crazy input");
            }
            
            

        }
    }
}

