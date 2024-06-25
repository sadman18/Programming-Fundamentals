using System;

namespace Level_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //06 Positive and Negative
            //string input  = Console.ReadLine();
            //string []store = input.Split(" ");
            //string positive = "";
            //string negative = "";

            //foreach (var item in store)
            //{
            //    int number = int.Parse(item);
            //    if (number>=0)
            //    {
            //        positive += number.ToString() + " ";
            //    }
            //    else
            //    {
            //        negative += number.ToString()+ " ";
            //    }
            //}
            //Console.WriteLine($"positive numbers are : {positive}");
            //Console.WriteLine($"negative numbers are : {negative}");


            //Question 1:

            //string input = Console.ReadLine();
            //string[] words = input.Split(' ');

            //string evenLengthWords = "";
            //string oddLengthWords = "";
            //foreach (string word in words)
            //{
            //    if (word.Length % 2 == 0)
            //    {
            //        evenLengthWords += (word) + " ";
            //    }
            //    else
            //    {
            //        oddLengthWords += (word) + " ";
            //    }
            //}

            //Console.WriteLine(evenLengthWords);
            //Console.WriteLine(oddLengthWords);

            //// Read input string
            //Console.WriteLine("Enter a string of words separated by space:");
            //string input = Console.ReadLine();

            //// Split the input string into an array of words
            //string[] words = input.Split(' ');

            //// Use LINQ to categorize words into odd and even length arrays
            //var oddLengthWords = words.Where(word => word.Length % 2 != 0).ToArray();
            //var evenLengthWords = words.Where(word => word.Length % 2 == 0).ToArray();

            //// Display the results
            //Console.WriteLine("Output:");
            //Console.WriteLine("Words with Odd Lengths: " + string.Join(' ', oddLengthWords));
            //Console.WriteLine("Words with Even Lengths: " + string.Join(' ', evenLengthWords));


            //#########################################################################
            //06 Element frequency

            // Read input string
            //Console.WriteLine("Enter a string:");
            //string input = Console.ReadLine();

            //// Initialize an array to count occurrences of each character
            //int[] count = new int[256];

            //// Count occurrences of each character in the input string
            //for (int i = 0; i < input.Length; i++)
            //{
            //    char currentChar = input[i];
            //    count[currentChar]++;
            //}

            //// Display the character counts
            //Console.WriteLine("Character Counts:");
            //for (int i = 0; i < count.Length; i++)
            //{
            //    if (count[i] > 0)
            //    {
            //        Console.WriteLine($"{(char)i}: {count[i]}");
            //    }
            //}

            //#########################################################################
            //06 Rotate


            //string input = Console.ReadLine();
            //string[] inputArray = input.Split(" ");
            //int rotateIndex = Convert.ToInt32(Console.ReadLine());

            //int length = inputArray.Length;

            //for (int i = 0; i < length; i++)
            //{
            //    int newIndex = (i + rotateIndex) % length;
            //    Console.Write(inputArray[newIndex] + " ");
            //}

            //#########################################################################
            //06 Reverse

            //string input = Console.ReadLine();
            //string store = "";

            //foreach (var item in input.Split(" "))
            //{
            //    for (int i = item.Length - 1; i >= 0; i--)
            //    {

            //        store += item[i];
            //    }
            //    store += " ";


            //}
            //Console.WriteLine(store);

            //#########################################################################

            //06 Swap

            string input = "this is victor mitra";
            string[] arr = input.Split(" ");

            foreach (string s in arr) {
                Console.WriteLine(s);
            }

            
            string[,] name = new string[5,5];
            int length = 5;
            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    name[i, j] += 1;
                }
                
            }

            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    Console.Write(name[i, j]+ " ");
                }
                Console.WriteLine();
            }




        }

    }
}


