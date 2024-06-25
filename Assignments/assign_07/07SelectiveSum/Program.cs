//Read in an amount of integers, split by a space. Next, give a starting point and an endpoint.
//The numbers in between (including the start and endpoint) need to be added together and printed out.

//Example:
//10 20 30 45 51
//2
//4
//-------------------- -
//95-- > 20 + 30 + 45
//The number 2 indicates the second number and the number 4 the 4th number. So keep this in account when finding your index.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:

//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- IndexOutOfRangeException-- > 'index out of range'
//- Any other exception --> 'crazy input'
//Input / Output
//input:
//7 28 39 17 2 5 9
//5
//7
//output:
//16


//input:
//3 9 2 1.7 8 5 4
//1
//5
//output:
//converting problem


using System;

namespace _07SelectiveSum
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                string input = Console.ReadLine();
                string[] newInput = input.Split(" ");
                int[] intArray = Array.ConvertAll(newInput, int.Parse);


                int start = int.Parse(Console.ReadLine());
                int end = int.Parse(Console.ReadLine());
                int sum = 0;

                for (int j = start - 1; j < end; j++)
                {
                    sum += intArray[j];
                }

                Console.WriteLine(sum);
            }
            catch (FormatException)
            {
                Console.WriteLine("converting problem");
            }
            catch (OverflowException)
            {

                Console.WriteLine("too big for this type"); ;
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("index out of range");
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }

        }
    }
}