using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace GenericTypes
{
    internal class Bag<T> where T :IPerson
    {
        public T[] arr = new T[0];


        public void add(T t)
        {
            birArttir();
            arr[arr.Length - 1] = t;
            Console.WriteLine($"{t} diziye {size()-1}. indexe eklendi");
        }

        private void birArttir()
        {
            Array.Resize(ref arr, arr.Length + 1);
        }
        private void birAzalt()
        {
            Array.Resize(ref arr, arr.Length - 1);
        }
        public int size()
        {
            return arr.Length;
        }
        public bool remove(T t)
        {
            bool durum = of(t, out int index);
            remove(index);
            return durum;
        }

        public bool remove(int index)
        {
            if (index >= arr.Length)
            {
                return false;
            }
            // arr 5 4 2
            Console.WriteLine($"{arr[index]} diziden silindi");
            for (int i = index; i < arr.Length-1; i++)
            {
                arr[i] = arr[i + 1];
            }
            birAzalt();
          
            return true;

        }
        public void list()
        {
            foreach (T t in arr)
            {
                Console.WriteLine(t);
            }
        }
        public bool of(T t, out int index)
        {
            index = Array.IndexOf(arr, t);

            return index > -1 ? true : false;
        }

    }
}
