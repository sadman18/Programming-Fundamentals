using System;
//Read in a number and return the negative number when a number is already negative, nothing changes,
//when the number is 0, print 'error converting'.

namespace Negative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            if (int.TryParse(input,out int number))
            {
                if (number < 0)
                {
                    Console.WriteLine(number);
                }
                else if (number > 0)
                {
                    number *= -1;
                    Console.WriteLine(number);
                }
                else if (number == 0)
                {
                    Console.WriteLine("error converting");
                }
            }
            
            else
            {
                Console.WriteLine("crazy input");
            }

        }
    }
}
