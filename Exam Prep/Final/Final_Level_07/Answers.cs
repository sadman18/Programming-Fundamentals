using System;
using System.IO;
using System.Threading.Channels;

namespace Final_Level_07
{
    internal class Answers
    {
        public void Q1(string input)
        {

            double miles = double.Parse(input);
            double km = miles * 1.609344;

            if (miles < 0)
            {
                Console.WriteLine("Error: 'crazy input' - The amount of miles cannot be negative.");
            }
            else
            {
                Console.WriteLine($"{km:F2} KM");
            }


        }
        //public void Q2(string input, string word)
        //{
        //    StreamReader sr = File.OpenText(input);
        //    string read = sr.ReadToEnd();
        //    sr.Close();

        //    string cleanedText = "";
        //    string separator = ";()'";
        //    foreach (char c in read)
        //    {
        //        if (!char.IsPunctuation(c) || !separator.Contains(c))
        //        {
        //            cleanedText += c;
        //        }
        //    }

        //    string[] words = cleanedText.Split(" ");
        //    string store = "";

        //    foreach (var item in words)
        //    {
        //        if (item.Length == 5 && word.Contains(item) && !store.Contains(item))
        //        {
        //            store += item + " ";
        //        }
        //    }

        //    Console.WriteLine(store.Trim());
        //}

        public void Q2(string input, string word)
        {
            StreamReader sr = File.OpenText(input);
            string read = sr.ReadToEnd();
            sr.Close();


            //string cleanedText = "";
            string separator = ";()'";
            foreach (char c in read)
            {
                if (char.IsPunctuation(c) || separator.Contains(c))
                {
                    read = read.Replace(c.ToString(), " ");
                }
            }

            string store = "";

            foreach (var item in read.Split(" "))
            {
                if (item.Length == 5 && !store.Contains(item))
                {

                    bool hasWord = false;
                    foreach (char c in word)
                    {
                        if (item.Contains(c))
                        {
                            hasWord = true;
                        }
                        else
                        {
                            hasWord = false;
                            break;
                        }
                    }
                    if (hasWord) store += item.ToLower() + " ";
                }
            }
            Console.WriteLine(store.Trim());
        }

        public void Q3(string input, int start, int end)
        {
            string[] words = input.Split(" ");
            int[] numbers = new int[words.Length];
            int sum = 0;
            numbers = Array.ConvertAll(words, int.Parse);

            for (int i = start - 1; i < end; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine(sum);


        }
        public void Q4(double num1, char oper, double num2)
        {
            try
            {
                double Result = 0;
                switch (oper)
                {
                    case '+':
                        Result = num1 + num2;
                        break;
                    case '-':
                        if (num1 > num2)
                        {
                            Result = num1 - num2;
                        }
                        else
                        {
                            Result = num2 - num1;
                        }
                        break;
                    case '*':
                        Result = num1 * num2;
                        break;
                    case '/':
                        if (num1 > num2)
                        {
                            Result = num1 / num2;
                        }
                        else
                        {
                            Result = num2 / num1;
                        }

                        break;
                }
                Console.WriteLine(Result);
            }
            catch (FormatException)
            {
                // 'converting problem'
                Console.WriteLine("Error: Converting problem. Please check the input format.");
            }
            catch (DivideByZeroException)
            {
                // 'cannot divide by zero'
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (Exception)
            {
                // 'crazy input'
                Console.WriteLine("Error: Crazy input. An unexpected error occurred.");
            }
        }

    
    public string Q5(string input)
    {
        return input;
    }
    public void Q6(int value, string input)
    {
            foreach (char c in input.ToLower())
            {
                for (int i = 0; i < value; i++)
                {
                    if (char.IsLetter(c))
                    {

                    }
                    else
                    {

                    }
                }
                
            }
    }


}
}