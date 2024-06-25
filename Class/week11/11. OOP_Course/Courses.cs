using System.Threading;

namespace _11._OOP_Course
{
    public class Courses
    {
        //properties
        public string Name { get; set; }

        public Teacher Lector { get; set; }

        public string Room { get; set; }

        public int Hours { get; set; }
        public Weekdays Weekday { get; set; }
        public Time StartHour { get; set; }

        //constructor
        public Courses(string name, Teacher t, string room, int hours, Weekdays w, Time D)
        {
            Name = name; Lector = t; Room = room; Hours = hours; Weekday = w;
            StartHour = D;
        }

        //override is for printing in string format
        public override string ToString()
        {
            string s = "";
            s += "Course: " + Name;
            s += "\n*" + Lector.Name;
            s += "\n*" + Room;
            s += "\n*" + Weekday;
            Time EndHour = new Time(StartHour, Hours);
            s += "\n*" + StartHour.ToString() + "==>" + EndHour.ToString();
            s += "\n*";

            return s;

        }
    }


    //another method
    public enum Weekdays
    {
        Monday = 0, Tuesday = 1, Wednesday = 2, Thursday = 3, Friday = 4, Saturday = 5, Sunday = 6
    }
}
