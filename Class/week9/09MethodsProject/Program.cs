using System;
using System.ComponentModel;

namespace _09MethodsProject
{
    internal class Program
    {

        static void HelloWorld()
        {
            Console.WriteLine("hello world");
        }
        static void Main(string[] args)
        {
            HelloWorld();
            int number = Add(20,99);
            Console.WriteLine(number);
            Add(201, 99);

            //pass by value

            int studentGrade = 75;
            Console.WriteLine($"Student's grade Before Extra credit : {studentGrade}");

            GiveExtraCredit( ref studentGrade );
            Console.WriteLine($"Student's grade AFTER Extra credit : {studentGrade}");

            //pass by referrence 

            int[] grades = new int[1];

            grades[0] = 90;

            Console.WriteLine($"Student's grade Before Extra credit : {grades[0]}");

            GiveExtraCreditArray(grades);
            Console.WriteLine($"Student's grade AFTER Extra credit : {grades[0]}");

            //more on value types 

            int a = 6;
            int b = 8;

            Console.WriteLine($"A: {a} and B : {b}");
            SwapValue(ref a,ref b);
            Console.WriteLine($"A: {a} and B : {b}");

            //using out ==> new way

            int add;
            int mult;

            AddMult(5,10,out add,out mult);
            Console.WriteLine(add);
            Console.WriteLine(mult);


            // optional parameters


            int x;
            int y;
            int z;

            //int answer = OppAddMult(5);
            OppAddMult(5,z:4);
            OppAddMult(5);


        }

        static void OppAddMult(int x ,int y=5 , int z = 7)
        {
            int addition = x + y+z;
            Console.WriteLine(addition);


        }

        static void AddMult(int x ,int y , out int addition, out int multiplied)
        {
            addition = x + y;
            multiplied =x * y;
        }


        static void SwapValue(ref int a ,ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine(a);
            Console.WriteLine(b);
        }

        static void GiveExtraCreditArray(int[] array)
        {
            array[0] += 5;
        }

        static void GiveExtraCredit(ref int number)
        {
            number += 3;
        }

        static int Add(int num1,int num2)
        {
            int answer = num1+ num2;
            Console.WriteLine(answer);      // can show output returning a value
            return (answer);                // returns a value 
        }

       
    }
}
