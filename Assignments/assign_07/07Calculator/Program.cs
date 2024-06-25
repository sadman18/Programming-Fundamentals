
//07 Calculator

//Create a calculator that can perform + - * / % . The calculator should always be made with doubles.
//The result should be printed as follows --> Result: ...

//Make your program as bulletproof as possible and print out clear error messages, according to this list:

//-Format exception-- > 'converting problem'
//- DivideByZeroException-- > 'cannot divide by zero'
//- Any other exception --> 'crazy input'
//Input / Output
//input:
//2.8
//*
//3.9
//output:
//Result: 10.92


//input:
//seventeen
///
//6.2
//output:
//converting problem

//using System;


//namespace _07Calculator
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            double[] nums = new double[2];
//            string[] input = new string[3];
//            string opp = "";
//            int count = 0;
//            for (int i = 0; i < 3; i++)
//            {
//                input[i] = Console.ReadLine();
//                if (double.TryParse(input[i], out double num))
//                {
//                    nums[count] += num;
//                    count++;
//                }
//                else if ("+-*/%".Contains(input[i])) 
//                {
//                    opp += input[i];

//                }
//                else
//                {
//                    Console.WriteLine("incorrect format");
//                }
//            }


//            double num1 = nums[0];
//            double num2 = nums[1];
//            double result = 0;


//            switch (opp)
//            {
//                case "+":
//                    result += num1 + num2;
//                    Console.WriteLine(result);
//                    break;
//                case "-":
//                    result += num1 - num2;
//                    Console.WriteLine(result);

//                    break;
//                case "*":
//                    result += num1 * num2;
//                    Console.WriteLine(result);

//                    break;
//                case "/":
//                    result += num1 / num2;
//                    Console.WriteLine(result);

//                    break;
//                case "%":
//                    result += num1 % num2;
//                    Console.WriteLine(result);

//                    break;

//                default:
//                    Console.WriteLine("crazy");
//                    break;
//            }

//        }
//    }
//}


using System;

namespace _07Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                double num1 = double.Parse(Console.ReadLine());

                char op = char.Parse(Console.ReadLine());

                double num2 = double.Parse(Console.ReadLine());

                double result = 0;

                // Perform calculation based on operator
                switch (op)
                {
                    case '+':
                        result = num1 + num2;
                        break;
                    case '-':
                        result = num1 - num2;
                        break;
                    case '*':
                        result = num1 * num2;
                        break;
                    case '/':
                        if (num2 == 0)
                        {
                            Console.WriteLine("cannot divide by zero");
                            return;
                        }
                        result = num1 / num2;
                        break;
                    case '%':
                        result = num1 % num2;
                        break;
                    default:
                        Console.WriteLine("Invalid operator");
                        return;
                }

                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("converting problem");
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }
        }
    }
}
