//06 Element frequency

//Read in an array of characters. (Your're allowed to use .ToCharArray()) 
//Count for each character in the array the frequency of it's occurence.

//Tip: Use the ascii values and create an array of integers that houses every single possible character.

//Note: use of Linq-library or Array-library is forbidden!


//Input/Output
//input:
//hello, world!

//output:
//Character ' ': 1 times
//Character '!': 1 times
//Character ',': 1 times
//Character 'd': 1 times
//Character 'e': 1 times
//Character 'h': 1 times
//Character 'l': 3 times
//Character 'o': 2 times
//Character 'r': 1 times
//Character 'w': 1 times

using System;

class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();
        char[] charArray = input.ToCharArray();

        int[] charCount = new int[256]; // Assuming ASCII characters

        foreach (char c in charArray)
        {
            charCount[c]++;
        }

        for (int i = 0; i < charCount.Length; i++)
        {
            if (charCount[i] > 0)
            {
                Console.WriteLine($"Character '{(char)i}': {charCount[i]} times");
            }
        }
    }
}

