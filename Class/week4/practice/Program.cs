//Write a C# program to find and print all the magic numbers within a specified range (e.g., from 10 to 99). 
//A magic number is a two-digit number whose digits are squared and summed up to produce a single-digit result.
//For example, the number 19 is a magic number because:

//1^2 + 9^2 = 1 + 81 = 82
//8^2 + 2^2 = 64 + 4 = 68
//6^2 + 8^2 = 36 + 64 = 100
//1^2 + 0^2 + 0^2 = 1 + 0 + 0 = 1
//namespace practice
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {


//            Console.WriteLine("enter a 2 digit number");
//            int input = int.Parse(Console.ReadLine());
//            int sum=0;


//            while (input/10 <=10)
//            {
//                int singleDigit = input % 10;
//                int doubleDigit = input / 10;

//                double first = Math.Pow(singleDigit, 2);
//                double second = Math.Pow(doubleDigit, 2);

//                sum = (int)(first + second);
//                input = sum;

//                if (input / 10 = 10)
//                {

//                }
//            }
//            Console.WriteLine(input);
//            Console.WriteLine(sum);



//        }
//    }
//}

//using System;

//namespace practice
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a 2-digit number:");
//            int input = int.Parse(Console.ReadLine());

//            while (input >= 10)
//            {
//                int sum = 0;

//                while (input > 0)
//                {
//                    int digit = input % 10;
//                    sum += digit * digit;
//                    input /= 10;
//                }

//                input = sum;
//            }

//            Console.WriteLine("The magic number is: " + input);
//        }
//    }
//}


//reverse

using System;

class Program
{
    static void Main()
    {
        int[] array = { 1, 2, 3, 4, 5 };

        // Convert the array to a string
        string arrayString = string.Join("", array);

        // Reverse the string using the Reverse function
        string reversedString = Reverse(arrayString);

        // Convert the reversed string back to an array
        //int[] reversedArray = Array.ConvertAll(reversedString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries), int.Parse);

        // Output the reversed array
        //Console.WriteLine(string.Join(", ", reversedArray));
    }

    static string Reverse(string r)
    {
        if (r.Length == 1) return r;
        return r[r.Length - 1] + Reverse(r.Substring(0, r.Length - 1));
    }
}
