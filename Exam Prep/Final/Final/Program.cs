using System;

namespace Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //int question = Convert.ToInt32(Console.ReadLine());
                //int question = 1;
                int question = 2;
                Assignment assignment = new Assignment(question);

            }
            catch (Exception)
            {
                Console.WriteLine("Crazy input");
            }
        }
    }
}
