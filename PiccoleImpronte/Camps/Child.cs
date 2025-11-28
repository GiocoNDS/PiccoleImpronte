using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiccoleImpronteCentri
{
    public class Child
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string SiblingOf { get; set; } // Nome completo del fratello/sorella, se presente

        public Child(string firstName, string lastName, int age, int weeks, string siblingOf = null)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            SiblingOf = siblingOf;
        }

        public string FullName => $"{FirstName} {LastName}";
    }
}
