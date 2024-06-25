using System;
using System.IO;

namespace Level_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("Enter a string:");
            //string input = Console.ReadLine();
            //string store = "";

            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (!store.Contains(input[i]))
            //    {
            //        store += input[i];
            //    }
            //    else
            //    {
            //        break;
            //    }
            //}

            //if (store.Length == input.Length)
            //{
            //    Console.WriteLine("It's an isogram");
            //}
            //else
            //{
            //    Console.WriteLine("Nope, it's not an isogram");
            //}


            // OR ###############################################################


            //string input = Console.ReadLine();
            //string store ="";
            //char[] count = new char[256];
            //bool isIsogram = true;

            //for (int i = 0; i < input.Length; i++)
            //{
            //    char currentChar = input[i];
            //    if (count[currentChar] == 0)
            //    {
            //        store += currentChar;
            //        count[currentChar]++;

            //    }
            //    else 
            //    {
            //        isIsogram = false;
            //        break;
            //    }
            //}

            //if (isIsogram)
            //{
            //    Console.WriteLine($"It's an isogram : {store}");
            //}
            //else
            //{
            //    Console.WriteLine("Nope, it's not an isogram");
            //}

            //###############################################################

            //Question : palindrom


            //string input = Console.ReadLine();

            //int end = input.Length-1;
            //bool pal = true;
            //for (int i = 0; i < input.Length; i++)
            //{

            //    if (input[i] != input[end-i])
            //    {
            //        pal = false;
            //        break;
            //    }

            //}
            //Console.WriteLine(pal);


            //###############################################################


            //#compare lesson 

            //###############################################################


            //    string str1 = "123";
            //    string str2 = "45";
            //    string str3 = "100";

            //    // Compare str1 and str2
            //    int result1 = string.Compare(str1, str2);
            //    PrintComparisonResult(str1, str2, result1);

            //    // Compare str2 and str3
            //    int result2 = string.Compare(str2, str3);
            //    PrintComparisonResult(str2, str3, result2);

            //    // Compare str1 and str3
            //    int result3 = string.Compare(str1, str3);
            //    PrintComparisonResult(str1, str3, result3);
            //}

            //static void PrintComparisonResult(string str1, string str2, int result)
            //{
            //    if (result < 0)
            //    {
            //        Console.WriteLine($"{str1} is less than {str2}");
            //    }
            //    else if (result == 0)
            //    {
            //        Console.WriteLine($"{str1} is equal to {str2}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{str1} is greater than {str2}");
            //    }

            //###############################################################


            //05 Reverse

            //###############################################################

            string input = Console.ReadLine(); // Max.txt

            StreamReader sr = File.OpenText(input);
            string read = sr.ReadToEnd();
            sr.Close();

            while (true)
            {
                string line = 
            }
            
        }
    }

}