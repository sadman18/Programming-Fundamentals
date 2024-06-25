
//09 MonsterProblem
//You code just one enormous monster assignment, in which you make 10 methods.
//We're basically cramming this week's ten exercises into one big exercise, so that -

//1
//string SumOfChars(string word1, string word2) --> returns "Match made in heaven!"
//if the ascii value totals add up, if they don't, return "Terrible matchup!" 

//2
//bool IsFibonacci(int number) --> determines whether a number is part of the Fibonacci sequence or not 

//3
//string ReverseCase(string text) --> Reverses the case of a text 

//4
//bool Anagram(string text1, string text2) --> determines whether 2 inputted texts are anagrams of each other 

//5
//int FizzBuzz(int n) --> print out the numbers from 1 through n (included), but for multiples of 3 print "Fizz",
//for multiples of 5, print "Buzz" and if they are multiples of both, print "FizzBuzz"

//6
//int LCM(int a, int b) --> returns the lowest common multiplier of 2 numbers

//7
// string Characters(string textfile)-- > Read in a file(download files: Boeken.zip , files already in CodeGrade)
//and find the most used vowel and consonant. 

//int Scrabble(string english, string valueSearch) -->
//Read in the english dictionary (download files: english.txt Download english.txt, files already in CodeGrade)
//and calculate the score you will get if you play a given word in Scrabble.

//8
//Scoring works the following way:  1 point - a, e, i, o, u, l, n, s t, r
//2 points – d, g     3 points - b, c, m, p     4 points - f, h, v, w, y     5 points - k     8 points - j,
//x     10 points - q, z

//9
//string Morse(string file, string message) --> Read in the file that contains a morse alphabet
//and it's corresponding characters (download files: Morse.txt Download Morse.txt, files already in CodeGrade)
//and read in a message. This message can be in Morse Code or in English.
//It's up to you to provide the other variant.
//The morse characters are always split with a space in between each character. 
//e.g. input: .... . .-.. .-..--- .---- - .-. .- ..-..--> output: HELLOWORLD
// input: HELLOWORLD-- > output: .... . .-.. .-..--- .---- - .-. .- ..-..

//10
// string Flip(string T)-- > Read in a square matrix and flip it. You start with one input and inside of your method,
// continue asking for inputs up until you've reached the length of the first (because --> square matrix).
// Then flip it.

//As input you first get the number of the correct method, then the correct input for that method!
//If your input has the wrong format you return the message "crazy input"


//SumOfChars IsFibonacci 	ReverseCase	Anagram	FizzBuzz
//input
//1
//hello
//gdkkn 

//output
//Match made in heaven!

//###//###//###//###//###//###//###//###//###

//input
//2
//160

//output
//False

//###//###//###//###//###//###//###//###//###

//input
//3
//This is texT

//output
//tHIS IS TEXt

//###//###//###//###//###//###//###//###//###

//input
//4
//listen
//silent

//output
//True

//###//###//###//###//###//###//###//###//###

//input
//5
//12

//output
//1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz

//LCM	Characters	Scrabble	Morse	Flip

//###//###//###//###//###//###//###//###//###

//input
//6
//129
//7

//output
//903

//###//###//###//###//###//###//###//###//###

//input
//7
//MaxHavelaar.txt

//output
//vowel e
//consonant n

//###//###//###//###//###//###//###//###//###

//input
//8
//english.txt
//photo

//output
//10

//###//###//###//###//###//###//###//###//###

//input
//9
//Morse.txt
//.... . .-.. .-.. --- .-- --- .-. .-.. -..

//output
//HELLOWORLD

//###//###//###//###//###//###//###//###//###

//input
//10
//abc
//def
//ghi

//output
//ghi
//def
//abc

