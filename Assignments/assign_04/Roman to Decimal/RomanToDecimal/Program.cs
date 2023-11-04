
//04 Roman to decimal

//Read in a roman numeral n and convert it to a decimal number. (M = 1000, D = 500, C = 100, L = 50, X = 10, V = 5 and I = 1)

//Example: n = DXII-- > 500 + 10 + 1 + 1 = 512
//(tip: work with the length of a word and ElementAt() and if it fails to compile in CodeGrade, add using System.Linq at the top.)
using System;

namespace RomanToDecimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            int sum = 0;
            for (int i = 0; i < input.Length; i++)
            {
                char store = (char)input[i];
                if (char.IsLetter(store))
                {
                    switch (store)
                    {
                        case 'M':
                            sum += 1000;
                            break;
                        case 'D':
                            sum += 500;
                            break;
                        case 'C':
                            sum += 100;
                            break;
                        case 'L':
                            sum += 50;
                            break;
                        case 'X':
                            sum += 10;
                            break;
                        case 'V':
                            sum += 5;
                            break;
                        case 'I':
                            sum += 1;
                            break;
                        default:
                            Console.WriteLine("not correct");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("invalid");
                }

            }
            Console.WriteLine(sum);
            
            
        }
    }
}
