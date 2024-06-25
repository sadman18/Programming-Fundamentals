using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;

namespace _08DictonaryInventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
           string key =  Console.ReadLine().ToLower();

            Dictionary<string,int> items = new Dictionary<string,int>();

            while (key != "x")
            {
                int value  = int.Parse(Console.ReadLine());
                if (!items.ContainsKey(key))
                {
                    items.Add(key,value);
                }
                else
                {
                    items[key] = value;         //overwrite quantity
                }

                key = Console.ReadLine().ToLower();

            }
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine(items.ElementAt(i));
            }
        }
    }
}
