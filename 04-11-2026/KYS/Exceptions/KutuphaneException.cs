using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class KutuphaneException : Exception
    {
        public KutuphaneException(string message) : base(message)
        {
        }
    }
}
