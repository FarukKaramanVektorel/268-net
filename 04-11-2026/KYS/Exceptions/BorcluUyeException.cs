using KYS.Entity.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class BorcluUyeException : KutuphaneException
    {
        public BorcluUyeException(Uyeler uye) : base($"{uye.AdSoyad},  {uye.Borc:C2} borçlu olduğu için ödünç alım yapamaz")
        {
        }
    }
}
