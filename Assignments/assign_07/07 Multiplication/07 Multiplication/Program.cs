//07 Multiplication

//Matrix multiplication is a lot of math, so ideal for programming ;) You first get the dimensions of the two matrices, so you can use them to read and multiply the matrices themselves. Not familiar with matrix multiplication? Check out this websiteLinks to an external site. for some instructions.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-The number of columns in first matrix is not equal to the number of rows in the second matrix --> 'wrong dimensions'
//- Index out of range exception --> 'index out of range'
//- Format exception --> 'converting problem'
//- Overflow exception --> 'too big for this type'
//- Any other exception --> 'crazy input'


//Input/Output
//input:
//2x1 1x2
//1
//4
//7 8
//output:
//7 8
//28 32


//input:
//1x1 1x1
//four
//7
//output:
//converting problem

using System;

namespace _07_Multiplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string input  =  Console.ReadLine();
            //int num1i = int.Parse((input.Split(" ")[0]).Split("x")[0]);
            //int num1j = int.Parse((input.Split(" ")[0]).Split("x")[1]);
            //int num2i = int.Parse((input.Split(" ")[1]).Split("x")[0]);
            //int num2j = int.Parse((input.Split(" ")[1]).Split("x")[1]);

            //Console.WriteLine(num1i);
            //Console.WriteLine(num1j);
            //Console.WriteLine(num2i);
            //Console.WriteLine(num2j);

            //int[] num = new int[4];

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        num[i] = int.Parse((input.Split(" ")[i]).Split("x")[j]);
            //    }
            //}

            //int length = num.Length;
            //for (int i = 0; i < length; i++)
            //{
            //    Console.WriteLine(num[i]);
            //}

            //int[,] arr1 = new int[num1i,num1j];
            //int[,] arr2 = new int[num2i,num2j];

            //for (int i = 0; i < num1i; i++)
            //{
            //    for (int j = 0; j < num1j; j++)
            //    {
            //        arr1[i,j] = int.Parse(Console.ReadLine());
            //    }
            //} 

            //for (int i = 0; i < num2i; i++)
            //{
            //    for (int j = 0; j < num2j; j++)
            //    {
            //        arr2[i,j] = int.Parse(Console.ReadLine());
            //    }
            //}


            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    for (int i = 0; i < arr1[]; i++)
            //    {

            //    }
            //}

            string input = Console.ReadLine();
            int mat1Row = int.Parse((input.Split(" ")[0]).Split("x")[0]);//mat 1 row
            int mat1Col = int.Parse((input.Split(" ")[0]).Split("x")[1]);//mat 1 col
            int mat2Row = int.Parse((input.Split(" ")[1]).Split("x")[0]);//mat 2 row
            int mat2Col = int.Parse((input.Split(" ")[1]).Split("x")[1]);//mat 2 col

            int[,] mat1 = new int[mat1Row,mat1Col];
            int[,] mat2 = new int[mat2Row,mat2Col];

            for (int i = 0; i < mat1Row; i++)
            {
                for (int j = 0; j < mat1Col; j++)
                {
                    mat1[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            for (int i = 0; i < mat2Row; i++)
            {
                for (int j = 0; j < mat2Col; j++)
                {
                    mat2[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            int[,] output = new int[mat1Row, mat2Col];

            for (int i = 0; i < mat1Row; i++)
            {
                for (int j = 0; j < mat2Col; j++)
                {
                    for(int k = 0; k < mat1Col; k++)
                    {
                        output[i,j] += mat1[i, k] * mat2[k,j];
                    }
                }

            }

            for(int i = 0;i < mat1Row; i++)
            {
                for(int j = 0;j < mat2Col; j++)
                {
                    Console.Write(output[i,j]);
                    Console.Write(" ");
                }
                Console.WriteLine("\n");
            }

        }
    }
}
