using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace _10_OOP_Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Person Anthony = new Person();
            //Console.WriteLine(Anthony.Name + " " +  Anthony.Role  );

            //Person Bert = new Person("Bert", new DateTime(2001,02,25) , "Doc");
            //Console.WriteLine(Bert.Name + " " + Bert.Birth +" " + Bert.Role);

            //Person Collin = new Person("Collin", new DateTime(1991,02,25) , "Patient");
            //Console.WriteLine(Collin.Name + " " + Collin.Birth +" " + Collin.Role);

            //Person Elke = new Person("Elke", new DateTime(1980,4,23) , "Patient");
            //Console.WriteLine(Elke.Name + " " + Elke.Birth +" " + Elke.Role);

            //Person Jenny = new Person("Jenny", new DateTime(1980, 02, 25), "Doc");
            //Console.WriteLine(Jenny.Name + " " + Jenny.Birth + " " + Jenny.Role);

            //Console.WriteLine(Anthony.Name);
            //Console.WriteLine($"{Jenny.Name} : {Jenny.Role}");
            //Console.WriteLine(Collin.Role);

            //Jenny.Name = "Johanna";
            //Jenny.Role = "Patient";
            //Console.WriteLine(Jenny.Name + " "+ Jenny.Role);

            //Jenny.Print();


            Patient Anthony = new Patient("Anthony", new DateTime(1995, 07, 31), "Teacher Syndrome");
            Patient Jenny = new Patient("Jenny", new DateTime(1970, 1, 11), "Heart");
            Patient Elka = new Patient("Elka", new DateTime(1980, 04, 23), "Teacher Syndrome");
            Patient Collin = new Patient("Collin", new DateTime(1991, 01, 13), "FullStack Syndrome");
            Patient Josh = new Patient("Josh", new DateTime(2000, 01, 13), "Emergency");
            Patient John = new Person();

            //Console.WriteLine(Anthony);
            //Console.WriteLine(Jenny);
            //Console.WriteLine(Elka);
            //Console.WriteLine(Collin);
            //Console.WriteLine(Josh);
            //Console.WriteLine(John);


            List <Person> people = new List<Person>();
            people.Add(Anthony);
            people.Add(Jenny);
            people.Add(Elka);
            people.Add(Collin);
            people.Add(Josh);
            people.Add(John);

            foreach (var item in people)
            {
                Console.WriteLine(item);
            }





        }
    }
}
