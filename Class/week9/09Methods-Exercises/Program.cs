using System;
using System.ComponentModel.DataAnnotations;

namespace _09Methods_Exercises
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string exercise = Console.ReadLine();

            switch (exercise)
            {
                case "1":
                    //multiplication table => 0* ..... = ... /1 * .... = ..... 

                    int num = int.Parse(Console.ReadLine());
                    int length = int.Parse(Console.ReadLine());
                    multiplication(num,length);
                    break;
                case "2":

                    // squares and cubes 

                    num = int.Parse(Console.ReadLine());
                    length = int.Parse(Console.ReadLine());
                    squares(num,length);
                    cubes(num,length);
                    break;
                    case "3":
                    num = int.Parse(Console.ReadLine());
                    break;
                    //case default:
                    //    break;


            }


            //case 2
            static void squares(int num , int length)
            {
                double sq = 1;

                for (int i = 0; i < length; i++)
                {
                     sq = Math.Pow(num, 2);
                    Console.WriteLine("{0} square = {1}", num, sq);

                }
                Console.WriteLine("squares");
            } 
            static void cubes(int num, int length)
            {
                double cu = 1;
                for (int i = 0; i < length; i++)
                {
                     cu= num*num*num;
                    Console.WriteLine("{0} cube = {1}", num, cu);
                }
                Console.WriteLine("cubes");
            } 


            //case 1
            static void multiplication(int num ,int length )
            {
                
                for (int i = 0; i <= length; i++)
                {
                    int answer = i*num;

                    Console.WriteLine("{0,1}*{1} = {2}" , i,num , answer);
                }
                Console.WriteLine();
            }

            //case 3

            static void ArrayConvertAndSUm(string N)
            {
                string[] s= N.Split(' ');
                int[] R= new int [s.Length];
                for (int i = 0; i < s.Length; i++)
                {
                    R[i] = int.Parse(s[i]);
                }


            }

            static int[] converter(string s,char c)
            {

            }



        }
    }
}