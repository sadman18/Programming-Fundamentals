using System;
//Find all roots of a quadratic equation. The standard form of a quadratic equation is: ax² + bx + c = 0

namespace QuadraticRoots
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            double c = double.Parse(Console.ReadLine());


            // calculating the formula 
            double formula = b * b - 4 * a * c;

            if (formula > 0)
            {
                double root1 = (-b + Math.Sqrt(formula)) / (2 * a);
                double root2 = (-b - Math.Sqrt(formula)) / (2 * a);
                Console.WriteLine($"{root1} {root2}");
            }
            else if (formula == 0)
            {
                double root = -b / (2 * a);
                Console.WriteLine(root);
            }
            else
            {
                Console.WriteLine("no real solution");
            }
        }
    }
}