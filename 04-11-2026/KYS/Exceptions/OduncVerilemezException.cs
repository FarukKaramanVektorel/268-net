using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class OduncVerilemezException : KutuphaneException
    {
        public OduncVerilemezException(Materyal materyal) : base($"Ödünç verilemez: {materyal}")
        {
        }
    }
}
