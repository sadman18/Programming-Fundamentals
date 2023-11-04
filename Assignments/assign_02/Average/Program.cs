
using System;
using System.Diagnostics.CodeAnalysis;

class program
{
    static void Main()
    {
        double input1 = Convert.ToDouble(Console.ReadLine()); 
        double input2 = Convert.ToDouble(Console.ReadLine()); 
        double input3 = Convert.ToDouble(Console.ReadLine()); 
        double input4 = Convert.ToDouble(Console.ReadLine()); 
        double input5 = Convert.ToDouble(Console.ReadLine()); 

      
        double sum = input1 + input2 + input3 + input4 + input5;
        int average = (int)sum / 5;

        Console.WriteLine(average);




    }
}