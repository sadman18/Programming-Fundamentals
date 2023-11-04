//06 Ending

//Read in two strings (separated by a space) and find the longest common ending between two given strings.
//Note: use of Linq-library or Array-library is forbidden!

//Input/Output
//input:
//dream stream
//output:
//ream

//input:
//cornflakes kellogs
//output:
//s

using System;
using System.Security.Cryptography.X509Certificates;

namespace _06_Ending
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine(); //dream stream //cornflakes kellogs



            string[] word = new string[input.Split().Length];

            for (int i = 0; i < input.Split().Length; i++)
            {
                word[i] = input.Split(" ")[i];
                word[i] = reverse(word[i]);
            }
            string final = match(word[0], word[1]);
            Console.WriteLine(reverse(final));



            // Asif's solution is better, much much better, i wish he could get her
            /*
            string input = "dream stream";
            string reversed = string.Empty;
            for (int i = input.Length-1; i >= 0; i--)
            {
                reversed += input[i];
            }
            Console.WriteLine(reversed);

            string output = string.Empty;
            string firstHalf = reversed.Split(" ")[0];
            string secondHalf = reversed.Split(" ")[1];

            for (int i = 0; i < firstHalf.Length; i++)
            {
                if (firstHalf[i] == secondHalf[i])
                {
                    output = firstHalf[i] + output;
                }
                else break;
            }
            Console.WriteLine(output);
            */
        }

        static string reverse(string w)
        {

            string rev = "";
            for (int i = 0; i < w.Length; i++)
            {
                rev += w[w.Length - i - 1];
            }

            return rev;
        }

        static string match(string w1, string w2)
        {
            string store = "";
            int length = Math.Max(w1.Length, w2.Length);

            for (int i = 0; i < length; i++)
            {
                if (w1[i] == w2[i])
                {
                    store += w1[i];
                }
                else
                {
                    break;
                }

            }
            return store;

        }
    }
}
