using System;

namespace _10_OOP_Hospital
{
    internal class Doctor : Person
    {
        public string Speciality { get; set; }

        public Doctor(string name, DateTime birth, string speciality) : base(name, birth)
        {
            Speciality = speciality;

        }

        public override string ToString()
        {
            return $"Doctor : {Name} - {Birth} - {Problem} ";
        }
    }
}
