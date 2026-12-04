using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class TekrarEdenKayitException:KutuphaneException
    {
        public TekrarEdenKayitException(string materyal) : base(materyal)
        {
        }
    }
}
