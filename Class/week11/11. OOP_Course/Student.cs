using System;
using System.Collections.Generic;
using System.Text;

namespace _11._OOP_Course
{
    public class Student : Teacher
    {
        public Courses[] courses { get; set; }

        public Student(string name , DateTime birth , Courses[] c):base(name, birth)
        {
            Console.WriteLine("Hello Students" + Name + " " + Birth);
            foreach (var item in courses)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
}
