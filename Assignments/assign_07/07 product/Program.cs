//07 Product

//Read in a positive integer N and find the minimal positive integer Q so that the product of the digits of Q is equal to N.
//E.g.: If I want to get 21 (like the first input) I have to find the lowest possible positive number in which I multiply the digits to get 21 --> in this case 37, because 3 * 7 = 21

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//17.8
//output:
//converting problem

//input:
//42
//output:
//67
using System;

namespace _07_product
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            int number = int.Parse(input);
            int x, y, diff, temp = number;
            string store = "";

            for (int i = 2; i < number; i++)
            {

                if (number % i == 0)
                {

                    store += i;
                    x = (number / i);

                    number = x;

                }

            }

            Console.WriteLine(store);
        }
    }
}
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a positive integer N: ");
//        string userInput = Console.ReadLine();

//        string result = FindMinimalProduct(userInput);
//        Console.WriteLine(result);
//    }

//    static string FindMinimalProduct(string input)
//    {
//        try
//        {
//            // Convert input to integer
//            int N = int.Parse(input);

//            // Check if the input is positive
//            if (N <= 0)
//            {
//                throw new ArgumentException("Input must be a positive integer");
//            }

//            // Find the minimal positive integer Q
//            int Q = 1;
//            while (true)
//            {
//                int product = 1;
//                foreach (char digitChar in Q.ToString())
//                {
//                    int digit = int.Parse(digitChar.ToString());
//                    product *= digit;
//                }

//                if (product == N)
//                {
//                    return Q.ToString();
//                }

//                Q++;
//            }
//        }
//        catch (FormatException)
//        {
//            return "converting problem";
//        }
//        catch (OverflowException)
//        {
//            return "too big for this type";
//        }
//        catch (Exception ex)
//        {
//            return $"crazy input: {ex.Message}";
//        }
//    }
//}
