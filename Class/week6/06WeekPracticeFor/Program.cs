using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace _06WeekPracticeFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int students = int.Parse(Console.ReadLine());  //row
            int tests = int.Parse(Console.ReadLine()); // column

            double[,] reportCard = new double[students,tests];

            for (int i = 0; i < students; i++)
            { 
                for (int j = 0; j < tests; j++)
                {
                    Console.Write($"Grade for test {j+1} of student{i+1}: ");
                    reportCard[i,j] = Convert.ToDouble(Console.ReadLine());
                }
            }
            Console.WriteLine();

            foreach (var item in reportCard)
            {
                Console.Write(item + "--");
            }
            Console.WriteLine();

            for (int i = 0; i < students; i++)
            {
                double sum = 0;
                for (int j = 0;j < tests; j++)
                {
                    sum += reportCard[i,j];
                }
                Console.WriteLine($"average for test {i+1} is {sum/tests}");

            }

            for (int i = 0; i < tests; i++)
            {
                double sum = 0;
                for (int j = 0; j < students; j++)
                {
                    sum += reportCard[j, i];
                }
                Console.WriteLine($"average for students {i+1} is {sum/students}");
            }

        }
    }
}
