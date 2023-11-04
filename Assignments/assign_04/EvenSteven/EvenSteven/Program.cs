//04 Even Steven

//Read in two integers, and multiply all even numbers between those two (including bounds).
using System;

namespace EvenSteven
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1 = int.Parse(Console.ReadLine());
            int num2 = int.Parse(Console.ReadLine());
            int length;
            int start;
            double mult = 1;
            if (num1 > 0 && num2 > 0)
            {
                if (num1>num2)
                {
                    start = num2;
                    length = num1;
                }
                else 
                {
                    start = num1;
                    length = num2; 
                }
                for (int i = start; i <= length; i++) 
                {
                    if (i%2==0)
                    {
                        mult *= i;
                    }
                    
                }
                Console.WriteLine(mult);

            }
            else
            {
                Console.WriteLine("invalid");
            }
        }
    }
}
