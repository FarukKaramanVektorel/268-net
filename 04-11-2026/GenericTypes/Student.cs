using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    internal class Student:IPerson
    {
        public Student(string name, int no)
        {
            Name = name;
            No = no;
        }
        public Student()
        {
           
        }

        public string Name { get; set; }
        public  int No { get; set; }

        public override string ToString()
        {
            return $"{No} - {Name}";
        }

    }
}
