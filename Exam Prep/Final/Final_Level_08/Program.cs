using System;

namespace Final_Level_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Question Number between 1 to 10");
            int choice = int.Parse(Console.ReadLine());

            Answers Answer = new Answers();
            string input = "";


            Hello hello = new Hello();

            switch (choice)
            {
                case 1:

                    input = "hello world";
                    hello.Q1(input);
                    break;
                case 2:
                    break;
                case 3:
                    break;
                default:
                    break;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Emordnilap");
                    input = "The reward of a work is to have produced it.";

                    break;
                case 2:
                    Console.WriteLine("Out with odd");
                    input = "4 2 2 5 2 3 2 3 1 5 2 6 6 6";
                    Answer.Q2(input);

                    break;
                case 3:
                    Console.WriteLine(" Fill up the dictionary");
                    input = "1-5 2-10 3-15 5-25 6-30 7-35 8-40 9-45";
                    //Answer.Q3(input);
                    break;
                case 4:
                    Console.WriteLine(" Kaprekar number");
                    input = "105";
                    Answer.Q4(input);

                    break;
                case 5:
                    Console.WriteLine(" Converting a string of binaries to array of  occurences");
                    input = "1,1,0,1,0,0,1,1,1";
                    Answer.Q5(input);

                    break;


            }
        }
    }
}
