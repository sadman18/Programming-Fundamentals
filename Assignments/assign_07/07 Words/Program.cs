//07 Words

//Select words consisting only of letters in a certain file (already in CodeGrade files.zip Download files.zip) of a certain length that also contain specific characters. Read the file first, then the characters, and finally the number of characters. Print each unique word that meets the conditions.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- FileNotFound exception-- > 'file not found'
//- Any other exception --> 'crazy input'

 

//Input/Output
//input:
//ColdPlay.txt
//the
//5
//output:
//heart death there teeth those other their three earth chest white these theme neath threw theon thief 


//input:
//CardiC.txt
//az
//7
//output:
//file not found
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace _07_Words
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string input = "ColdPlay.txt";
            StreamReader file = File.OpenText(input);
            string read = file.ReadToEnd();
            file.Close();

            Console.WriteLine(read);

            string pattern = @"\b\w*[the]\w*\b";

            // Create a Regex object with the specified pattern and RegexOptions
            Regex rx = new Regex(pattern, RegexOptions.IgnoreCase);

            // Use the Matches method to find all matches in the input string
            MatchCollection matches = rx.Matches(read);

            // Display the matched substrings
            Console.WriteLine("\nMatches:");
            foreach (Match match in matches)
            {
                Console.WriteLine(match.Value);
            }

        }
    }
}
