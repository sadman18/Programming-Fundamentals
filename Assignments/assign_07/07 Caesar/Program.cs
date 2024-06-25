//07 Caesar

//Protect a given message by a simple cryptographic rule!

//Caesar shift is one of the most straightforward and widely known encryption techniques.
//It is a substitution cipher in which each uppercase letter is replaced by another uppercase letter
//with a fixed number of positions up or down the alphabet. For example, with a shift of -3,
//D would be replaced by A, E would become B, and so on. 

//Caesar_cipher_left_shift_of_3.svg.png

//Read in a number (how many places to shift) and a word (only consisting of alphabetical characters)
//and output the encrypted word. 

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'

//Input/Output
//input:
//2
//sugar
//output:
//UWICT

//input:
//3
//SUGAR 321
//output:
//crazy input


using System;

namespace _07_Caesar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int shift = int.Parse(Console.ReadLine());
                string input = Console.ReadLine();
                char[] charArray = input.ToCharArray();
                int upperLimit2 = 122;  // Z
                int upperLimit1 = 90;   // A
                int lowerLimit2 = 97;   // a
                int lowerLimit1 = 65;   // A

                

                for (int i = 0; i < charArray.Length; i++)  // converting inputs in char & shifting
                {
                    // Check if the character is an alphabetical character
                    if (char.IsLetter(charArray[i]))
                    {
                        // Determine the limits based on the case (upper or lower)
                        int upperLimit = char.IsUpper(charArray[i]) ? upperLimit1 : upperLimit2;
                        int lowerLimit = char.IsLower(charArray[i]) ? lowerLimit1 : lowerLimit2;

                        // Shift the character
                        charArray[i] = (char)(charArray[i] + shift);

                        // Wrap around if needed
                        if (charArray[i] > upperLimit)
                        {
                            charArray[i] = (char)(charArray[i] - 26);
                        }
                        else if (charArray[i] < lowerLimit)
                        {
                            charArray[i] = (char)(charArray[i] + 26);
                        }
                    }
                    else
                    {
                        //Console.WriteLine("crazy input");
                        throw new Exception();
                    }
                }

                string result = new string(charArray);
                Console.WriteLine(result.ToUpper());
            }
            catch (FormatException)
            {
                Console.WriteLine("converting problem");
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }

            //2nd method


            //int shift = int.Parse(Console.ReadLine());
            //string input = Console.ReadLine();
            //string res = ceaser(shift, input);
            //Console.WriteLine(res);
            //static string ceaser(int num , string text)
            //{
            //    string store = "";

            //    for (int i = 0; i < input.Length; i++)
            //    {
            //        if (char.IsLetter(input[i]))
            //        {
            //            store += (char)(input[i] + shift);

            //            Console.WriteLine(store.ToString());
            //        else
            //            {
            //                Console.WriteLine("crazy input");
            //            }
            //        }
            //    }
            //}
            
            
        }
    }
}

