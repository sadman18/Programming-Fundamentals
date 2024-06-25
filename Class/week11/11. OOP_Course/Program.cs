using System;

namespace _11._OOP_Course
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Teacher jef = new Teacher("jef" , new DateTime (2005,3,2));
            Teacher Anthony = new Teacher("Anthony", new DateTime (1995,7,2));
            Teacher Marie = new Teacher("Marie", new DateTime (1976,1,1));
            Teacher Collin = new Teacher("Collin", new DateTime (1991,4,1));
            Courses PF = new Courses("programming fundamentals" ,Anthony , "C1.15" ,
                Weekdays.Monday,, new Time(13,45));
            Courses DB = new Courses("Database" ,Collin , "C3.19" ,
                Weekdays.Friday, new Time(8,30));
            Courses SC = new Courses("scripting" ,Anthony , "T1.19" ,
                Weekdays.Monday, new Time(9,30));

            Student bert = new Student("Bert", new DateTime(2013, 2, 11), new Courses[] { PF, DB, SC });
                bert.Print();
        }
    }
}
