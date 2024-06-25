using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Final
{
    internal class Assignment
    {
        public Assignment(int questionNumber)
        {
            string fileName = string.Empty;
            if (questionNumber == 1)
            {
                fileName = "Khalid.txt";
                Console.WriteLine(HitPerYear(fileName));
            }
            else if(questionNumber == 2)
            {
                fileName = "DeStilleKracht.txt";
                Console.WriteLine(LeastUsedLongestWord(fileName));
            }
        }

        private string LeastUsedLongestWord(string fileName)
        {
            string output = string.Empty;

            StreamReader streamReader = File.OpenText(fileName);
            string text = streamReader.ReadToEnd();
            streamReader.Close();

            string[] arrrr = text.Split(" ");

            //foreach (var item in arrrr)
            //{
            //    Console.WriteLine(item);
            //}
            int length = 0;
            Dictionary<string,int> keyValuePairs = new Dictionary<string,int>();
            foreach (string word in arrrr)
            {

                string cleanWord = CleanWord(word);
                if(length < cleanWord.Length) length = cleanWord.Length;

                if (keyValuePairs.ContainsKey(cleanWord))  
                {
                    keyValuePairs[cleanWord]++;  // item[word] = 4+1 ;
                }
                else
                {
                    keyValuePairs[cleanWord] = 1;
                }
            }
            int lowest = arrrr.Length;
            foreach (string word in keyValuePairs.Keys)
            {
                int value = keyValuePairs[word];

                if (word.Length == length && lowest > value)
                {
                    lowest = value;
                    output = word;
                }
            }




            return output;
        }

        private string CleanWord(string word)
        {
            string output = string.Empty;
            foreach(char c in word)
            {
                if (char.IsLetter(c)) output += c;
                else break;
            }
            return output;
        }

        private string HitPerYear(string fileName)
        {
            string output = string.Empty;

            StreamReader streamReader = File.OpenText(fileName);
            string text = streamReader.ReadToEnd();
            streamReader.Close();

            Regex regex = new Regex(@";\d{4};");
            MatchCollection matches = regex.Matches(text);

            List<int> ints = new List<int>();
            foreach (var match in matches)
            {
                ints.Add(Convert.ToInt16(match.ToString().Substring(1,4)));
            }
            ints.Sort();

            int count = 1;
            foreach (int item in ints.ToList())
            {
                ints.Remove(item);
                if(ints.Contains(item)) count++;
                else
                {
                    output += $"{item}: {count} hit(s)\n";
                    count = 1;
                }
            }
            return output;
        }
    }
}