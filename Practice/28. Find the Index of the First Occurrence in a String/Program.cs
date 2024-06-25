//28.Find the Index of the First Occurrence in a String
//Given two strings needle and haystack, return the index of the first occurrence of needle in haystack, or -1 if needle is not part of haystack.

//Example 1:

//Input: haystack = "sadbutsad", needle = "sad"
//Output: 0
//Explanation: "sad" occurs at index 0 and 6.
//The first occurrence is at index 0, so we return 0.
//Example 2:

//Input: haystack = "leetcode", needle = "leeto"
//Output: -1
//Explanation: "leeto" did not occur in "leetcode", so we return -1.

using System;

namespace _28._Find_the_Index_of_the_First_Occurrence_in_a_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string haystack1 = "sadbutsad";
            string needle1 = "sad";
            Console.WriteLine(StrStr(haystack1, needle1)); // Output: 0

            string haystack2 = "leetcode";
            string needle2 = "leeto";
            Console.WriteLine(StrStr(haystack2, needle2)); // Output: -1
        }

        static int StrStr(string haystack, string needle)
        {
            int hayLength = haystack.Length;
            int needleLength = needle.Length;

            // Iterate through the haystack
            for (int i = 0; i <= hayLength - needleLength; i++)
            {
                // Check if the substring of haystack matches the needle
                if (haystack.Substring(i, needleLength) == needle)
                {
                    return i; // Return the index of the first occurrence
                }
            }

            return -1; // Return -1 if needle is not part of haystack
        }
    }

}
