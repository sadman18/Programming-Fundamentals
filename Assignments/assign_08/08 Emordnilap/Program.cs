//08 Emordnilap

//An emordnilap is a word that results in a different existing word when it is reversed!
//Read in a sentence and print out a sorted distinct (no duplicates!) list of all emordnilap-words!
//Check the reverse word through the English word file (english.txt Download english.txt).

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- Format exception --> 'converting problem'
//- Any other exception --> 'crazy input'

 
//Input/Output
//input:
//The reward of a work is to have produced it.
//output:
//is it of reward

//input:
//Be the person your dog thinks you are.
//output:
//are be dog


using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;

namespace _08_Emordnilap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine(); //The reward of a work is to have produced it.
            string store = "";
            for (int i = input.Length-1; i >= 0; i--)
            {
                store += input[i];
            }
            //reverse
            //Console.WriteLine(store);

            using StreamReader sr = File.OpenText("english.txt");    
            string read= sr.ReadToEnd();

            string[] arr = store.Split();
            List <string> words = new List <string>();

           
            foreach (var item in arr)
            {
                
                if (read.Contains(item.ToString()))
                {
                    words.Add(item.ToString());
                    
                }
                
            }


            //
            //List<string> output = new List<string>();

            string result = string.Join(" ", words);

            string storage = "";

            
            for (int i = result.Length - 1; i >= 0; i--)
            {
                
                storage += result[i];
            }

            string[] array = storage.Split(" ");

            filteredList.RemoveAll(s => s.Length == 1);

            Console.WriteLine(string.Join(" " , array));


        }
    }
}
