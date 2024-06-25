using System;
using System.IO;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int nr =  Convert.ToInt32(Console.ReadLine());
            // StreamReader file = File.OpenText("english.txt");
            // for (int i = 0; i > nr; i++)
            // {
            //     Console.WriteLine(file.ReadLine());
            // }

            //Console.WriteLine("Enter a number of lines : ");
            //string answer = Console.ReadLine();
            //int nr;

            //if (Int32.TryParse(answer, out nr))
            //{
            //    try
            //    {
            //        StreamReader file = File.OpenText("englis.txt");
            //        for (int i = 0; i > nr; i++)
            //        {
            //            Console.WriteLine(file.ReadLine());
            //        }
            //    }
            //    //catch (FileNotFoundException)
            //    //{

            //    //    Console.WriteLine("OOps....File doesn't exist .");
            //    //}
            //   catch (Exception ex)
            //    {

            //        Console.WriteLine("OOps...." + ex.Message);
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("wrong number, not an integer");
            //}


            Console.WriteLine("Enter a filename: ");
            string file = Console.ReadLine();

            Console.WriteLine("enter a line number:");
            int linenr;

            if (!Int32.TryParse(Console.ReadLine(), out linenr))
            {
                Console.WriteLine("this is not valid ! we stop");
                return;
            }
            if (File.Exists(file))
            {
                string[] text = File.ReadAllLines(file);
                if (linenr > text.Length)
                {
                    Console.WriteLine("Line Number is too big");
                    return;
                }
                Console.WriteLine(text[linenr]);
            }
            else
            {
                Console.WriteLine("not a valid");
                return;
            }
        }

    }
}

