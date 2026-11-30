using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    internal class Kitap
    {
        public void oku()
        {
            Console.WriteLine("Zarar gelmez okuyandan yazandan...");
        }

        public override string ToString()
        {
            return "Kitap";
        }
    }
}
