////08 Sort

////Read a list of personal names (<first name> <last name>) and sort them by the last name!

////Make your program as bulletproof as possible, otherwise, print 'crazy input'
////- Format exception --> 'converting problem'
////- Any other exception --> 'crazy input'


////Input/Output
////input:
////Evy-Rose Lasting, Anne Thurium, Cherry Blossom, Glad Oli, Ginger Plant
////output:
////Cherry Blossom
////Evy-Rose Lasting
////Glad Oli
////Ginger Plant
////Anne Thurium

////input:
////Sly Meebuggah, Saul Goodmate, Faye Clether, Sarah Moanees, Ty Ayelloribbin, Hugo First, Olive Tree, Fran Gio Pani, John Quil
////output:
////Ty Ayelloribbin
////Faye Clether
////Hugo First
////Fran Gio Pani
////Saul Goodmate
////Sly Meebuggah
////Sarah Moanees
////John Quil
////Olive Tree

//using System;

//namespace _08_Sort
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string input = Console.ReadLine();         //Evy-Rose Lasting, Anne Thurium, Cherry Blossom, Glad Oli, Ginger Plant
//            string[] strings = input.Split(", ");

//            //Sly Meebuggah, Saul Goodmate, Faye Clether, Sarah Moanees, Ty Ayelloribbin, Hugo First, Olive Tree, Fran Gio Pani, John Quil


//            string[] names = new string[input.Split(", ").Length];

//            int j = 0;
//            for (int i = 0; i < input.Split(", ").Length; i++)
//            {
//                names[i] += strings[i].Split(" ")[j + 1] + " " + strings[i].Split(" ")[j];

//            }

//            foreach (var item in names)
//            {
//                Console.WriteLine(item);
//            }
//            Array.Sort(names);
//            string[] finalNames = new string[names.Length];
//            for (int i = 0; i < input.Split(", ").Length; i++)
//            {
//                finalNames[i] += names[i].Split(" ")[j + 1] + " " + names[i].Split(" ")[j];

//            }
//foreach (string s in finalNames)
//{
//    Console.WriteLine(s);
//}

//        }
//    }
//}


using System;

namespace _08_Sort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("crazy input");
                    return;
                }
                

                string[] names = input.Split(", ");
               string [] firstName = new string[names.Length];
               string [] lastName = new string[names.Length];

                string[] storage = new string[2];

                for (int i = 0; i < 2; i++)
                {
                    storage[i] = names.ToString().Split(" ")[i];
                    for (int j = 0; j < names.Length; j++)
                    {
                        firstName[j] = storage[j];
                    }
                }


                Console.WriteLine(firstName);
                Console.WriteLine(lastName);

                string sep = "-_";
                if (sep.Contains(input))
                {
                    throw new FormatException();
                }

                SortByLastName(names);

                //string[] sortedNames = SortByLastName(names);

                //foreach (var item in sortedNames)
                //{
                //    Console.WriteLine(item);
                //}
            }
            catch (FormatException)
            {
                Console.WriteLine("converting problem");
            }
            catch (Exception)
            {
                Console.WriteLine("crazy input");
            }
        }

        static void SortByLastName(string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                string[] fullName = names[i].Split(new char[] { ' ' }, 2);
                if (fullName.Length != 2)
                {
                    throw new FormatException();
                }

                
                names[i] = fullName[1] + " " + fullName[0];
            }

            Array.Sort(names);

            string[] temp = new string[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                //string temp = "";
                //string[] fullName = names[i].Split(new char[] { ' ' }, 2);
                //names[i] = fullName[1] + " " + fullName[0];
               
                
                string LastName = names[i].Split(" ")[0];
                string firstName = names[i].Split(" ")[1];
                temp[i] = firstName + LastName;
            }
            foreach (var item in temp)
            {
                Console.WriteLine(item);
            }
        }
    }
}
