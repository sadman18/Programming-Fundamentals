using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Channels;

namespace Exam_sample
{
    public class SeparateFile
    {
        public static void countEmUp(int number1,int number2)
        {
            int sum = number1 + number2;
            Console.WriteLine(sum);
        }
        public static void Multiply (int number1,int number2)
        {
                int result = number1 * number2;
                Console.WriteLine(result);
        }
    }
}
