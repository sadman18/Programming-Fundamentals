//03 Numerical to letter grade

//Read in a numerical grade as an integer that's between 0 and 100. Change this grade to it's corresponding letter grade: A, B, C, D or F. Includ a + or - if needed.
//Look up the scales and code away.
using System;

namespace GradeLetter
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int marks = int.Parse(Console.ReadLine());

            string letterGrade;

            if (marks >= 90)        
                letterGrade = "A" + (marks >= 97 ? "+" : marks <= 93 ? "-" : ""); // using 3 conditions in shortcut method
            else if (marks >= 80)
                letterGrade = "B" + (marks >= 87 ? "+" : marks <= 83 ? "-" : "");
            else if (marks >= 70)
                letterGrade = "C" + (marks >= 77 ? "+" : marks <= 73 ? "-" : "");
            else if (marks >= 60)
                letterGrade = "D" + (marks >= 67 ? "+" : marks <= 63 ? "-" : "");
            else
                letterGrade = "F";

            Console.WriteLine(letterGrade);
        }
    }
}
