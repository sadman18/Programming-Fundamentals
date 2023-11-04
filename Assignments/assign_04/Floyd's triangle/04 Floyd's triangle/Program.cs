//04 Floyd's triangle

//Read in a number a lines and print out the triangle of Floyd!

//input:
//7
//output:
//1
//2 3
//4 5 6
//7 8 9 10
//11 12 13 14 15
//16 17 18 19 20 21
//22 23 24 25 26 27 28


using System;

namespace _04_Floyd_s_triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input = int.Parse(Console.ReadLine());
            int temp = 0;
            for (int i = 0; i < input; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    temp ++;
                    Console.Write(temp + " "  );
                    
                }
                Console.WriteLine();

            }
           
        }
    }
}
