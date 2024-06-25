
//07 Run - length encoding

//Run-length encoding is the replacement of repeating patterns of characters with the number of repetitions plus the character.
//For example, the string AaaabbbdddCCCCeeeeeffff can be compressed by A3a3b3d4C5e4f (we only consider alphabetical characters for this compression method)

//Make your program as bulletproof as possible and print out clear error messages, according to this list: 
//-Format exception-- > 'converting problem
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//321456a
//output:
//crazy input

//input:
//aaaaaaaaaaaaaaaaaaaaaaaaaabbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbaaaa
//output:
//26a32b4a

//using System;

//namespace _07_Run_length_encoding
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string input = Console.ReadLine();
//            string store = "";
//            int count = 1;

//            for (int i = 0; i < input.Length - 1; i++)
//            {
//                if (input[i] == input[i + 1])
//                {
//                    count++;
//                }
//                else
//                {
//                    store += $"{input[i]}{count}";
//                    count = 1;
//                }
//            }

//            // Handle the last character
//            store += $"{count}{input[input.Length - 1]}";

//            Console.WriteLine(store);


//        }
//    }
//}


using System;

namespace _07_Run_length_encoding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string input = Console.ReadLine();
                string store = "";
                int count = 1;

                for (int i = 0; i < input.Length - 1; i++)
                {
                    if (!char.IsLetter(input[i]) || !char.IsLetter(input[i + 1]))
                    {
                        throw new Exception("crazy input");
                    }

                    if (input[i] == input[i + 1])
                    {
                        count++;
                    }
                    else
                    {
                        store += $"{count}{input[i]}";
                        count = 1;
                    }
                }

                // Handle the last character
                if (!char.IsLetter(input[input.Length - 1]))
                {
                    throw new Exception("crazy input");
                }

                store += $"{count}{input[input.Length - 1]}";
                Console.WriteLine(store);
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
    }
}



