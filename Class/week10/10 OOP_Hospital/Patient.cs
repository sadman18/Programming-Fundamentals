using System;
using System.Collections.Generic;
using System.Text;

namespace _10_OOP_Hospital
{
    internal class Patient : Person
    {
        public string Problem { get; set; }
        public string Treatment { get; set; }

        public Patient(string name,DateTime birth , string problem): base(name,birth)
        {
            Problem = problem;
            Treatment = "None";
        }

        public override string ToString()
        {
            return $"Patient : {Name} - {Birth} - {Problem}";
        }
    }
}
