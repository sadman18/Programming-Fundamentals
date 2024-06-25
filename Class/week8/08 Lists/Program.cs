using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace _08_Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1D array ==> set length

            List <int> ints = new List<int>();
            ints.Add(5);
            ints.Add(10);
            ints.Add(15);
            ints.Add(20);
            ints.Add(25);


            for (int i = 0; i < ints.Count; i++)
            {
                Console.Write(ints[i] + " ");
            }
            Console.WriteLine();


            //insert numbers in a chosen spot

            ints.Insert(2, 12);

            // current position index moves up 1 spot every time
            ints.Insert(4, 21);
            ints.Insert(4, 22);

            //add multiple elements at the end
            int[] numbers = { 7, 8, 9 };
            ints.AddRange(numbers); // only takes 1 argument


            for (int i = 0; i < ints.Count; i++)
            {
                Console.Write(ints[i] + " ");
            }
            Console.WriteLine();

            ints.InsertRange(1,numbers);

            for (int i = 0; i < ints.Count; i++)
            {
                Console.Write(ints[i] + " ");
            }
            Console.WriteLine();


            ints.Remove(7);
            ints.Remove(8);
            ints.Remove(9);


            for (int i = 0; i < ints.Count; i++)
            {
                Console.Write(ints[i] + " ");
            }
            Console.WriteLine();


            //remove at specific index
            ints.Add(5);
            ints.RemoveAt(0);

            for (int i = 0; i < ints.Count; i++)
            {
                Console.Write(ints[i] + " ");
            }
            Console.WriteLine();

            // more ways of adding elements and numbers

            List <int> N = new List<int>();

            N.Add(1);
            N.Add(5);

            //insert at correct
            for (int i = 1; i < 4; i++)
            {
                N.Insert(i, i + 1);
            }

            // or

            //insert at correct 
            for (int i = 2; i < 5; i++)
            {
                N.Insert(i-1, i );
            }

            //or

            //confusing one
            //for (int i = 4; i >1 ; i--)
            //{
            //    N.Insert(1, i);
            //}


            for (int i = 0; i < N.Count; i++)
            {
                Console.Write(N[i] + " ");
            }
            Console.WriteLine();

            //List of string

            List <string> str = new List<string> {"one" , "two" , "three"};

            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();

            str.Add ("four");
            str.Add ("five");
            str.Insert (0,"zero");

            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();

            str.Remove("two");
            str.RemoveAt(4);


            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();

            //find index of word in a list

            int index = str.IndexOf("three");
            Console.WriteLine(index);


            str.Add("one");
            int last = str.LastIndexOf("one");
            Console.WriteLine(last);

            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();

            str.RemoveAt (last);

            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();


            //adding word to the list and chekcing if it's there, making adjustments based on this
            str[]

            str.Add("thomas");
            if (str.Contains("more"))
            {
                index = str.IndexOf("more");
            }
            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();

            //or

            str.Add("more");
            if (str.Contains("thomas"))
            {
                index = str.IndexOf("thomas");
            }
            for (int i = 0; i < str.Count; i++)
            {
                Console.Write(str[i] + " ");
            }
            Console.WriteLine();



            List  <bool> list = new List<bool> { true,false, false , false ,true ,true};

        }
    }
}
