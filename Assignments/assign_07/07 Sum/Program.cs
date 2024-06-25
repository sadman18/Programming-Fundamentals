//07 Sum

//Read in an integer N and find the sum of all squared integers between 1 and N (exclusive).

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'

//Input / Output
//input:
//85
//output:
//201110

//input:
//3.2
//output:
//converting problem
using System;

namespace _07_Sum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string input = Console.ReadLine();

                if (int.TryParse(input, out int num))
                {
                    double total = 0;
                    if (num > 0)
                    {
                        

                        for (int i = 1; i < num; i++)
                        {
                            // Check for potential overflow before squaring
                            checked
                            {
                                try
                                {
                                    total += Math.Pow(i, 2);
                                }
                                catch (OverflowException)
                                {
                                    Console.WriteLine("too big for this type");
                                    return; // Exit the program if there's an overflow
                                }
                            }
                        }

                        Console.WriteLine(total);
                    }
                    
                    if(num<0)
                    {
                        num = (-1) * num;
                        for (int i = 0; i < num; i++)
                        {
                            total += Math.Pow(i, 2);

                        }
                        Console.WriteLine(total);
                    }
                }
                else
                {
                    Console.WriteLine("converting problem");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }
        }
    }
}

