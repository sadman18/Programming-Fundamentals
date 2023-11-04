using System;

namespace _06Array2D
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[,] ints = new int[4, 5];
            string[,] fruit = { {"mango","banana","kiwi","orange","apple" },
            {"dragonfruit","peach","pineapple","sugercane","pear" },
            { "watermelon","starfruit","grape","lemon","lime"} };

            // get values

            
                Console.WriteLine($"element form row 1 , col 1 :  {fruit[0, 0]}");
            Console.WriteLine($"element form row 2 , col 4 :  {fruit[1, 3]}");

            fruit[1, 3] = "Tomato";

            Console.WriteLine($"element form row 2 , col 4 :  {fruit[1, 3]}");
            Console.WriteLine(  );

            foreach (var item in fruit)
            {
                Console.WriteLine(item + " ");

            }
            Console.WriteLine();

            Console.WriteLine(fruit.Length); // row*column
            Console.WriteLine(fruit.GetLength(0)); // row
            Console.WriteLine(fruit.GetLength(1)); // column
            //looping array 

            for (var i = 0; i < fruit.GetLength(0); i++)
            {
                
                for (int j = 0; j < fruit.GetLength(1); j++)
                {
                    Console.Write(fruit[i,j]+ "\t");
                    //if (true)  // solve the space problem 
                    //{
                    //    Console.Write(fruit[i, j] + "\t");

                    //}
                }
                Console.WriteLine();
            }


            Random rd = new Random();
            for (int i = 0; i < ints.GetLength(0); i++)
            {
                for (int j = 0; j < ints.GetLength(1); j++)
                {
                    ints[i,j]=(rd.Next(0,30));
                    Console.Write(ints[i,j]+"\t");
                }
                Console.WriteLine();
            }
            int sum = 0;

            foreach (var item in ints)
            {
                sum += item;
            }
            Console.WriteLine("sum:" + sum);

        }
    }
}
