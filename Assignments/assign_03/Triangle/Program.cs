using System;
//Read in three sides of a triangle and print out whether the triangle is equilateral (all equal sides), 
//isosceles(equal legs, so only 2 equal sides) or scalene(no equal sides).Sides can only be positive... otherwise, it's just 'crazy input'
namespace Triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double side1 = double.Parse(Console.ReadLine());
            double side2 = double.Parse(Console.ReadLine());
            double side3 = double.Parse(Console.ReadLine());
           

            // Check if the inputs are positive
            if (side1 <= 0 || side2 <= 0 || side3 <= 0)
            {
                Console.WriteLine("crazy input");
                return;
            }

            // Check the type of triangle
            if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("equilateral");
            }
            else if (side1 == side2 || side2 == side3 || side1 == side3)
            {
                Console.WriteLine("isosceles");
            }
            else
            {
                Console.WriteLine("scalene");
            }
        }
    }
}
