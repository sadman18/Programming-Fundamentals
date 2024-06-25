using System;
using System.Linq;

namespace final_level_6
{
    internal class Questions
    {

        public string questions1(string input)
        {
            //Insert

            string[] store = input.Split(" ");

            if (store.Length != 2)
            {
                // Handle invalid input (not exactly two words)
                throw new Exception();
            }

            string word1 = store[0];
            string word2 = store[1];
            string match = "";

            int length = Math.Min(word1.Length, word2.Length);

            for (int i = length - 1; i >= 0; i--)
            {
                if (word1[i] == word2[i])
                {
                    match = word1[i] + match; // prepend characters to maintain correct order
                }
                else
                {
                    break; // break the loop as soon as a mismatch is found
                }
            }

            return match;
        }


        public string questions2(string input)
        {
            //Missing

            string[] store = input.Split(" ");
            int[] numbers = new int[store.Length];
            int length = store.Length;
            int max = 0;
            int min = 0;
            for (int i = 0; i < length; i++)
            {
                if (int.TryParse(store[i], out numbers[i]))
                {
                    if (numbers[i] > max) max = numbers[i];
                    if (numbers[i] < min) min = numbers[i];

                }
            }
            int sum = 0;
            for (int i = min; i <= max; i++)
            {
                sum += i;
            }

            int missing = sum - numbers.Sum();
            return missing.ToString();
        }
        public string questions3(string input)
        {

            return "or Not ";
        }
        public string questions4(string input, int v)
        {
            // Insert
            string store = "";
            int[] numbers = Array.ConvertAll(input.Split(" "), int.Parse);
            int[] newArray = new int[numbers.Length + 1];

            // Find the correct index to insert v
            int indexToInsert = 0;
            while (indexToInsert < numbers.Length && numbers[indexToInsert] < v)
            {
                newArray[indexToInsert] = numbers[indexToInsert];
                indexToInsert++;
            }

            // Insert v at the correct index
            newArray[indexToInsert] = v;

            // Copy the remaining elements
            for (int i = indexToInsert + 1; i < newArray.Length; i++)
            {
                newArray[i] = numbers[i - 1];
            }

            // Build the result string
            foreach (int i in newArray)
            {
                store += i + " ";
            }

            return store.Trim(); // Trim to remove the trailing space
        }

        public string questions5(string input)
        {
            //even odd

            int[] numbers = Array.ConvertAll(input.Split(" "), int.Parse);
            string store = "";
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    store += "even" + " ";
                }
                else
                {
                    store += "odd" + " ";
                }
            }

            return store;
        }
        public (int, int) questions6(string input)
        {
            //second
            string[] store = input.Split(' ');

            int max = 0;
            int temp = 0;

            Array.Sort(store);
            for (int i = 0; i < store.Length; i++)
            {
                if (int.TryParse(store[i], out int number))
                {
                    if (max < number)
                    {
                        temp = max;
                        max = number;
                    }

                }

            }

            return (temp, max);




        }
    }
}