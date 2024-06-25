using System;
using System.Threading.Channels;

namespace Exam_sample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string question = Console.ReadLine();

            switch (question)
            {
                case "A":
                    int number1= int.Parse(Console.ReadLine());
                    int number2= int.Parse(Console.ReadLine());
                    SeparateFile.countEmUp(number1,number2);
                    break; 
                case "B":
                    int n1= int.Parse(Console.ReadLine());
                    int n2= int.Parse(Console.ReadLine());
                    question2 Q2 = new question2(n1, n2);
                    Q2.divide(n1,n2);
                    break;
            }


        }
    }
}
