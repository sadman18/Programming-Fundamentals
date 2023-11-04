using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace _05RapunzelPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Version 1
            //string file = "Rapunzel.txt";
            ////StreamReader sr = File.OpenText(file);
            ////string text = sr.ReadToEnd();
            ////sr.Close();

            ////Version 2
            //string text = File.ReadAllText(file);

            //// count characters
            //Console.WriteLine($"# chars : {text.Replace(" ","").Length}");
            
            ////count lines
            //Console.WriteLine($"# lines : {File.ReadAllLines(file).Length}");


            //StreamReader sr = File.OpenText(file);
            //int lines = 0;

            //while (!sr.EndOfStream)
            //{
            //    sr.ReadLine();
            //    lines++;
            //}
            //sr.Close();
            //Console.WriteLine($"#lines : " + lines);


            ////// count letters like A's and a's

            //int countA = 0;
            //int counta = 0;

            //sr = File.OpenText(file);
            //while (!sr.EndOfStream)
            //{
            //    char C = (char)sr.Read();
            //    if (char.IsLower(C))
            //    {
            //        if (C == 'a')
            //        {
            //            counta++;
            //        }
            //    }

            //        if (char.IsUpper(C))
            //    {
            //        if (C == 'A')
            //        {
            //            countA++;
            //        }
            //    }

            //}
            //Console.WriteLine($"a : {counta}");
            //Console.WriteLine($"A : {countA}");

            // taking all a's & A's into account
            //counta = 0;
            //for (int i = 0; i < text.Length; i++)
            //{
            //    if (text[i] == 65 || text[i] == 97)
            //    {
            //        counta++;
            //    }
            //}
            //Console.WriteLine(counta);

            //count words

            //int words = 0;
            //foreach (char c in text)
            //{
            //    if (c == ' ')
            //    {
            //        words++;
            //    }
            //}
            //Console.WriteLine($"#words : {words}");


            ////count rapunzel


            //string word = "";
            //int counter = 0;
            //foreach (char c in text.ToLower())
            //{
            //    if ("qwertyuiopasdfghjklzxcvbnm".Contains(c))
            //    {
            //        word += c;
            //    }
            //    else
            //    {
            //        if (word == "rapunzel")
            //        {
            //            counter++;
            //        }
            //        word = "";
            //    }
            //}
            //Console.WriteLine("counter : " + counter);

            // using regex 

            //Regex rx = new Regex("rapunzel", RegexOptions.IgnoreCase);
            //Regex rx = new Regex("(r|R)apunzel|RAPUNZEL");
            //MatchCollection matches = rx.Matches(text);
            //Console.WriteLine($"#rapunzels : {matches.Count}");

            //checked words using Regex
            //Regex rx = new Regex(@"\w+");
            //MatchCollection match = rx.Matches(text);
            //Console.WriteLine($"words : {match.Count}");

            //string find = "rapunzel";
            //rx = new Regex(find, RegexOptions.IgnoreCase);
            //Console.WriteLine(rx.Replace(text,"Anthony"));


            string file = "Rapunzel.txt";
            StreamReader sr = File.OpenText(file);
            string text = File.ReadAllText(file);
            sr.Close();


            //count rapunzel


            string word = "";
            int counter = 0; string store = "";
            foreach (char c in text.ToLower())
            {
                
                if ("qwertyuiopasdfghjklzxcvbnm".Contains(c))
                {
                    store += c.ToString();
                    
                }
               
                    if (store.ToLower() == "rapunzel")
                    {
                    word += word;
                        counter++;
                    }
                
                

            }
            //Console.WriteLine("counter : " + counter);
            Console.WriteLine("word : " + word + "\n" + counter  );
            Console.WriteLine("word : "+ "\n" + store.Count());



        }
    }
}
