using System;
using System.Collections.Generic;
using System.Text;

namespace Collections
{
    internal class Util
    {
        public static string TextAl(string message)
        {
            Console.WriteLine(message);
            return Console.ReadLine()??"";
        }

        public static int IntAl(string message)
        {
            Console.WriteLine(message);
            int.TryParse(Console.ReadLine(), out int result);
            return result;
        }
    }
}
