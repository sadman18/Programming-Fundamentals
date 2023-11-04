using System;
//Read in the person's weight in kilograms (kg) and their height in metres (m). Calculate the person's BMI and round it to 2 digits.
//Use the following formula: BMI = kg / m²
namespace BMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double bmi;
            double weight = double.Parse(Console.ReadLine());
            double height = double.Parse(Console.ReadLine());
            bmi = weight / (height*height);

            Console.WriteLine($"{bmi:f2}");
        }
    }
}
