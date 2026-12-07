using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class RezervasyonException : KutuphaneException
    {
        public RezervasyonException(string message) : base(message)
        {
        }
    }
}
