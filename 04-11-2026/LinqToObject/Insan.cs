using System;
using System.Collections.Generic;
using System.Text;

namespace LinqToObject
{
    internal class Insan
    {
        public Insan(int siraNo, string name, string lastName, char cinsiyet, int yas)
        {
            SiraNo = siraNo;
            Name = name;
            LastName = lastName;
            Cinsiyet = cinsiyet;
            Yas = yas;
        }
        public int Yas { get; set; }
        public int SiraNo { get; set; }
        public string  Name { get; set; }

        public string LastName { get; set; }
        public char Cinsiyet { get; set; }

        public override string ToString()
        {
            return $"{SiraNo} - {Name} {LastName} {Cinsiyet}";
        }
    }
}
