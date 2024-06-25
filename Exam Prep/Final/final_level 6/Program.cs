using System;

namespace final_level_6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Questions questions = new Questions();
                Console.WriteLine("Enter your Question Number ? 1 to 10");
                int number = int.Parse(Console.ReadLine());
                string input = "";

                switch (number)
                {
                    case 1:
                        Console.WriteLine("Insert");
                        input = "dream stream";
                        Console.WriteLine(questions.questions1(input));
                        break;
                    case 2:
                        Console.WriteLine("Missing");
                        input = ("9 3 6 1 7 5 2 4 8");
                        Console.WriteLine(questions.questions2(input));
                        break;
                    case 3:
                        Console.WriteLine("Insert");
                        input = "dream stream";
                        Console.WriteLine(questions.questions3(input));
                        break;
                    case 4:
                        //insert
                        input = "-9 -4 -1 2 13 25 83";
                        int value = -7;
                        Console.WriteLine(questions.questions4(input, value));
                        break;
                    case 5:
                        //even odd
                        input = "5 -2 3 18 99 27 4 16";
                        Console.WriteLine(questions.questions5(input));
                        break;
                    case 6:
                        //second
                        input = "15 13 18 19 26 35 22 33 21 27";
                        (int, int) result = questions.questions6(input);
                        Console.WriteLine(result);
                        break;
                    default:
                        throw new Exception();
                }

            }
            catch (Exception)
            {

                Console.WriteLine("crazy input");
            }


        }
    }


}
