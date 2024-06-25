//08 Fill up the dictionary

//Read in a key-value pair. Both are integers and the keys always go from 1 to 9. There's one key-value pair missing. Print out the missing key and the value based on the pattern of integers provided in the other pairs.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//1-5 2-10 3-15 5-25 6-30 7-35 8-40 9-45
//output:
//4 - 20

//input:
//1-7 3-21 4-28 5-35 6-42 7-49 8-56 9-63
//output:
//2 - 14


using System;
using System.Collections.Generic;
namespace _08_Fill_up_the_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string input = Console.ReadLine();//"1-5 2-10 3-15 5-25 6-30 7-35 8-40 9-45";
                Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();

                //store in dictionary
                foreach (var pair in input.Split(" "))
                {
                    string[] arr = pair.Split('-');
                    int key = int.Parse(arr[0]);
                    int value = int.Parse(arr[1]);
                    keyValuePairs.Add(key, value);
                }

                // Find the missing key
                int missingKey = FindMissingKey(keyValuePairs);

                if (missingKey != -1)
                {
                    // Calculate multiplication missing value based on the pattern
                    int missingValue = keyValuePairs[1] * missingKey;
                    Console.WriteLine($"{missingKey}-{missingValue}");
                }
                else
                {
                    Console.WriteLine("No missing key found.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("converting problem");
            }
            catch (OverflowException)
            {
                Console.WriteLine("too big for this type");
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }
        }

        //missing key function 
        static int FindMissingKey(Dictionary<int, int> keyValuePairs)
        {
            for (int key = 1; key <= 9; key++)
            {
                if (!keyValuePairs.ContainsKey(key))
                {
                    return key;
                }
            }
            return -1;
        }
    }   }

