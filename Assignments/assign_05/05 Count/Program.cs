//05 Count
//Read in a string and count the vowels, consonants, digits, and other characters (exclude spaces!).
using System;

namespace _05_Count
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
                string input = Console.ReadLine().Replace(" ", "").Trim().ToLower();


                int vowel = 0;
                int consonent = 0;
                int special = 0;
                int digit = 0;


                for (int i = 0; i < input.Length; i++)
                {
                    char C = (char)input[i];

                    if (Char.IsLetterOrDigit(C))
                    {
                        if (Char.IsLetter(C))
                        {
                            if (C == 'a' || C == 'e' || C == 'i' || C == 'o' || C == 'u')
                            {
                                vowel++;
                            }
                            else
                            {
                                consonent++;
                            }
                        }
                        else
                        {
                            digit++;
                        }
                    }
                    else
                    {
                        special++;
                    }

                }
                Console.WriteLine($"consonants: {consonent}");
                Console.WriteLine($"vowels: {vowel}");
                Console.WriteLine($"digits: {digit}");
                Console.WriteLine($"other: {special}");
            }
        }
    }

