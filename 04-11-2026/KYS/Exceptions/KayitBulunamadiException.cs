using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Exceptions
{
    internal class KayitBulunamadiException : KutuphaneException
    {
        public int ArananId { get; }
        public KayitBulunamadiException(int arananId, string kayitAdi) : base($"Kayıt bulunamadı: {kayitAdi} (ID: {arananId})")
        {
            ArananId = arananId;
        }

    }
}
