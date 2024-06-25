//08 Zero

//Read in a series of integers and find the two elements whose sum is closest to zero. The sum has to be positive.
//There are no duplicates in the array.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//-1 -5 2 7 -6
//output:
//1
//- 1 2

//input:
//12 -7 3 2 -6 5 -9 8 -2 15
//output:
//0
//2 - 2

using System;
namespace _08_Zero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //converter for int array to 

            try
            {
                string input = Console.ReadLine();
               
                int[] numbers = Array.ConvertAll(input.Split(" "), int.Parse);

                int diff = int.MaxValue;
                int closestNum1 = 0, closestNum2 = 0;

                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    for (int j = i + 1; j < numbers.Length; j++)
                    {
                        int sum = numbers[i] + numbers[j];
                        if (sum >= 0 && sum < diff)
                        {
                            diff = sum;
                            closestNum1 = numbers[i];
                            closestNum2 = numbers[j];
                        }
                    }
                }

                Console.WriteLine(diff);
                Console.WriteLine($"{closestNum1} {closestNum2}");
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
    }
}


