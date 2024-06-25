using System.Threading.Channels;

namespace _11OOP_RPS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RockPaperScissors game = new RockPaperScissors();
            string answer;
            Console.WriteLine("Rock(0), Paper(1),  Scissors(2) - (S) to stop");
            while ((answer= Console.ReadLine())!="S")
            {
                game.Me = (Hand)Convert.ToInt32(answer);
                string result = game.Turn();
                Console.WriteLine(result);
            }
            Console.WriteLine($"Final Score {game}");
        }
    }
}