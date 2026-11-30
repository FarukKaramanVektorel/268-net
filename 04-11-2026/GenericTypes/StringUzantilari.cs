using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTypes
{
    internal static class StringUzantilari
    {
        public static bool Palindrom(this string s)
        {
            string metin = s.Trim();
            char[] tersMetin = metin.ToCharArray();
            Array.Reverse(tersMetin);
            return metin ==new string(tersMetin);
        }
        public static string FirstCharUpper(this string s)
        {
            string metin = s.Trim();
            return char.ToUpper(metin[0])+metin.Substring(1).ToLower();
        }
    }
}
