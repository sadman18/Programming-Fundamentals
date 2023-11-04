    using System;

    namespace ATM
    {
        class Program
        {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your correct PIN: ");
            string correctPIN = Console.ReadLine();



            Console.WriteLine("Enter your PIN to withdraw: ");
            string guess = Console.ReadLine();

            int maxcount = 3;
            int count = 1;
            while (count <= maxcount)
            {
               

                if (guess != correctPIN)
                {
                    Console.WriteLine("Enter your PIN again: ");
                    guess = Console.ReadLine();

                    count++;
                }
                else
                {
                    Console.WriteLine("Succesful withdrawal");
                    break;

                }
                if (count == 3)
                {
                    Console.WriteLine("Too many attemps");
                    break;
                }


            }

        }        
        }
    }
