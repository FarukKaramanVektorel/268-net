using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class KutuphaneException : Exception
    {
        public KutuphaneException(string message) : base(message)
        {
        }
    }
}
