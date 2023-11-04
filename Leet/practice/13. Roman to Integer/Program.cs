using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace _13._Roman_to_Integer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Solution solution = new Solution();

            solution.romanToInt("DMCCI");
        }

        class Solution
        {
            public int romanToInt(String s)
            {
                int sum = 0;
                for (int i = 0; i < s.Length; i++)
                {
                    char store = (char)s[i];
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
                return sum;
            }
            
            
        }
    }
}