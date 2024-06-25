using System;
using System.ComponentModel.Design;
using System.IO;


namespace Retake_Exam
{
    internal class Answers
    {

        public void A2(int input)
        {
            // Extracting the given line
            string[] file = File.ReadAllLines("sentences.txt");
            string line = file[input - 1].Replace(" ", "");

            // Create an array to track the presence of each lowercase letter
            bool[] letterPresent = new bool[26];
            bool flag = true; // Initialize flag to true

            // Iterate through each character in the sentence
            foreach (char c in line.ToLower())
            {
                if (char.IsLetter(c))
                {
                    // Set the corresponding index to true if the character is a letter
                    letterPresent[c - 'a'] = true;
                }
               
            }
            

            // Check if all letters are present
            for (int i = 0; i < letterPresent.Length; i++)
            {
                if (!letterPresent[i])
                {
                    flag = false;
                    break; // Exit the loop once a missing letter is found
                }
            }

            // Print the result based on the flag
            if (flag)
            {
                Console.WriteLine("pangram");
            }
            else
            {
                Console.WriteLine("not pangram");
            }
        }


        //    //checking 
        //    int[] pan = new int[26];
        //bool flag = false;

        //string remain = "";
        //foreach (var c in line.ToLower())
        //{
        //    if (char.IsLetter(c))
        //    {
        //        // checks for all 26 letters
        //        int value = c - ('a' - 1);
        //        if(value <= 26 && value>-1)
        //        {
        //            remain += c;
        //            flag = true;
        //            pan[value]++;
        //        }
        //        else
        //        {
        //            flag= false;
        //            break;
        //        }

        //    }

        //}

        //string rest = "";
        //for (int i = 0; i < 26; i++)
        //{
        //    // if 26 letters are there we have the output
        //    if (pan[i] == 0)
        //    {
        //        rest += (char)pan[i];
        //        flag = false;
        //    }
        //}
        //// checking
        //if (flag == true)
        //    {
        //        Console.WriteLine("It is a pangram");
        //    }
        //else
        //{
        //    Console.WriteLine($"NOT a pangram\n {rest}");


        //}
        //Console.WriteLine(value);
        //Console.WriteLine(string.Join(",",pan));
        //}



        public void B2(int input)
        {
            //karprekar number

            double squared = input * input;
            string squaredStr = squared.ToString();

            int leftPart = 0;
            int rightPart = 0;
            bool flag = false;
            for (int i = 1; i < squaredStr.Length; i++)
            {
                leftPart = int.Parse(squaredStr.Substring(0, i));
                rightPart = int.Parse(squaredStr.Substring(i));

                if (leftPart + rightPart == input && leftPart != 0 && rightPart != 0)
                {
                    flag = true;

                    break;
                }
                else
                {
                    flag = false;


                }
            }

            if (flag == true)
            {
                Console.WriteLine("Kaprekar number");
            }
            else
            {
                Console.WriteLine("NO kaprekar number");
            }


        }
        //public void C2(string letters)
        //{
        //    string newLetters = letters;
        //    int count = 0;
        //    bool flag = false;
        //    int[] ints = new int[256];
        //    foreach (var l in letters)
        //    //input = abba  a = 56  a = 1+ 1 = 2  b = 57 1 + 1 = 2
        //    {
        //        if (char.IsLetter(l) && newLetters.Contains(l))
        //        {
        //            ints[count]++;
        //            //store += count++;
        //        }


        //    }

        //    // comparing all 26 letter counts if it's equals in count then it's true else false 
        //    for (int i = 0; i <= 256; i++)
        //    {
        //        for (int j = 0; j <= 256; j++)
        //        {
        //            if (ints[i] != ints[j])
        //            {
        //                flag = false; break;
        //            }
        //            else
        //            {
        //                flag = true;
        //                break;
        //            }
        //        }


        //    }
        //    Console.WriteLine(flag);


        //}

        public void C2(string letters)
        {
            string newLetters = letters.ToLower(); // Convert to lowercase for case-insensitive comparison
            int[] counts = new int[26]; // Use 26 as there are 26 letters in the alphabet
            bool flag = true;

            foreach (var l in newLetters)
            {
                if (char.IsLetter(l))
                {
                    int index = l - 'a'; // Map letter to an index (assuming lowercase letters only)
                    counts[index]++;
                }
            }

            int firstNonZeroCount = 0;

            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] != 0)
                {
                    firstNonZeroCount = counts[i];
                    break;
                }
            }

            foreach (var count in counts)
            {
                if (count != 0 && count != firstNonZeroCount)
                {
                    flag = false;
                    break;
                }
            }

            Console.WriteLine(flag);
        }

    }
}