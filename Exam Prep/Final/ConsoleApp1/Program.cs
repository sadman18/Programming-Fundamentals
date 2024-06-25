using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        //{
        //    int length = 10;

        //    string[] names = { "Alice", "Bob", "Charlie", "David", "Emma", "Frank", "Grace", "Henry", "Ivy", "Jack" };
        //    int[] age = { 10, 21, 25, 25, 22, 23, 25, 27, 30, 32 };


        //    string combined = "";
        //    for (int i = 0; i < names.Length; i++)
        //    {
        //       combined +=  names[i] + "-" +  age[i].ToString() + " ";
                
        //    }
        //    string[] store = combined.Split(" ");

        //    foreach (string s in store)
        //    {
        //        Console.WriteLine(s);
        //    }


        //    Array.Sort(store);

     
        {
            string[] names = { "Alice", "Bob", "Charlie", "David", "Emma", "Frank", "Grace", "Henry", "Ivy", "Jack" };
            int[] ages = { 10, 21, 25, 25, 22, 23, 25, 27, 30, 32 };

            // Combine names and ages into a list of tuples
            var nameAgeList = new List<(string Name, int Age)>();
            for (int i = 0; i < names.Length; i++)
            {
                nameAgeList.Add((names[i], ages[i]));
            }

            // Sort the list based on ages in descending order
            nameAgeList.Sort((x, y) => y.Age.CompareTo(x.Age));

            // Display the sorted names and ages
            Console.WriteLine("Sorted Names and Ages:");
            foreach (var item in nameAgeList)
            {
                Console.WriteLine($"Name: {item.Name}, Age: {item.Age}");
            }
        }
    }






}