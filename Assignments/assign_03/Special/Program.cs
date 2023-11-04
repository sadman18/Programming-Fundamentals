using System;
//Read in a character and check whether the character is a vowel, a consonant, a digit or a special character.
namespace inputCharTypeChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char inputChar = char.Parse(Console.ReadLine());
 
            if (char.IsLetterOrDigit(inputChar))
            {
                if (char.IsLetter(inputChar))
                {
                    inputChar = char.ToLower(inputChar); // Convert to lowercase for easier vowel check
                    if (inputChar == 'a' || inputChar == 'e' || inputChar == 'i' || inputChar == 'o' || inputChar == 'u')
                    {
                        Console.WriteLine("vowel");
                    }
                    else
                    {   
                        Console.WriteLine("consonant");
                    }
                }
                else if (char.IsDigit(inputChar))
                {
                    Console.WriteLine("digit");
                }
            }
            else
            {
                Console.WriteLine("special character");
            }
        }
    }
}
