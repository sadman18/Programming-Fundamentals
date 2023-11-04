using System;
using System.Runtime.InteropServices;
using System.Threading.Channels;

namespace _06JaggedArraySoccer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[][] team = new string[3][];
            for (int i = 0; i < team.Length; i++)
            {
                Console.WriteLine($"Enter names (split by space ) for {i+1}");
                team[i] = Console.ReadLine().Split();
                
            }

            //row1 john bob alice
            //    eve carol
            //    david

            Console.WriteLine($"Formation {team[0].Length}-{team[1].Length}-{team[2].Length}");
            //Print out every player

            foreach (var item in team)
            {
                foreach (var x in item)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
