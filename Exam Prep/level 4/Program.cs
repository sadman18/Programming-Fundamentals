using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace level_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //###############################################################
            //04 Harmonic series
            //try
            //{
            //    string input = Console.ReadLine();
            //    int number  = int.Parse(input);
            //    double sum = 0;

            //    if (number!=0)
            //    {
            //        for (int i = 1; i <= number; i++)
            //        {
            //            sum += 1.0 / i;
            //        }
            //        Console.WriteLine($"{sum:F2}");
            //    }
            //    else
            //    {
            //        throw new Exception();
            //    }



            //}

            //catch (FormatException ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}
            //catch(OverflowException ex)
            //{
            //    Console.WriteLine(ex.Message + "hi");
            //}
            //catch 
            //{
            //    Console.WriteLine("crazy");
            //}

            //finally
            //{
            //    Console.WriteLine("great"); 
            //}

            //###############################################################
            //Question: Sum of Odd Numbers

            //try
            //{

            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("crazy");
            //}

            //try
            //{
            //    string input = Console.ReadLine();
            //    double count = 1.0;
            //    double sum = 0.0;
            //    if (int.TryParse(input, out int number))
            //    {
            //        for (int i = 0; i < number; i++)
            //        {
            //            sum += count;
            //            count += 2;

            //        }
            //        Console.WriteLine($"{sum:F3}");

            //    }
            //    else
            //    {
            //        throw new Exception();
            //    }


            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("crazy");
            //}

            //###############################################################
            //04 Roman to decimal

            //try
            //{
            //    Console.Write("Enter a Roman numeral: ");
            //    string input = Console.ReadLine().ToUpper(); // Convert input to uppercase for case-insensitivity
            //    string store = "MDCLXVI";
            //    int value = 0;

            //    for (int i = 0; i < input.Length; i++)
            //    {
            //        if (!store.Contains(input[i]))
            //        {
            //            throw new Exception();
            //        }
            //        else
            //        {
            //            switch (input[i])
            //            {
            //                // M = 1000, D = 500, C = 100, L = 50, X = 10, V = 5, and I = 1
            //                case 'M':
            //                    value += 1000;
            //                    break;
            //                case 'D':
            //                    value += 500;
            //                    break;
            //                case 'C':
            //                    value += 100;
            //                    break;
            //                case 'L':
            //                    value += 50;
            //                    break;
            //                case 'X':
            //                    value += 10;
            //                    break;
            //                case 'V':
            //                    value += 5;
            //                    break;
            //                case 'I':
            //                    value += 1;
            //                    break;
            //            }
            //        }
            //    }

            //    Console.WriteLine(value);
            //}


            //catch (Exception)
            //{
            //    Console.WriteLine("Invalid Roman numeral input");
            //}


            //###############################################################
            //Question: Reverse a String

            //try
            //{
            //    string input = Console.ReadLine();
            //    string store = string.Empty;

            //    if (input != string.Empty)
            //    {
            //        for (int i = input.Length - 1; i >= 0; i--)
            //        {
            //            store += input[i];

            //        }
            //        Console.WriteLine(store);

            //    }


            //    else
            //    {
            //        throw new Exception();
            //    }
            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("Error: Input string is empty");
            //}

            //###############################################################
            //04 Prime numbers


            //int n = int.Parse(Console.ReadLine());
            //if (n > 1)
            //{
            //    for (int num = 2; num <= n; num++)
            //    {
            //        bool prime = true;
            //        int divider = 2;
            //        int maxDivider = (int)Math.Sqrt(num);
            //        while (divider <= maxDivider)
            //        {
            //            if (num % divider == 0)
            //            {
            //                prime = false;
            //                break;
            //            }
            //            divider++;
            //        }
            //        if (prime)
            //        {
            //            Console.Write(num + " ");
            //        }
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("crazy input");
            //}

            //or

            //    int n;
            //    if (int.TryParse(Console.ReadLine(), out n))
            //    {
            //        if (n < 2)
            //        {
            //            Console.WriteLine("crazy input");
            //        }
            //        else
            //        {
            //            for (int i = 2; i <= n; i++)
            //            {
            //                if (IsPrime(i))
            //                {
            //                    Console.Write(i + " ");
            //                }
            //            }
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid input. Please enter a valid integer.");
            //    }
            //}

            //// Function to check if a number is prime
            //static bool IsPrime(int number)
            //{
            //    if (number < 2) return false;
            //    for (int i = 2; i * i <= number; i++)
            //    {
            //        if (number % i == 0) return false;
            //    }
            //    return true;
            //}


            //###############################################################
            //04 Factorial


            //try
            //{
            //    string input = Console.ReadLine();

            //    if (int.TryParse(input, out int number))
            //    {
            //        int output = factorial(number);
            //        Console.WriteLine(output);
            //    }
            //    else
            //    {
            //        throw new Exception();
            //    }

            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("crazy input");
            //}
            ////void factorial(int x)
            ////{
            ////    int store = 1;
            ////    for (int i = 1; i <= x; i++)
            ////    {
            ////        store *= i;
            ////    }
            ////    Console.WriteLine(store);
            ////}

            ////or

            //int factorial(int x)
            //{
            //    int store = 1;
            //    for (int i = 1; i <= x; i++)
            //    {
            //        store *= i;
            //    }
            //    return (store);
            //}
            //###############################################################
            //# Question: Sum of First 'n' Natural Numbers

            // Write a C# program that reads a positive integer 'n' and calculates the sum of the first 'n'
            // natural numbers. Display the series and the sum.

            //Input / Output:

            //Input:
            //5
            //Output:
            //1 + 2 + 3 + 4 + 5
            //Sum = 15

            //Input:
            //8
            //Output:
            //1 + 2 + 3 + 4 + 5 + 6 + 7 + 8
            //Sum = 36

            //try
            //{
            //    string input = Console.ReadLine();

            //    if (int.TryParse(input, out int number))
            //    {
            //        int output = SumOfNaturals(number);
            //        Console.WriteLine(output);
            //    }
            //    else
            //    {
            //        throw new Exception();
            //    }

            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("crazy input");
            //}

            //int SumOfNaturals(int x){
            //    int store = 0;
            //    for (int i = 1; i <= x; i++)
            //    {
            //        store += i;
            //    }
            //    return store;
            //}

            //###############################################################
            //04 BigOrSmallPond


            //int count = 0;
            //for (int i = 0; i < 5; i++)         //loop 5 times
            //{
            //    zeroLoop(i);
            //    for (int j = count; j < 8; j++)     //prints 8 times, decreases 2 times till 2
            //    {
            //        Console.Write("~");
            //    }
            //    count += 2;
            //    zeroLoop(i);
            //    Console.WriteLine();
            //}

            //void zeroLoop(int x)
            //{
            //    for (int i = 0; i <= x; i++)
            //    {
            //        Console.Write('0');
            //    }
            //}


            //###############################################################
            //04 Floyd's triangle
            //int input = int.Parse(Console.ReadLine());
            //int count = 1;

            //for (int i = 0; i < input; i++)  // loop 7 times
            //{
            //    for (int j = 0; j <= i; j++)    //loop increase 7imes (0 till 6)
            //    {
            //        Console.Write(count);
            //        count++;
            //    }
            //    Console.WriteLine();
            //}

            ////###############################################################
            //04 Even Steven

            //int input1= int.Parse(Console.ReadLine());
            //int input2= int.Parse(Console.ReadLine());
            //int max = Math.Max(input1, input2);
            //int min = Math.Min(input1, input2);

            //int mult=1;
            //for (int i = min; i <= max; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        mult = mult * i;
            //    }

            //}
            //Console.WriteLine(mult);

            ////###############################################################
            //04 Largest

            //int max = -999;

            //while (true)
            //{
            //    string input = Console.ReadLine();

            //    if (input.ToUpper() == "X")
            //    {
            //        break;
            //    }
            //    else
            //    {
            //        int.TryParse(input, out int num );
            //        max = Math.Max(max, num);
                                        
            //    }

            //}
            //Console.WriteLine(max);



        }
    }
}
