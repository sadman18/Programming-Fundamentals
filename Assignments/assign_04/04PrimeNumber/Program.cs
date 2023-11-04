//04 Prime numbers

//Read in a number n and print all prime numbers between 2 and n. (when n < 2 print out 'crazy input'). 
//A prime number is an integer larger than 1, which has only 2 divisors: 1 and itself

//using System;

//namespace _04PrimeNumber
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            int n = int.Parse(Console.ReadLine());
//            string store = "2";

//            if (n>1)
//            {
//                    for (int i = 3; i <= n; i++)
//                    {

//                        for (int j = 2; j < i - 1; j++)
//                        {
//                            if (i % j != 0)
//                            {
//                                store += i.ToString();

//                            }


//                        }


//                    }
//                    Console.WriteLine(store);



//            }
//            else
//            { 
//                Console.WriteLine("crazy input");
//            }
//        }
//    }
//}


using System;

namespace _04PrimeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            if (int.TryParse(Console.ReadLine(), out n))
            {
                if (n < 2)
                {
                    Console.WriteLine("crazy input");
                }
                else
                {
                    for (int i = 2; i <= n; i++)
                    {
                        if (IsPrime(i))
                        {
                            Console.Write(i + " ");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }

        // Function to check if a number is prime
        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
