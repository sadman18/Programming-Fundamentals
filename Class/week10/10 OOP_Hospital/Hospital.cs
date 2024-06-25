using System;
using System.Collections.Generic;
using System.Text;

namespace _10_OOP_Hospital
{
    public class Hospital
    {
        public string Name { get; set; }
        public List<Person> People { get; set; }
        public Hospital(string name)
        {
            People = new List<Person>();

        }

        public Hospital(string name, List<Person> )
        {
            People = new List<Person>();
        }

        public void AddPerson(Person person)
        {
                People.Add(person);
        }

        public List<Person> GetPatients()
        {
            List<Patient> patients = new List<Patient>();
            foreach (Person person in People) // every individual 
            {
                if (person is Patient)
                {
                    patients.Add((Person)patient);
                }
            }
        }

        public override string ToString()
        {
            string s = "Hospital" + Name + "\n";
            foreach (Person person in people)
            {
                Console.WriteLine(p);
            }
        }
    }
}
