using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class MateryalOduncVerilemezException : Exception
    {
        public MateryalOduncVerilemezException()
        {
        }

        public MateryalOduncVerilemezException(string? message) : base(message)
        {
        }
    }
}
