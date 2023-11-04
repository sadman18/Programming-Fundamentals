using System;
using System.Threading.Channels;

namespace _06JaggedArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] ints = new int[3][];
            ints[0] = new int[] { 1, 2, 3, 4 };
            ints[1] = new int[] { 1, 2 };
            ints[2] = new int[] { 6, 7, 8 };

            string[][] fruit = {new string[] {"apple","apricot","banana" },
            new string[] {"berry", "blueberry", "breadfruit", "coconut"},
            new string[] {"passonfruit"},
            new string[] {"dragonfruit","durian"} };

            //double[][] doubles = { new double[]  1, 2, 5, 7.2 },
            // new double[] { 1, 2, 5, 7.2 } };

            //Console.WriteLine(fruit[2][0]);
            //Console.WriteLine(fruit[1][1]);


            //Loop array
            for (int i = 0; i < fruit.Length; i++)
            {
                for (int j = 0; j < fruit[i].Length; j++)
                {
                    Console.Write(fruit[i][j]+ " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            foreach (var item in fruit)
            {
                foreach (var x in item)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();
            }

            
            
        }
    }
}
