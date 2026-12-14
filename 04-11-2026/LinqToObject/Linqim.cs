using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace LinqToObject
{
    internal static class Linqim
    {
        public static IEnumerable<T>  Filtrele<T>(this IEnumerable<T> kaynak,Func<T,bool> kosul)
        {
            foreach (T t in kaynak) { 
            if(kosul(t))
                    yield return t;
            }
        }
    }
}
