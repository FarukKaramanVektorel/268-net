using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class RezervasyonException : KutuphaneException
    {
        public RezervasyonException(string message) : base(message)
        {
        }
    }
}
