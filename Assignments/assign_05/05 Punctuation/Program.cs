//05 Punctuation

//Read a sentence and correct the punctuation! Replace symbols that occur multiple times with just one instance of the same symbol!
//We consider the following symbols as as punctuation symbols:
//full stops(.), commas(,),question marks(?), exclamation marks(!), colons(:),  hyphen(-), parentheses(()), braces({ }),
// brackets([]), semi - colons(;), apostrophes(') and speech marks ("). 
using System;
namespace Punctuation
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string input = Console.ReadLine();      //Harry''s mother said:::: """What'''s the deal with this wizard???""..
            string store = "";
            string punctuation = ".,?!:-(){}[];'\"";

            for (int i = 0; i < input.Length; i++)
            {

                if (punctuation.Contains(input[i]))
                {
                    if (input[i] != input[i - 1])
                    {
                        store += input[i];
                    }

                }
                else
                {
                    store += input[i];
                }

            }

            Console.WriteLine(store);

        }
    }
}
