using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace FileHandling

{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Revision Loop

            //Type 1

            //int n = int.Parse(Console.ReadLine());
            //for (int i = 0; i< n; i++)
            //{
            //    for (int j = 0; j < n-1; j++)
            //    {
            //        Console.Write("+");
            //    }
            //    Console.WriteLine();

            //}

            //Console.WriteLine();


            ////Type 2
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write("x");
            //    }
            //    Console.WriteLine();
            //}


            ////Type 3

            //for (int i = 0; i < n; i++)
            //{
            //    for (int l = 0; l <= i*2; l++)
            //    {
            //        Console.Write("0");
            //    }
            //    for (int j = n-1; j > i; j--)
            //    {
            //        Console.Write("~");
            //    }
                
                //for (int k = 0; k <= i; k++)
                //{
                //    Console.Write("~");
                //}
                

            //    Console.WriteLine();

            //}

            //###################################
            //File Handling

            //
            //StreamWriter sr = File.CreateText("file.txt");
            //sr.WriteLine("this is a file text");
            //sr.Write("hello");
            //sr.Write(" this is sadman");
            //sr.Close();

            //// make a file in different location. but make sure the file exists in C:\
            //sr = File.CreateText(@"C:\Test\file.txt");
            //sr.WriteLine("text file in a different direction");
            //sr.Close();

            //string desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //string path = Path.Combine(desktopFolder, "file.txt");
            //sr = File.CreateText(path);

            //sr.WriteLine("hello");
            //sr.Close();


            //if (File.Exists(path))
            //{
            //    sr = File.AppendText(path);
            //    sr.WriteLine("testing more texts");
            //    sr.WriteLine("testing more texts MOOORee");
            //}

            //if (File.Exists(@"C:\Test\file.txt"))
            //{
            //    sr = File.AppendText(@"C:\Test\file.txt");
            //    sr.WriteLine("hello");
            //    sr.Close(); 
            //}

            ////# deleting folder

            //string musicFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            //string pathOfMusic = Path.Combine(musicFolder, "weirdfile.txt");
            //sr = File.CreateText($"{pathOfMusic}");
            //sr.Close();


            //if (File.Exists(pathOfMusic))
            //{
            //    File.Delete(pathOfMusic);
            //}








        }
    }
}