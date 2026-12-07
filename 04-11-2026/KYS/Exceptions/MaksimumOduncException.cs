using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    public class MaksimumOduncException : KutuphaneException
    {
        public MaksimumOduncException(Uyeler uye) : base($"{uye.AdSoyad} en fazla {uye.MaksimumOduncSayisi} materyal ödünç alabilir")
        {
        }
    }
}
