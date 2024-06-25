using System;
using System.IO.Pipes;
using System.Threading.Channels;

namespace _10_RevisionMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            PrintThisOut();
            int a = 7; int b = 10;
            int sum = count(a,b);
            Console.WriteLine(sum);
            Console.WriteLine(count(8, 12));

            (int m, int c) = CountAndMultiply(a,b);
            Console.WriteLine(m);
            Console.WriteLine(c);

            Plus(ref a,ref b , out int sub);
            Console.WriteLine(sub);

            int[] ARRAY = { 5, 7, 3, 9, 2, 1 };
            PlusSix(ARRAY);
            for (int i = 0; i < ARRAY.Length; i++)
            {
                Console.Write(ARRAY[i] + " ");
            }
            Console.WriteLine();
            CountTemp(30);
        }

        
        static (int,int) CountAndMultiply(int a,int b)
        {
            int multiply = a * b;
            int count = a + b;
            return (multiply,count);
        }
        static void PrintThisOut()
        {
            Console.WriteLine("print this out now");
        }
        static int count(int a,int b)
        {
            int add = a + b;
            return (add);
        }


        // refference is for updated values
        static void Plus(ref int a,ref int b , out int sub)
        {
            a += 5; b+= 7;
            sub = a - b;
            
        } 
        static void PlusSix(int[]a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i] += 6;
            }
        }

        //static void Minus(int a, int b, out int subtracted)
        //{
        //    a += 5; b+= 7;
            
        //}
        
        static void CountTemp(int a, int b = 4)
        {
            int ans = a + b;
            Console.WriteLine(ans);
        }
        
   

        



    }
}
