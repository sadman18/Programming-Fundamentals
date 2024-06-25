using System;
namespace Retake_Exam
{
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("which question do you want ?");
                Console.WriteLine("A2\nB2\nC2");
                string choice = Console.ReadLine();
                Answers answer = new Answers();
                switch (choice)
                {
                    case "A2":

                        Console.WriteLine("pangram");
                        Console.WriteLine("enter the the line number you want to check from the given text?");
                        int input = int.Parse(Console.ReadLine());
                        answer.A2(input);
                        break;

                    case "B2":
                        Console.WriteLine("karprekar number");
                        Console.WriteLine("which number do you want to check");
                        input = int.Parse(Console.ReadLine());
                        answer.B2(input);
                        break;

                    case "C2":
                        Console.WriteLine("boolien");
                        Console.WriteLine("enter a string to check whether it have equal amount of duplicate alphebet or not");
                        string letters = Console.ReadLine();
                        answer.C2(letters);
                        break;

                }
            }
            catch (Exception)
            {

                Console.WriteLine("crazy input");
            }




        }
    }
}
