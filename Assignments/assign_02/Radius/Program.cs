using System;
//Read in the area of a circle, and calculate the radius using this formula r = √(A / π). Round the radius to 2 digits.
namespace Radius
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string areaCir = Console.ReadLine();
            const double PI = 3.1415;

            if (double.TryParse(areaCir, out double a))
            {
                double radius = Math.Sqrt(a/PI);
                
                Console.WriteLine($"{radius:F2}");
            }



            
        }
    }
}
