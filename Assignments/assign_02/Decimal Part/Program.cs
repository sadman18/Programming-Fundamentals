using System;

class Program
{
    static void Main()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        string input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal number))
        {
            decimal decimalPart = number % 1;
            decimal roundedDecimalPart = Math.Round(decimalPart, 6);

            Console.WriteLine($"Decimal part = {roundedDecimalPart:F6}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid decimal number.");
        }
    }
}
