using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    internal class Box
    {
        public object[] esyalar = new object[0];
        
        public void add(object obj)
        {
            Array.Resize(ref esyalar, esyalar.Length+1);
            esyalar[esyalar.Length-1]= obj;
        }
    }
}
