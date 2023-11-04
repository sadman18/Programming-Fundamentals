////05 Isogram

////An isogram is a word in which no letter is repeated. Examples of isograms are complainers, danger, and of course the word 'isogram' ;)
////Read in a string and check if it is an isogram.


//using System;

//namespace _05_IsoGram
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string input = Console.ReadLine(); //mischievous  //draught
//            string store = "";
//            bool iso = false;
//            foreach (char i in input)
//            {
//                if (!store.Contains(i.ToString()))
//                {
//                    store += i;

//                }

//            }
//            if (store.Length == input.Length)
//            {
//                iso = true;
//            }
//            Console.WriteLine(iso);
//        }
//    }
//}


//05 Isogram

//An isogram is a word in which no letter is repeated. Examples of isograms are complainers, danger, and of course the word 'isogram' ;)
//Read in a string and check if it is an isogram.

using System;

namespace _05_IsoGram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();  //mischievous  //draught

            bool isIsogram = true;

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = i + 1; j < input.Length; j++)
                {
                    if (input[i] == input[j])
                    {
                        isIsogram = false;
                        break; 
                    }
                }
            }

            if (isIsogram)
            {
                Console.WriteLine(isIsogram);
            }
            else
            {
                Console.WriteLine(isIsogram);
            }
        }
    }

}