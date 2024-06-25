using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace _10_OOP_Hospital
{
    public class Person
    {

        public string Name { get; set; }
        public DateTime Birth {  get; set; }

        public Person()
        {
            Name = "John Doe";
            Birth = new DateTime(2000,01,24);
             
        }
        public Person(string name,DateTime birth  )
        {
            Name = name;
            Birth = birth;
             
        }
        
        public void Print()
        {
            Console.WriteLine($"{Name} : {Birth} ");
        }

        //public override string To.String()
        //{

        //}

    }
}
