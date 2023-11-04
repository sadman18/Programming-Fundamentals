//04 Current and previous Fibonacci

//Read the n-th position of a Fibonacci number of which you have to find the previous Fibonacci number and the current one. Use n to determine the position in the Fibonacci sequence.
//The Fibonacci sequence is a series of numbers: 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, ... where the following number is found by adding up the two numbers before it:
//-2 is found by adding the two numbers before it (1 + 1), 
//-3 is found by adding the two numbers before it (1 + 2), 
//-5 is (2 + 3), and so on!


//Input/Output
//input:
//9
//output:
//Previous: 21 and current: 34

//input:
//17
//output:
//Previous: 987 and current: 1597

using System;

namespace Curr_PrevFibonacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input = int.Parse(Console.ReadLine());
            int first = 0;
            int second = 1;
            int temp = 0;
            for (int i = 0; i < input-1; i++)
            {

                temp = first + second;
                first = second;
                second = temp;

            }
            Console.WriteLine($"Previous: {first} and current: {temp}");


        }
    }
}
