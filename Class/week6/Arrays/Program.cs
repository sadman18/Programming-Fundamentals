using System;
using System.Threading.Channels;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] intArray = new int[10]; // all elements = 0
            string[] stringArray = new string[4]; // all elements = ""
            double[] doubles = { 10.2, 11.1, 9, 1.5, 12, 5.6 };
            Console.WriteLine(doubles.Length);
            int[] ints = { 0, 1, 2, 23, 99 };

            stringArray[0] = "sadman";
            stringArray[1] = "asif";
            stringArray[2] = "argho";
            stringArray[3] = "anthony";


            //Console.WriteLine($"first element of {ints.Length} element is : {ints[2]}");
            //Console.WriteLine($"last element of {ints.Length} element is : {ints[ints.Length-1]}"); 
            //Console.WriteLine($"last element of {ints.Length} element is : {doubles[^1]}"); // returns  last element
            //Console.WriteLine($"last element of {ints.Length} element is : {doubles[^2]}"); // returns semi last element

            //doubles[5] = 1.0; 
            //Console.WriteLine($"last element of {ints.Length} element is : {doubles[^1]}"); // returns  last element
            //foreach (string item in stringArray)
            //{
            //    Console.WriteLine(item);
            //}
            //foreach (var item in stringArray)
            //{
            //    Console.WriteLine(item);
            //} 

            //foreach (double item in doubles)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine();
            //for (int i = 0; i < doubles.Length; i++)
            //{
            //    Console.WriteLine(doubles[i]);
            //}

            //int index = 0;

            //while (index<doubles.Length )
            //{
            //    Console.WriteLine(doubles[index]);
            //    index++;
            //}
            //Console.WriteLine();
            //doubles = new double[] { 1, 3, 4, -1, -4, 55, 8, 89 };
            //foreach ( var item in doubles)
            //{
            //    Console.Write(item + " " );
            //}
            //Console.WriteLine();

            ////filling with the user
            //for (int i = 0; i < ints.Length; i++)
            //{
            //    Console.WriteLine($"enter a number, index {i}:");
            //    intArray[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //foreach (int item in intArray)
            //{
            //    Console.Write(item + " ");
            //}
            Console.WriteLine();

            string array = "cat;elephant;hypo;buffalo;dog;horse;fox";

            string[] animals = array.Split(";");
            foreach (var item in animals)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();

            Console.WriteLine("enter numbers");
            string answer = Console.ReadLine();
            string[] strArray = answer.Split(" "); 
            int[] arrayInt = new int[strArray.Length];
            for (int i = 0; i < strArray.Length; i++)
            {
                arrayInt[i] = Convert.ToInt32(strArray[i]);
            }
            foreach (int item in arrayInt)
            {
                Console.WriteLine(item);
            }

            arrayInt = Array.ConvertAll(strArray,Convert.ToInt32);
        }
    }
}
