using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class MateryalOduncteException: KutuphaneException
    {
        public MateryalOduncteException(Materyal materyal) : base($"Materyal ödünçte: {materyal.MateryalTuru} sadece kütüphanede kullanılabilir")
        {
        }
    }
}
