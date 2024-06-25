//08 Least used longest word

//Read in a file (download files: Boeken.zip Download Boeken.zip, files already in CodeGrade)  and find the least used longest word.

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- FileNotFound exception --> 'file not found'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//DeRoos.txt
//output:
//heuvelachtigheid
//bierbrouwerijen,

//input:
//DeStilleKracht.txt
//output:
//tusschenruimten

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace _08_Least_used_longest_word
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = ("DeRoos.txt");
            int temp = 0;
            string store = "";

            if (File.Exists(input))
            {
                using (StreamReader reader = new StreamReader(input))
                {
                    while (!reader.EndOfStream)
                    {
                        string sep = ",.:-";
                        string line = reader.ReadLine().Replace(sep, "");

                        if (!string.IsNullOrEmpty(line))
                        {
                            string[] words = line.Split(' ');

                            int count = 0;
                            Dictionary<string, int> keyValuePairs = new Dictionary<string, int>();
                            string wordx;
                            for (int i = 0; i < sep.Length; i++)
                            {
                                if (words[i].Contains(words.ToString()))
                                {
                                    wordx = words[i].Replace(sep[i], "");
                                    count++;
                                }

                            }

                            int[] cap = new int[words.Length];

                            foreach (var word in words)
                            {
                                if (!sep.Contains(word)) count++;
                            }

                            if (words[i].Contains(words))
                            {
                                keyValuePairs.Add(word, count);
                            }
                        }

                        //foreach (var letter in word)
                        //{
                        //    if (!sep.Contains(letter))  count++;
                        //}
                        if (temp < count)
                        {
                            temp = count;
                            store = word;
                        }


                    }
                }
            }

            Console.WriteLine(store);

        }
    }
            else
            {
                Console.WriteLine("File not found.");
            }
        }

    }


}
