using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class TekrarEdenKayitException:KutuphaneException
    {
        public TekrarEdenKayitException(string materyal) : base(materyal)
        {
        }
    }
}
