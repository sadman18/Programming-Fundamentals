using System;

namespace _05_Word_Nest
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            string word = Console.ReadLine();    // "dance"   //jump  
            string nest = Console.ReadLine();   // "ddandancddadancenceanceeceance";  
            int count = 0;

            for (int i = 0; i < (nest.Length / word.Length) - 1; i++)
            {
                nest.Replace(word, "");
                count++;
            }

            Console.WriteLine(count);

        }
    }
    

}
