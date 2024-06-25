using System;
using System.Data.Common;
using System.IO;

namespace Final_Level_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Answers answer = new Answers();
                Console.WriteLine("Enter Question number 1 to 10");
                int Question = int.Parse(Console.ReadLine());
                string input = "";


                switch (Question)
                {

                    case 1:
                        try
                        {
                            input = "789.32"; // "seventeen.three"; // -12;
                            answer.Q1(input);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: 'converting problem' - Please enter a valid number for miles.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case 2:
                        try
                        {
                            input = "ColdPlay.txt";
                            string word = "the"; // Console.ReadLine();
                            answer.Q2(input,word);
                        }
                        catch (FormatException)
                        {
                            // 'converting problem'
                            Console.WriteLine("Error: Converting problem. Please check the input format.");
                        }
                        catch (OverflowException)
                        {
                            // 'too big for this type'
                            Console.WriteLine("Error: The input value is too big for this data type.");
                        }
                        catch (FileNotFoundException)
                        {
                            // 'file not found'
                            Console.WriteLine("Error: File not found. Please provide a valid input file.");
                        }
                        catch (Exception)
                        {
                            // 'crazy input'
                            Console.WriteLine("Error: Crazy input. An unexpected error occurred.");
                        }


                        break;
                    case 3:
                        try
                        {
                            input = "3 9 2 1.7 8 5 4"; //7 28 39 17 2 5 9
                            int start = 1;      //5
                            int end = 5;          //7
                            answer.Q3(input, start, end);
                        }
                        catch (FormatException)
                        {
                            // 'converting problem'
                            Console.WriteLine("Error: Converting problem. Please check the input format.");
                        }
                        catch (OverflowException)
                        {
                            // 'too big for this type'
                            Console.WriteLine("Error: The input value is too big for this data type.");
                        }
                        catch (IndexOutOfRangeException)
                        {
                            // 'index out of range'
                            Console.WriteLine("Error: Index out of range. Please check the array indexing logic.");
                        }
                        catch (Exception)
                        {
                            // 'crazy input'
                            Console.WriteLine("Error: Crazy input. An unexpected error occurred.");
                        }
                     
                        break;
                    case 4:
                        double num1 = 0.0;
                        char oper = '/';
                        double num2 = 3.9;
                        answer.Q4(num1, oper, num2);
                        break;
                    case 5:
                        input = "";
                        answer.Q5(input);
                        break;
                    case 6:
                        Console.WriteLine("Caesar");
                        input = "suger" ;
                        int value = 2;
                        answer.Q6(value,input);
                        break;
                    default:
                        break;
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }


        }
    }
}
