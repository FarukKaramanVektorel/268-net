using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Classes
{
    internal class Kitap:OduncVerilebilirMeteryal
    {
        private string _isbnNo;

        private int _sayfaSayisi;

        public string Yazar { get; set; } = "";
        

        public int SayfaSayisi
        {
            get { return _sayfaSayisi; }
            set { 
            if(value <= 0)
                {
                    throw new ArgumentException("Sayfa sayısı sıfırdan büyük olmalıdır.");
                }
                _sayfaSayisi = value;
            }
        }


        public string IsbnNo
        {
            get { return _isbnNo; }
            set { 
            if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ISBN numarası boş olamaz.");
                }
                _isbnNo = value.Trim();
            }
        }


        public Kitap(string isbnNo, int sayfaSayisi, string yazar,int uyeId, string baslik, int yayinYili) : base(uyeId, baslik, yayinYili)
        {
            _isbnNo = isbnNo;
            _sayfaSayisi = sayfaSayisi;
            Yazar = yazar;
        }

       

        public override string MateryalTuru => "Kitap";

        public override decimal OduncGecikmeBedeliHesapla(int gecikmeGunu)
        {
            if(gecikmeGunu <= 2)
            {
                return 0;
            }
            return (gecikmeGunu - 2) * 30; 
        }

        public override void OduncVer(int uyeId, DateTime oduncAlinmaTarihi)
        {
            throw new NotImplementedException();
        }

        protected override string DetayBilgisi()
        {
            return $"Yazar: {Yazar}, ISBN: {IsbnNo}, Sayfa Sayısı: {SayfaSayisi}";
        }

        public override int OduncSuresiGun()
        {
            return 14;
        }
    }
}
