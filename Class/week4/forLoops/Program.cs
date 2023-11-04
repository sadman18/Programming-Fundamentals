using System.Threading.Channels;

namespace forLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("enter a number to get it's multiplication till 10");
            //int n = int.Parse(Console.ReadLine());
            //int till = 99/n;
            //int total;
            //for (int i = 1; i <= till; i++)
            //{

            //    total = n* i;
            //    Console.WriteLine($" {n}*{i} = {total} \n");

            //}

            //Console.WriteLine("enter a number to get it's multiplication till 10");
            //int n = int.Parse(Console.ReadLine());
            //int till = 100;
            //int total;
            //for (int i = 1; i <= till; i++)
            //{
            //    if (i%3 == 0)
            //    {
            //        Console.WriteLine($"\n{i}");
            //    }
            //}

            //int length = 10;
            //for (int i = 0; i <= length; i++)
            //{
            //    for (int j = 0; j < length; j++)
            //    {
            //        Console.Write("* ");
            //    }
            //    Console.WriteLine();
            //}

            //Type:1
            //int length = int.Parse(Console.ReadLine());

            //for (int i = 1; i <= length; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write(" *");
            //    }
            //    Console.WriteLine();
            //}

            //Type: 2
            //int length = int.Parse(Console.ReadLine());
            //for (int i = 0; i < length; i++)
            //{
            //    for (int j = i; j < length; j++)
            //    {
            //        Console.Write(" *");
            //    }
            //    Console.WriteLine();
            //}

            //Type: 3
            //int length = int.Parse(Console.ReadLine());
            //for (int i = 0; i < length; i++)
            //{
            //    for (int j = length; j > i; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 0; k <= i; k++)
            //    {
            //        Console.Write("*");

            //    }
            //    Console.WriteLine();
            //}

            //teachers' solution'
            //Type: 3
            //int length = int.Parse(Console.ReadLine());
            //for (int i = 0; i < length; i++)
            //{
            //    for (int j = length; j > i; j--)
            //    {
            //        Console.Write("  ");
            //    }
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write("* ");

            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();


            //Type: 4
            //int length = int.Parse(Console.ReadLine());
            //for (int i = 0; i < length; i++)
            //{
            //    for (int j = length; j > i; j--)
            //    {
            //        Console.Write(" *");
            //    }
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write(" ");

            //    }
            //    Console.WriteLine();


            //}

            //Type 5
            //int length = int.Parse(Console.ReadLine());
            //for (int i = 0; i < length; i++)
            //{
            //    for (int j = length; j > i; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write(" *");

            //    }
            //    Console.WriteLine();
            //}


            // while loop

            //Console.WriteLine("Start! press y to continue ");
            //string input = Console.ReadLine();

            //while (input == "y")
            //{
            //    Console.WriteLine("Start! press y to continue : ");
            //    string Console.ReadLine();
            //}
            //Console.WriteLine( "your little game has ended");

            // guess game

            //Random randomGame = new Random();
            //int number = randomGame.Next(1, 5);

            //int guess = int.Parse(Console.ReadLine());
            //Console.WriteLine("guess a number?");
            //int count = 0;


            //while (count < 5)
            //{
            //    if (number == guess)
            //    {
            //        Console.WriteLine("you won");
            //        break;
            //    }
            //    else
            //    {

            //        Console.WriteLine("guess again");
            //        guess = int.Parse(Console.ReadLine());
            //        count++;
                    
            //    }
            //    Console.WriteLine($"you lose. the number was {number}");

            //}


            //Sequence 3 9 81 243 729 --> Int16.MaxValue
            //int x = Convert.ToInt32(Console.ReadLine());
            //int i = x;
            //while (i< Int16.MaxValue)
            //{
            //    Console.Write(i + " ");
            //    i *= x;

            //}
            //while (i< Int16.MaxValue)
            //{
            //    i *= x;
            //    Console.Write(i + " ");

            //}
            //Console.WriteLine();
            //Console.WriteLine(Int16.MaxValue);



            //i = x;
            //do
            //{
            //    i *= x; 
            //    Console.Write(i + " ");

            //} while (i<Int16.MaxValue);
            //Console.WriteLine(  );
            //i = x;
            //do
            //{
            //    Console.Write(i + " ");

            //    i *= x; 

            //} while (i<Int16.MaxValue);




        }
    }
}


