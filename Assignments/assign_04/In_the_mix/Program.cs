//04 Mix it up!

//Read in two strings and create a new word by mixing both strings. Start with the longest word and alternately take a character of both words until all characters are used in the mix. (tip: work with the length of a word and ElementAt())
//Next to using System; at the top of your code, you might also have to include using System.Linq;

using System;
namespace In_the_mix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input1 = Console.ReadLine();

            string input2 = Console.ReadLine();

            string mix = "";

            int maxLength = Math.Max(input1.Length, input2.Length);

            for (int i = 0; i < maxLength; i++)
            {
                if (input1.Length > input2.Length)
                {
                    if (i < input1.Length)
                    {
                        mix += input1[i];
                    }
                    if (i < input2.Length)
                    {
                        mix += input2[i];
                    }

                }
                else
                {
                    if (i < input2.Length)
                    {
                        mix += input2[i];
                    }

                    if (i < input1.Length)
                    {
                        mix += input1[i];
                    }
                    
                }


            }

            Console.WriteLine(mix);
        }
    }
}
