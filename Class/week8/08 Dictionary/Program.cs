using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace _08_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string> str = new Dictionary<int,string>();
            str.Add(8,"hello");
            str.Add(3,"my");
            str.Add(2,"name");
            str.Add(66,"is");
            str.Add(17,"SADMAN");

            //print keys

            foreach (int key in str.Keys)
            {
                Console.WriteLine(key);
            }

            // print values

            foreach (string value in str.Values)
            {
                Console.WriteLine(value);
            }

            //Print pairs

            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }

            //print pairs using elementAt

            for (int i = 0; i < str.Count; i++)
            {
                Console.WriteLine(str.ElementAt(i));
            }
            str[88] = "Coppens";

            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();

            str.Remove(88, out string name);
            Console.WriteLine(name);

            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();

            if (str.ContainsKey(3))
            {
                Console.WriteLine(str[3]);
            }
            Console.WriteLine();

            Dictionary <string,double> Dstring = new Dictionary<string, double> 
            { {"a",7.2} , {"b",3.9 },{"c" , 4.5 } };

            foreach (var pair in Dstring)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();

            Dstring.Add("hello",99.9);
            Dstring.Add("z",102.7);
            Dstring.Add("newNumber",567.8);

            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();

            Dstring["a"] = 2.7;


            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();


            Dstring.Remove("b");
            Dstring.Remove("c" , out double number);
            Console.WriteLine(number);

            foreach (var pair in str)
            {
                Console.Write(pair.Key + "\t" + pair.Value + "\n");
            }
            Console.WriteLine();

        }

    }
}
