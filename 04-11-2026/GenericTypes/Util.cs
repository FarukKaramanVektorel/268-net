using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    internal class Util
    {

        public static void print<T>(T data)
        {
            Console.WriteLine(data);
        }

        public static (int Sonuc,int Kalan) Bol(int a,int b)
        {

            return (a / b, a % b);

        }
    }
}
