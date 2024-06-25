using System;
using System.Collections.Generic;
using System.Text;

namespace _11._OOP_Course
{
    public class Teacher
    {
        public string Name { get; set; }
        public DateTime Birth { get; set; }

        public Teacher(string name,DateTime birth)
        {
            Name = name;
            Birth = birth;
        }

        public virtual void Print()
        {
            Console.WriteLine("Hello Teacher" + Name + " " + Birth);

        }

    }
}
