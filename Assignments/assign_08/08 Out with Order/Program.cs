
//08 Out with odd

//Write a program to remove from a sequence all the integers, which appear an odd number of times.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input
//4 2 2 5 2 3 2 3 1 5 2 6 6 6
//output
//5 3 3 5

//input
//3 5 1 7 6 6 2 1 3 5 3 1 3
//output
//3 5 6 6 3 5 3 3

using System;

class Program
{
    static void Main()
    {
        try
        {
            string input = Console.ReadLine();
            string[] numberStrings = input.Split(' ');

            //converter string to int
            int[] numbers = new int[numberStrings.Length];
            int count = 0;
            for (int i = 0; i < numberStrings.Length; i++)
            {
                
                if (int.TryParse(numberStrings[i], out int parsedNumber))
                {
                    numbers[count] = parsedNumber;
                    count++;
                }
                else
                {
                    throw new FormatException();
                }
            }

            //int[] numbers = Array.ConvertAll(numberStrings, int.Parse);
            var result = RemoveOddOccurrences(numbers);

            Console.WriteLine($"{result} ");
        }
        catch (FormatException)
        {
            Console.WriteLine("converting problem");
        }
        catch (OverflowException)
        {
            Console.WriteLine("too big for this type");
        }
        catch (Exception)
        {
            Console.WriteLine("crazy input");
        }
    }

    static string RemoveOddOccurrences(int[] numbers)
    {
        string result = "";

        foreach (int number in numbers)
        {

            //    int count = numbers.Count(n => n == number);  //=> lamda {shortcut}

            int count = 0;
            foreach (int n in numbers)
            {
                if (n == number)
                {
                    count++;
                }
            }

            

            if (count % 2 == 0)
            {
                result += number + " ";
            }
        }

        return result.Trim();
    }

}



//static IEnumerable<int> RemoveOddOccurrences(int[] numbers)
//{
//    Dictionary<int, int> occurrences = new Dictionary<int, int>();

//    // Count occurrences of each number
//    foreach (int number in numbers)
//    {
//        if (occurrences.ContainsKey(number))
//        {
//            occurrences[number]++;
//        }
//        else
//        {
//            occurrences[number] = 1;
//        }
//    }

//    // Filter numbers with even occurrences
//    return numbers.Where(number => occurrences[number] % 2 == 0);
//}
