using System;
using System.Collections.Generic;
using System.Text;

namespace _10_OOP_Hospital
{
    internal class Nurse : Person
    {
        public string Department { get; set; }

        public Nurse(string name, DateTime birth,string department): base(name,birth)
        {
            Department = department;
        }
    }
}
