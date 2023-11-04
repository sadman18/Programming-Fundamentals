////Read in three numbers and print them out in descending order


using System;

class Program
{
    static void Main()
    {
        double input1 = double.Parse(Console.ReadLine());

        double input2 = double.Parse(Console.ReadLine());

        double input3 = double.Parse(Console.ReadLine());


        // Sort the numbers in descending order
        string result = SortNumbersDesc(input1, input2, input3);

        Console.WriteLine(result);
    }


    //function
    static string SortNumbersDesc(double num1, double num2, double num3)
    {
        double max;
        double mid;
        double min;
        if (num1 > num2 && num1 > num3)
        {
            max = num1;
                if (num2>num3)
                {
                    mid = num2;
                    min = num3;

                }
                else
                {
                    mid = num3;
                    min = num2;
                }
            
        }
        else if (num2 > num1 && num2 > num3)
        {
            max = num2;
            if (num1 > num3)
            {
                mid = num1;
                min = num3;

            }
            else
            {
                mid = num3;
                min = num1;

            }

        }
        else
        {
            max = num3;
            if (num2 > num1)
            {
                mid = num2;
                min = num1;
            }
            else
            {
                mid = num1;
                min = num2;

            }

        }
        return $"{max} {mid} {min}";
    }
}
