using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Channels;

namespace _08ListDataBaseExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string DO = Console.ReadLine();

            List<string> name = new List<string>();      //{ "sadman" , "asif" , "argho"};
            List<int> age = new List<int>();                 // {30, 22, 21 };
            List<DateTime> birth = new List<DateTime>();    //  ("1993" , "2003" , "2001");


            int index = 1;

            //string command = Console.ReadLine().ToUpper();

            while (DO != "END")
            {
                if (DO == "ADD")
                {
                    Console.Write("Name : " ); name.Add(Console.ReadLine());
                    Console.Write("Age : " ); age.Add(Convert.ToInt32(Console.ReadLine()));
                    Console.Write("Birthday : " ); birth.Add(Convert.ToDateTime(Console.ReadLine()));
                    Console.Write($"the student number is : {index} \n\n" ); 
                    index++;
                    DO =Console.ReadLine();
                }

                else if (DO == "ADJUST")
                {
                    Console.Write($"what's the student number is?"); int number = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Name : "); name[number-1] = (Console.ReadLine());
                    Console.Write("Age : "); age[number - 1] = (Convert.ToInt32(Console.ReadLine()));
                    Console.Write("Birthday : "); birth[number - 1] = (Convert.ToDateTime(Console.ReadLine()));
                    Console.Write($"the student number is : {index} \n\n");
                    Console.WriteLine();
                    DO = Console.ReadLine();
                }
                else if (DO = "DELETE")
                {
                    Console.Write($"what's the student number is?"); int number = Convert.ToInt32(Console.ReadLine());

                    name.RemoveAt(number-1);
                    age.RemoveAt(number-1);
                    name.RemoveAt(number-1);
                    Console.Write($"the student number is : {index} \n\n");
                    Console.WriteLine();
                    DO = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("you pressed wrong command");
                    break;
                }


            }
            Console.WriteLine("Session ENded. THere are our students : \n");

            for (int i = 0; i < name.Count; i++)
            {
                Console.WriteLine(name[i] + "\t" + age[i] + "\t" + birth[i]);
                Console.WriteLine();
            }


        }
    }
}
