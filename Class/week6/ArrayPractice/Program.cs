using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace ArrayPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 8, -3, 6, 9, 2, 3, -4, 5 };

            //easy way = find sum , average , min , sort and reverse


            Console.WriteLine($"sum : {array.Sum()}");
            Console.WriteLine($"min: {array.Max()}");
            Console.WriteLine($"max: {array.Min()}");
            Console.WriteLine($"avg: {array.Average()}");

            Array.Sort(array);

            foreach (var item in array)
            {
                Console.Write(item + " ");

            }
            Console.WriteLine();

            Array.Reverse(array);

            foreach (var item in array)
            {
                Console.Write(item + " ");

            }
            Console.WriteLine();
            Console.WriteLine();

            //sum
            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }
            Console.WriteLine(sum);

            //average

            double avg = 1 ;
            for (int i = 0;i < array.Length; i++)
            {
                avg = sum / array.Length;
            }
            Console.WriteLine("average :" + avg);
            Console.WriteLine();

            //min
            int min = array[0];

            foreach (var item in array)
            {
                if (item<min)
                {
                    min = item;
                }
            }
            Console.WriteLine(min);
            Console.WriteLine();
            
            //max
            int max = array[0];

            foreach (var item in array)
            {
                if (item>max)
                {
                    max = item;
                }
            }
            Console.WriteLine(min);
            Console.WriteLine();

            //sorting algorithm

            int temp = 0;

            //decending order
            //for (int i = 0; i < array.Length; i++)
            //{
            //    for (int j = 0; j < array.Length-1; j++)
            //    {
            //        if (array[j] > array[j+1])
            //        {
            //             temp = array[j];
            //             array[j] = array[j+1];
            //             array[j+1] = temp;

            //        }
                   
            //    }

            //}

            //ascending order 
            for (int i = 0; i > array.Length; i++)
            {
                for (int j = 0; j < array.Length - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;

                    }

                }

            }
            foreach (var item in array)
            {
                Console.Write(item+ " ");
            }



        }
    }
}