//###//###//###//###//###//###//###//###//###

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace _09_MonsterProblem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                int input = int.Parse(Console.ReadLine());
                string result; bool Bresult; int Iresult;
                switch (input)
                {
                    case 1:

                        string word1 = Console.ReadLine();  //hello
                        string word2 = Console.ReadLine();  //gdkkn  // gdkks
                        result = SumOfChars(word1, word2);
                        Console.WriteLine(result);
                        break;

                    case 2:

                        int number = int.Parse(Console.ReadLine());
                        Bresult = IsFibonacci(number);
                        Console.WriteLine(Bresult);
                        break;

                    case 3:

                        string text = Console.ReadLine(); //This is texT
                        result = ReverseCase(text);
                        Console.WriteLine(result);
                        break;

                    case 4:

                        string text1 = Console.ReadLine().Replace(" ", "").ToLower(); // listen
                        string text2 = Console.ReadLine().Replace(" ", "").ToLower();  //silent
                        Bresult = Anagram(text1, text2);
                        Console.WriteLine(Bresult);
                        break;

                    case 5:

                        int n = int.Parse(Console.ReadLine());     //18 
                        result = FizzBuzz(n);
                        Console.WriteLine(result);
                        break;

                    case 6:
                        int a = int.Parse(Console.ReadLine());  //3 4  // 58 155    
                        int b = int.Parse(Console.ReadLine());
                        Iresult = LCM(a, b);
                        Console.WriteLine(Iresult);
                        break;

                    case 7:

                        string textfile = Console.ReadLine();   //MaxHavelaar.txt
                        result = Characters(textfile);
                        Console.WriteLine(result);
                        break;
                    case 8:
                        // 1 point - a, e, i, o, u, l, n, s t, r
                        //2 points – d, g     3 points - b, c, m, p
                        //4 points - f, h, v, w, y     5 points - k
                        //8 points - j,x
                        //10 points - q, z

                        string english = Console.ReadLine();    //english.txt
                        string search = Console.ReadLine();    //photo
                        Iresult = Scrabble(english, search);
                        Console.WriteLine(Iresult);
                        break;

                    case 9:

                        string file = Console.ReadLine(); //"Morse.txt";
                        string message = Console.ReadLine();   // ".... . .-.. .-.. --- .-- --- .-. .-.. -..";
                        result = Morse(file, message);
                        Console.WriteLine(result);
                        break;

                    case 10:

                        string T = Console.ReadLine();
                        result = Flip(T);
                        Console.WriteLine(result);
                        break;

                    default:
                        Console.WriteLine("1crazy input");
                        break;

                }
            }
            catch (Exception)
            {

                Console.WriteLine("crazy input");
            }
        }


        //case1
        static string SumOfChars(string word1, string word2)
        {

            string[] words = { word1, word2 };
            int[] diff = new int[words.Length];
            for (int i = 0; i < words.Length; i++)
            {
                foreach (var item in words[i])
                {
                    diff[i] += item;
                }
            }


            if (diff[0] == diff[1])
            {
                return "Match made in heaven!";
            }

            else
            {
                return "Terrible matchup!";
            }
        }

        //case2
        static bool IsFibonacci(int number)
        {
            int number1 = 0;
            int number2 = 1;
            int temp = 0;

            bool res = false;
            while (temp < number)
            {
                temp = number1 + number2;
                number1 = number2;
                number2 = temp;
                if (temp == number)
                {
                    res = true;
                }
            }

            return res;

        }

        //case 3
        static string ReverseCase(string text)
        {
            string store = "";

            foreach (char item in text)
            {
                if (char.IsUpper(item))
                {
                    store += item.ToString().ToLower();
                }
                if (char.IsWhiteSpace(item))
                {
                    store += item.ToString();
                }
                if (char.IsLower(item))
                {
                    store += item.ToString().ToUpper();
                }

            }
            return store;

        }


        // case 4
        // solving using char conversion to Int value and comparing
        static bool Anagram(string text1, string text2)
        {

            int[] count1 = new int[256];
            int[] count2 = new int[256];

            foreach (var c in text1)
            {
                count1[c]++;
            }
            foreach (var c in text2)
            {
                count2[c]++;
            }

            for (int i = 0; i < 256; i++)
            {
                if (count1[i] != count2[i])
                {
                    return false;
                }

            }
            return true;

        }

        // ################# using Dictionary ###################
        //bool Anagram(string text1, string text2)
        //{
        //    if (text1.Length != text2.Length)
        //    {
        //        return false;
        //    }

        //    // Create character frequency dictionaries for both strings
        //    Dictionary<char, int> freq1 = new Dictionary<char, int>();
        //    Dictionary<char, int> freq2 = new Dictionary<char, int>();

        //    // Update frequencies for text1
        //    foreach (char c in text1)
        //    {
        //        if (freq1.ContainsKey(c))
        //        {
        //            freq1[c]++;
        //        }
        //        else
        //        {
        //            freq1[c] = 1;
        //        }
        //    }

        //    // Update frequencies for text2
        //    foreach (char c in text2)
        //    {
        //        if (freq2.ContainsKey(c))
        //        {
        //            freq2[c]++;
        //        }
        //        else
        //        {
        //            freq2[c] = 1;
        //        }
        //    }

        //    // Compare the frequency dictionaries
        //    return freq1.OrderBy(pair => pair.Key)
        //                 .SequenceEqual(freq2.OrderBy(pair => pair.Key));
        //}


        //case 5


        static string FizzBuzz(int n)
        {
            string store = "";
            for (int i = 1; i <= n; i++)
            {
                if ((i % 3 == 0) && (i % 5 == 0))
                {
                    store += ("FizzBuzz" + " ");
                }
                else if (i % 3 == 0)
                {
                    store += ("Fizz" + " ");
                }
                else if (i % 5 == 0)
                {
                    store += ("Buzz" + " ");
                }
                else if ((i % 3 == 0) && (i % 5 == 0))
                {
                    store += ("FizzBuzz" + " ");
                }
                else
                {
                    store += (i + " ");
                }
            }
            return store;
        }

        //case 6
        static int LCM(int a, int b)
        {
            // Use the formula LCM(a, b) = |a * b| / GCD(a, b)
            return Math.Abs(a * b) / GCD(a, b);
        }

        // Method to calculate the GCD (Greatest Common Divisor) using Euclidean Algorithm
        static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }


        //case 7
        static string Characters(string textfile)
        {
            char[] Vstore = new char[256];
            char[] Cstore = new char[256];
            int Vcount = 0;
            int Ccount = 0;
            string vowels = "aeiou";
            string consonants = "bcdfghjklmnpqrstvwxyz";

            foreach (var alpha in File.ReadAllText(textfile).ToLower())
            {

                if (char.IsLetter(alpha))
                {
                    if (vowels.Contains(alpha))
                    {
                        Vstore[alpha]++;

                    }
                    if (consonants.Contains(alpha))
                    {
                        Cstore[alpha]++;
                    }
                }
            }

            char v = (char)Array.IndexOf(Vstore, Vstore.Max());
            char c = (char)Array.IndexOf(Cstore, Cstore.Max());
            Console.WriteLine($"vowel {v}\nconsonant {c}");

            return "";
        }
        //case 8

        static int Scrabble(string english, string search)
        {
            string valueSearch = "";
            StreamReader sr = File.OpenText(english);
            string read = sr.ReadToEnd();
            sr.Close();

            if (read.Contains(search))
            {
                valueSearch = search;
            }
            else
            {
                Console.WriteLine("not contains in file");
            }
            Dictionary<char, int> pairs = new Dictionary<char, int>();
            pairs.Add('a', 1);
            pairs.Add('e', 1);
            pairs.Add('i', 1);
            pairs.Add('o', 1);
            pairs.Add('u', 1);
            pairs.Add('l', 1);
            pairs.Add('n', 1);
            pairs.Add('s', 1);
            pairs.Add('t', 1);
            pairs.Add('r', 1);

            pairs.Add('d', 2);
            pairs.Add('g', 2);

            pairs.Add('b', 3);
            pairs.Add('c', 3);
            pairs.Add('m', 3);
            pairs.Add('p', 3);

            pairs.Add('f', 4);
            pairs.Add('h', 4);
            pairs.Add('v', 4);
            pairs.Add('w', 4);
            pairs.Add('y', 4);

            pairs.Add('k', 5);

            pairs.Add('j', 8);
            pairs.Add('x', 8);

            pairs.Add('q', 10);
            pairs.Add('z', 10);

            int value = 0;
            for (int i = 0; i < valueSearch.Length; i++)
            {
                char currentChar = valueSearch[i];
                if (pairs.ContainsKey(currentChar))
                {
                    value += pairs[currentChar];
                }
            }

            return value;

            //for (int i = 0; i < valueSearch.Length; i++)
            //{
            //    if (pairs.TryGetValue(valueSearch, out int value))
            //    {
            //        Console.WriteLine($"The value for '{valueSearch}' is: {value}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"'{valueSearch}' is not present in the dictionary.");
            //    }
            //}


        }

        //case 9
        static string Morse(string file, string message)
        {
            string store = "";
            Dictionary<string, char> morseToNumber = new Dictionary<string, char>();

            foreach (string line in File.ReadLines(file))
            {
                string[] parts = line.Split(' ');

                // storing all codes of file to dictionary as key and value
                if (parts.Length == 2 && char.TryParse(parts[1], out char value))
                {
                    morseToNumber[parts[0].Trim()] = value;
                }

                //Invalid format in the file
                else
                {
                    Console.WriteLine(line);
                }
            }

            string sep = ".-";
            if (message.Contains(sep))
            {
                string[] morseLetters = message.Split(' ');
                foreach (var morseLetter in morseLetters)
                {
                    if (morseToNumber.ContainsKey(morseLetter))
                    {
                        store += $"{morseToNumber[morseLetter]}";
                    }
                    else
                    {
                        Console.WriteLine("?");
                    }
                }
                return store;
            }
            else
            {
                foreach (var morseLetter in message)
                {
                    if (morseToNumber.ContainsValue(morseLetter))
                    {
                        store += $"{morseToNumber.Keys}";
                    }
                    else
                    {
                        Console.WriteLine("?");
                    }
                }
                return store;
            }

            // matching message with dictionary and showing output

        }

        //static string Morse(string file, string message)
        //{
        //    string output = "";
        //    Dictionary<string, char> morseToNumber = new Dictionary<string, char>();
        //    //Dictionary<string, char> morseToLetter = new Dictionary<string, char>();

        //    foreach (string line in File.ReadLines(file))
        //    {
        //        string[] parts = line.Split(' ');

        //        // storing all codes of file to dictionary as key and value
        //        if (parts.Length == 2 && char.TryParse(parts[1], out char value))
        //        {
        //            morseToNumber[parts[0].Trim()] = value;
        //        }

        //        //if (parts.Length == 2)
        //        //{
        //        //    morseToLetter[parts[1]] = ;
        //        //}
        //        //// Invalid format in the file
        //        else
        //        {
        //            Console.WriteLine("Invalid format in the file: " + line);
        //        }
        //    }

        //    if (message.Contains(".-"))
        //    {
        //        string[] morseLetters = message.Split(' ');
        //        foreach (var morseLetter in morseLetters)
        //        {
        //            if (morseToNumber.ContainsKey(morseLetter))
        //            {
        //                output += morseToNumber[morseLetter];
        //            }
        //            else if (morseLetter == "")
        //            {
        //                output += " ";
        //            }
        //            else
        //            {
        //                Console.WriteLine("?");
        //            }
        //        }
        //    }
        //    else
        //    {
        //        foreach (var morseLetter in message.Split(' '))
        //        {
        //            if (morseToNumber.ContainsValue(morseLetter[0]))
        //            {
        //                foreach (var key in morseToNumber.Keys)
        //                {
        //                    if (morseToNumber[key] == morseLetter[0])
        //                    {
        //                        output += key + " ";
        //                        break;
        //                    }
        //                }
        //            }
        //            else if (morseLetter == "")
        //            {
        //                output += " ";
        //            }
        //            else
        //            {
        //                Console.WriteLine("?");
        //            }
        //        }
        //    }

        //    return output.Trim();
        //}


        //case 10
        static string Flip(string T)
            {
                string[] store = new string[T.Length];
                string res = "";
                int len = T.Length;
                store[0] = T;

                for (int i = 1; i < len; i++)
                {
                    store[i] = Console.ReadLine();
                }

                for (int i = len - 1; i >= 0; i--)
                {
                    res += store[i] + "\n";
                }

                return res;
            }

        }
    }

