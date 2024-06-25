//08 Hits per year

//Read in an artist file (download files: files.zip Download files.zip, files already in CodeGrade)  and print the number of hits the artist had per year. Make your program as bulletproof as possible, otherwise, print 'crazy input'

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-FileNotFound Exception-- > 'file not found'
//- Any other exception --> 'crazy input'

//Input/Output
//input:
//ColdPlay.txt
//output:
//1998: 5 hit(s)
//1999: 6 hit(s)
//2000: 20 hit(s)
//2001: 10 hit(s)
//2002: 16 hit(s)
//2003: 4 hit(s)
//2005: 22 hit(s)
//2006: 7 hit(s)
//2008: 24 hit(s)
//2009: 4 hit(s)
//2010: 1 hit(s)
//2011: 17 hit(s)
//2012: 2 hit(s)
//2013: 1 hit(s)
//2014: 22 hit(s)
//2015: 12 hit(s)
//2016: 10 hit(s)
//2017: 7 hit(s)
//2018: 29 hit(s)
//2019: 19 hit(s)
//2020: 4 hit(s)


//input:
//Khalid.txt
//output:
//2016: 5 hit(s)
//2017: 17 hit(s)
//2018: 16 hit(s)
//2019: 19 hit(s)
//2020: 3 hit(s)

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter the artist file name: ");
            string fileName = "Khalid.txt";       //ColdPlay.txt   //Khalid.txt

            // Check if the file exists
            if (!File.Exists(fileName))
            {
                Console.WriteLine("file not found");
                return;
            }

            // Read all lines from the file
            string[] lines = File.ReadAllLines(fileName);

            // Create a dictionary to store hits per year
            var hitsPerYear = new System.Collections.Generic.Dictionary<int, int>();

            // Define the regex pattern for extracting the year from each line
            var regexPattern = @"\b(\d{4})\b";

            foreach (var line in lines)
            {
                // Match the year using regex
                Match match = Regex.Match(line, regexPattern);

                // If a match is found, update the hitsPerYear dictionary
                if (match.Success)
                {
                    int year = int.Parse(match.Groups[1].Value);

                    if (hitsPerYear.ContainsKey(year))
                    {
                        hitsPerYear[year]++;
                    }
                    else
                    {
                        hitsPerYear[year] = 1;
                    }
                }
            }

            // Print the hits per year
            foreach (var kvp in hitsPerYear)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value} hit(s)");
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("file not found");
        }
        catch (Exception)
        {
            Console.WriteLine("crazy input");
        }
    }
}
