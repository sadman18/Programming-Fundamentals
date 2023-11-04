//04 BigOrSmallPond

//Read in a value that will determine the depth of a pond. If the pond is 4 deep, the bottom will be at that 4th level.
//Tip: try to look for patterns and don't be afraid to split this up into sections.

//input:
//5
//output:
//0 ~~~~~~~~0
//0 0 ~~~~~~0 0
//0 0 0 ~~~~0 0 0
//0 0 0 0 ~~0 0 0 0
//0 0 0 0 0 0 0 0 0 0


using System;

namespace _04BigPondSmallPond
{
    internal class Program
    {
        static void Main(string[] args)
        {
           int input =  int.Parse(Console.ReadLine());

            //for (int i = 0; i <= input; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write("0");
            //    }

            //}

            // try 2
            //for (int i = 0; i <= input; i++)
            //{
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write("0");

            //    }
            //    for (int k = input-1; k > i; k--)
            //    {
            //        Console.Write("~");
            //    }
            //    Console.WriteLine();

            //}

            //try 3

            for (int i = 0; i < input; i++)
            {
                for (int l = 0; l <= i; l++)
                {
                    Console.Write("0");
                    Console.Write(" ");

                }
                for (int j = input-1; j > i; j--)
                {
                    Console.Write("~");
                    Console.Write(" ");
                    Console.Write("~");
                    Console.Write(" ");


                }
                for (int k = 0; k <=i; k++)
                {
                    Console.Write("0");
                    Console.Write(" ");

                }
                Console.WriteLine();

            }
        }
    }
}
