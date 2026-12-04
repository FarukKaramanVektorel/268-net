using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Classes
{
    internal class OgretmenUye: Uyeler
    {
        public OgretmenUye(string adSoyad, string email) : base(adSoyad, email)
        {
        }
        public override int MaksimumOduncSayisi => 10;
        public override string UyelikTuru => "Ogretmen";

        
    }
}
