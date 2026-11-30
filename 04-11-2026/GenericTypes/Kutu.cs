using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    //T Type, K Key, V Value
    internal class Kutu<T>
    {
        public T[] arr = new T[0];

        public void add(T type)
        {
            Array.Resize(ref arr, arr.Length + 1);
            arr[arr.Length - 1] = type; 
        }
    }
}
