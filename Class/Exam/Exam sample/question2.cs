using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Exam_sample
{
    internal class question2
    {
        public int N1 { get; set; }
        public int N2 { get; set; }

        public question2(int n1,int n2)
        {
            N1 = n1; N2=n2;
        }

        public void divide(int n1,int n2)
        {
            double result = N1 / N2;
            Console.WriteLine(result);
        }
    }
}
