using System;
namespace _03_Case
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                char inputChar = char.Parse(Console.ReadLine());
                if (char.IsLower(inputChar))
                {
                    Console.WriteLine("lowercase");
                }
                else if (char.IsUpper(inputChar))
                {
                    Console.WriteLine("uppercase");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }



        }
    }
}

