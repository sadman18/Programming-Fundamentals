//08 Most used smallest word

//Read in a file (download files: Boeken.zip Download Boeken.zip, files already in CodeGrade)  and find the most used smallest word (at least 2 characters).

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- FileNotFound exception --> 'file not found'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//DeVolmaakte.txt
//output:
//de

//input:
//LoremIpsum.txt
//output:
//in


//using System;
//using System.IO;

//namespace _08_Most_used_smallest_word
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string input = ("DeVolmaakte.txt"); // DeVolmaakte.txt

//            string store = "";

//            if (File.Exists(input))
//            {
//                using (StreamReader reader = new StreamReader(input))
//                {
//                    while (!reader.EndOfStream)
//                    {
//                        string line = reader.ReadLine().Replace(",", "");

//                        if (!string.IsNullOrEmpty(line))
//                        {
//                            string[] words = line.Split(' ');

//                            foreach (string word in words)
//                            {
//                                int temp = word.Length;
//                                string sep = ",.:";
//                                //string wordR="";
//                                //if (word.Contains(sep))
//                                //{
//                                //   wordR = word.Remove(word.IndexOf(sep));

//                                //}
//                                int count = 0;
//                                foreach (var letter in word)
//                                {
//                                    if (!sep.Contains(letter)) count++;
//                                }
//                                if (temp > count)
//                                {
//                                    temp = count;
//                                    store = word;
//                                }


//                            }
//                        }
//                    }

//                    Console.WriteLine(store);

//                }
//            }
//            else
//            {
//                Console.WriteLine("File not found.");
//            }
//        }
//    }
//}

using System;
using System.IO;

namespace _08_Least_used_longest_word
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "DeStilleKracht.txt"; //"DeRoos.txt"; //DeStilleKracht.txt 
            int temp = 0;
            string store = "";

            try
            {
                if (File.Exists(input))
                {
                    using (StreamReader reader = new StreamReader(input))
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine().Replace(",", "");

                            if (!string.IsNullOrEmpty(line))
                            {
                                string[] words = line.Split(' ');

                                foreach (string word in words)
                                {
                                    int count = 0;
                                    foreach (var letter in word)
                                    {
                                        if (",.:-".IndexOf(letter) == -1) count++;
                                    }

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
                    Console.WriteLine("file not found.");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input.");
            }
        }
    }
}
