
//05 MixAndMatch

//Read in 2 text files and the amount of characters you want to mix up. Mix the characters one by one, always starting with the file that was given first.
//(files are already in CodeGrade and are located in same folder)!Download files!Download Download files!

//Important: use of Linq-library is forbidden!
using System;
using System.IO;

namespace _05MixAndMatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string file1 = Console.ReadLine();
            //string file2 = Console.ReadLine();
            string[] text = new string[2] ;
            string[] AllTexts = new string[2];
            string store = string.Empty;

            for (int i = 0; i < 2; i++)
            {

                text[i] = Console.ReadLine();           //Emily.txt Lily.txt     78
                if (File.Exists(text[i])) // Check if the file exists
                {
                    AllTexts[i] = File.ReadAllText(text[i]);
                }
                
            }
            int length = int.Parse(Console.ReadLine());

            for (int i = 0; i < length; i++)
            {
                store += AllTexts[0][i].ToString()  +  AllTexts[1][i].ToString();
            }
            Console.WriteLine(store);


            //for (int j = 0; j < length; j++)
            //{
            //    for (int i = 0; i < 2; i++)
            //    {
            //        Console.Write(AllTexts[i] + " ");

            //    }
            //    Console.WriteLine("####################");
            //    Console.WriteLine();

            //}


            //for (int i = 0; i < 2; i++)
            //{
            //    Console.WriteLine(readBook(AllTexts[i])); 
            //}
            //Console.WriteLine(AllTexts[0]);
            //Console.WriteLine("##############");
            //Console.WriteLine();
            //Console.WriteLine(AllTexts[1]);

            //static void readBook (string AllText){

            //    for (int i = 0; i < length; i++)
            //    {

            //    }
            //}
            //int length = int.Parse(Console.ReadLine());

            //int k = 0;
            //while (k < length)
            //{

            //    AllTexts[0];
            //    k++;
            //    AllTexts[1];

            //}

        }
    }
}
